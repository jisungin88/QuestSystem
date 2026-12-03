using System;
using Quest.Data;

namespace Quest.Tests
{
    /// <summary> 테스트 공용 데이터 </summary>
    public static class TestData
    {
        public const int KillType = 1;
        public const int LevelType = 2;
        
        public const int Player1Id = 1;
        public const int Player2Id = 2;
        public const int PlayerGroupId = 901;
        
        public const int Enemy1Id = 1001;
        public const int Enemy2Id = 1002;
        public const int Boss1Id = 2001;
        public const int Boss2Id = 2002;
        public const int BossGroupId = 900;
        
        public const int RewardId = 500;
        public const int EventId = 7;
        
        public static readonly TimeSpan KstOffset = TimeSpan.FromHours(9);
        public static readonly ResetConfig Reset = new ResetConfig(5, KstOffset, DayOfWeek.Monday);
        
        public static readonly ConditionTypeDef[] ConditionTypes =
        {
            new ConditionTypeDef(KillType, CounterOp.Add, true),
            new ConditionTypeDef(LevelType, CounterOp.SetMax, false),
        };

        public static readonly TargetGroupDef[] Groups =
        {
            new TargetGroupDef(BossGroupId, new[] { Boss1Id, Boss2Id }),
            new TargetGroupDef(PlayerGroupId, new[] { Player1Id, Player2Id }),
        };

        public static readonly EventDef[] Events =
        {
            new EventDef(EventId, Kst(12, 3, 5), Kst(12, 5, 5)),
        };
        
        public static DateTimeOffset Kst(int month, int day, int hour, int minute = 0) =>
            new DateTimeOffset(2026, month, day, hour, minute, 0, KstOffset);

        public static QuestSystem CreateSystem(IClock clock, IRewardGranter granter, params QuestDef[] quests) =>
            new QuestSystem(new QuestData(ConditionTypes, Groups, quests, Reset, Events), clock, granter);
        
        public static QuestSystem CreateSystem(IRewardGranter granter, params QuestDef[] quests)=>
            CreateSystem(new FakeClock(Kst(12, 3, 10)), granter, quests);
        
        public static Condition Kill(int targetId, long count) =>
            new Condition(ConditionKey.ForTarget(KillType, targetId), count);

        public static Condition KillGroup(int groupId, long count) =>
            new Condition(ConditionKey.ForGroup(KillType, groupId), count);
        
        public static Condition Rewarded(int questId) =>
            new Condition(ConditionKey.ForTarget(Reserved.QuestRewardedType, questId), 1);
    }
}