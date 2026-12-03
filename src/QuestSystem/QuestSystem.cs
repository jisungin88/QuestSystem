using System;
using System.Collections.Generic;
using Quest.Data;
using Quest.Logic;
using Quest.State;

namespace Quest
{
    /// <summary> 퀘스트 시스템의 진입점 </summary>
    public class QuestSystem
    {
        // 기획 데이터 (불변)
        private readonly Dictionary<int, QuestDef> _questDefsById = new Dictionary<int, QuestDef>();
        private readonly Dictionary<int, EventDef> _eventsById = new Dictionary<int, EventDef>();
        private readonly ResetConfig _resetConfig;

        // 진행 상태
        private readonly Dictionary<int, QuestRecord> _recordsByQuestId = new Dictionary<int, QuestRecord>();
        private readonly CounterStore _counters;

        // 외부 주입
        private readonly IClock _clock;
        private readonly IRewardGranter _rewardGranter;

        private DateTimeOffset _now;

        public QuestSystem(QuestData data, IClock clock, IRewardGranter rewardGranter)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _rewardGranter = rewardGranter ?? throw new ArgumentNullException(nameof(rewardGranter));
            _resetConfig = data.Reset;

            foreach (var eventDef in data.Events)
                _eventsById.Add(eventDef.Id, eventDef);

            foreach (var def in data.Quests)
            {
                _questDefsById.Add(def.Id, def);
                _recordsByQuestId.Add(def.Id, new QuestRecord());
            }

            _counters = new CounterStore(data.ConditionTypes, data.Groups, CollectReferencedKeys(data.Quests));
            _now = _clock.Now;
            EvaluateAll();
        }

#region 공개 API

        /// <summary> 게임에서 발생된 일을 알림 </summary>
        public void Report(int type, int targetId, long value)
        {
            if (type == Reserved.QuestRewardedType)
                throw new ArgumentException("예약된 조건 유형", nameof(type));
            if (!_counters.IsDefined(type))
                throw new ArgumentException($"없는 조건 유형: {type}", nameof(type));
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), value, "양수 값이어야 함");

            BeginCall();
            // 값이 바뀌지 않을 경우
            if (!_counters.Apply(type, targetId, value))
                return;

            EvaluateAll();
        }

        /// <summary>
        /// 상태 조회
        /// 시간 경과 처리가 먼저 발생될 수 있음.
        /// </summary>
        public QuestView GetQuest(int questId)
        {
            var def = GetDef(questId);
            BeginCall();

            var record = _recordsByQuestId[questId];

            // 잠긴 퀘스트는 세지 않음. 목표값 넘지 않도록 조정.
            long progress = record.State == QuestState.Locked ? 0 : Math.Min(GetProgress(def), def.Goal.TargetValue);
            return new QuestView(questId, record.State, progress, def.Goal.TargetValue);
        }

        /// <summary> 완료된 퀘스트 보상 수령 </summary>
        public ClaimResult Claim(int questId)
        {
            var def = GetDef(questId);
            BeginCall();

            var record = _recordsByQuestId[questId];
            if (record.State == QuestState.Rewarded)
                return ClaimResult.AlreadyRewarded;
            if (record.State == QuestState.Expired)
                return ClaimResult.Expired;
            if (record.State != QuestState.Completed)
                return ClaimResult.NotCompleted;

            if (!GrantReward(def))
                return ClaimResult.GrantFailed;

            return ClaimResult.Success;
        }

#endregion

#region 시간 처리

        private void BeginCall()
        {
            _now = _clock.Now;
            Refresh();
        }

        // 해금 > 이벤트 종료 > 주기 초기화
        private void Refresh()
        {
            // 시간이 있는 퀘스트가 있으므로 판정 먼저.
            EvaluateAll();

            foreach (var def in _questDefsById.Values)
            {
                var record = _recordsByQuestId[def.Id];

                if (IsEventEnded(def))
                {
                    EndPeriod(def, record);
                    continue;
                }

                if (!record.NextResetAt.HasValue || _now < record.NextResetAt.Value)
                    continue;

                EndPeriod(def, record);
                StartPeriod(def, record);
            }
        }

        // 기간 종료
        private void EndPeriod(QuestDef def, QuestRecord record)
        {
            // 기간 만료시 자동 지급되는 구간
            if (record.State == QuestState.Completed && def.IsAutoClaimOnExpire)
                GrantReward(def);

            if (record.State == QuestState.InProgress || record.State == QuestState.Completed)
                record.State = QuestState.Expired;
        }

        // 기간 시작
        private void StartPeriod(QuestDef def, QuestRecord record)
        {
            var start = PeriodCalculator.GetPeriodStart(def.Cycle, _resetConfig, _now);

            // 초기화 시각보다 앞으로 가지 않도록 방지
            if (record.NextResetAt.HasValue && start < record.NextResetAt.Value)
                start = record.NextResetAt.Value;

            record.State = QuestState.InProgress;
            record.Baseline = _counters.GetValue(def.Goal.Key);
            record.PeriodStart = start;
            record.NextResetAt = PeriodCalculator.GetNextReset(def.Cycle, _resetConfig, start);
        }

#endregion

#region 상태 판정

        private void EvaluateAll()
        {
            foreach (var def in _questDefsById.Values)
                Evaluate(def);
        }

        // 상태 판정은 여기서만 (해금 > 완료)
        private void Evaluate(QuestDef def)
        {
            var record = _recordsByQuestId[def.Id];

            if (record.State == QuestState.Locked)
            {
                if (!CanUnlock(def))
                    return;

                Unlock(def, record);
            }

            if (record.State != QuestState.InProgress)
                return;
            if (GetProgress(def) < def.Goal.TargetValue)
                return;

            record.State = QuestState.Completed;
        }

        // 비누적 퀘스트는 해금 시점부터 카운트
        private void Unlock(QuestDef def, QuestRecord record)
        {
            if (def.Cycle != ResetCycle.None)
            {
                StartPeriod(def, record);
                return;
            }

            record.State = QuestState.InProgress;
            record.Baseline = def.IsCumulative ? 0 : _counters.GetValue(def.Goal.Key);
        }

        private bool CanUnlock(QuestDef def)
        {
            if (_eventsById.TryGetValue(def.EventId, out var eventDef) && !eventDef.IsInPeriod(_now))
                return false;

            foreach (var condition in def.Unlocks)
            {
                if (_counters.GetValue(condition.Key) < condition.TargetValue)
                    return false;
            }

            return true;
        }

        private bool IsEventEnded(QuestDef def) =>
            _eventsById.TryGetValue(def.EventId, out var eventDef) && _now >= eventDef.EndAt;

        // 데이터가 빠질 시 값이 0보다 낮아질 수 있는 위험을 방지
        private long GetProgress(QuestDef def) =>
            Math.Max(0, _counters.GetValue(def.Goal.Key) - _recordsByQuestId[def.Id].Baseline);

#endregion

#region 보상

        // 보상 지급은 여기서만
        private bool GrantReward(QuestDef def)
        {
            var record = _recordsByQuestId[def.Id];
            if (!_rewardGranter.Grant(def.RewardId, new RewardKey(def.Id, record.PeriodStart)))
                return false;

            record.State = QuestState.Rewarded;

            // 수령 기록 > 후속 퀘스트 해금
            _counters.Apply(Reserved.QuestRewardedType, def.Id, 1);
            EvaluateAll();
            return true;
        }

        #endregion

        #region 보조

        private QuestDef GetDef(int questId)
        {
            if (!_questDefsById.TryGetValue(questId, out var def))
                throw new ArgumentException($"없는 퀘스트 ID: {questId}", nameof(questId));

            return def;
        }

        // 정의가 참조하는 키 (목표, 해금 조건)
        private static HashSet<ConditionKey> CollectReferencedKeys(IEnumerable<QuestDef> quests)
        {
            var keys = new HashSet<ConditionKey>();
            foreach (var def in quests)
            {
                keys.Add(def.Goal.Key);
                foreach (var condition in def.Unlocks)
                    keys.Add(condition.Key);
            }

            return keys;
        }

#endregion
    }
}