using System;
using NUnit.Framework;
using Quest.Data;
using Quest.State;
using static Quest.Tests.TestData;

namespace Quest.Tests
{
    public class ReportTests
    {
        private static QuestSystem CreateKillQuest(int questId, int targetId, long targetValue)
        {
            var goal = Kill(targetId, targetValue);
            return CreateSystem(new FakeRewardGranter(), new QuestDef(questId, goal, RewardId));
        }

        [Test]
        public void Report_ReachesTarget_Completes()
        {
            var system = CreateKillQuest(1, Enemy1Id, 3);

            system.Report(KillType, Enemy1Id, 2);
            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.InProgress));

            system.Report(KillType, Enemy1Id, 1);
            var view = system.GetQuest(1);
            Assert.That(view.State, Is.EqualTo(QuestState.Completed));
            Assert.That(view.Progress, Is.EqualTo(3));
        }

        [Test]
        public void Report_OtherTarget_DoesNotProgress()
        {
            var system = CreateKillQuest(1, Enemy1Id, 3);

            system.Report(KillType, Enemy2Id, 5);
            Assert.That(system.GetQuest(1).Progress, Is.EqualTo(0));
        }

        [Test]
        public void Report_NonPositiveValue_Throws()
        {
            var system = CreateKillQuest(1, Enemy1Id, 3);

            Assert.Throws<ArgumentOutOfRangeException>(() => system.Report(KillType, Enemy1Id, 0));
        }

        [Test]
        public void Report_UndefinedType_Throws()
        {
            var system = CreateKillQuest(1, Enemy1Id, 3);
            
            Assert.Throws<ArgumentException>(() => system.Report(999, Enemy1Id, 1));
        }
        
        [Test]
        public void GetQuest_OverTarget_ClampsProgressToTarget()
        {
            var system = CreateKillQuest(1, Enemy1Id, 3);

            system.Report(KillType, Enemy1Id, 5);

            Assert.That(system.GetQuest(1).Progress, Is.EqualTo(3));
        }
    }
}