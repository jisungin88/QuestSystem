using System;

namespace Quest.State
{
    /// <summary> 하나의 퀘스트 내부 진행 기록 </summary>
    internal class QuestRecord
    {
        public QuestState State { get; set; } = QuestState.Locked;
        public long Baseline { get; set; }
        /// <summary> 현재 기간의 시작 </summary>
        public DateTimeOffset PeriodStart { get; set; } = DateTimeOffset.MinValue;
        /// <summary> 다음 초기화 시간 </summary>
        public DateTimeOffset? NextResetAt { get; set; }
    }
}