using System;
using System.Collections.Generic;

namespace Quest.Data
{
    /// <summary> 퀘스트 데이터의 한 행 </summary>
    public class QuestDef
    {
        public int Id { get; }
        public Condition Goal { get; }
        public int RewardId { get; }
        public IReadOnlyList<Condition> Unlocks { get; }
        public bool IsCumulative { get; }
        public ResetCycle Cycle { get; }
        /// <summary> 기간이 만료되었을 때 보상 자동 지급 여부 </summary>
        public bool IsAutoClaimOnExpire { get; }
        public int EventId { get; }
        
        public QuestDef(int id,
            Condition goal,
            int rewardId,
            IReadOnlyList<Condition> unlocks = null,
            bool isCumulative = false,
            ResetCycle cycle = ResetCycle.None,
            bool isAutoClaimOnExpire = false, 
            int eventId = Reserved.NoEvent)
        {
            Id = id;
            Goal = goal;
            RewardId = rewardId;
            Unlocks = unlocks ?? Array.Empty<Condition>();
            IsCumulative = isCumulative;
            Cycle = cycle;
            IsAutoClaimOnExpire = isAutoClaimOnExpire;
            EventId = eventId;
        }
    }
}