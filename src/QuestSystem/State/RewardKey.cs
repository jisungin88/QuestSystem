using System;

namespace Quest.State
{
    /// <summary> 보상 지급의 고유 키(같은 키는 한 번만 지급) </summary>
    public readonly struct RewardKey : IEquatable<RewardKey>
    {
        public int QuestId { get; }
        public DateTimeOffset PeriodStart { get; }
        public RewardKey(int questId, DateTimeOffset periodStart)
        {
            QuestId = questId;
            PeriodStart = periodStart;
        }

        public bool Equals(RewardKey other) => QuestId == other.QuestId && PeriodStart == other.PeriodStart;
        public override bool Equals(object obj) => obj is RewardKey other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(QuestId, PeriodStart);
    }
}