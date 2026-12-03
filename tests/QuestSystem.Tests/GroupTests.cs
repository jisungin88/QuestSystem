using NUnit.Framework;
using Quest.Data;
using Quest.State;
using static Quest.Tests.TestData;

namespace Quest.Tests
{
    public class GroupTests
    {
        private FakeRewardGranter _granter;

        [SetUp]
        public void SetUp()
        {
            _granter = new FakeRewardGranter();
        }

        [Test]
        public void Report_GroupMembers_SumTowardGroup()
        {
            var system = CreateSystem(_granter, new QuestDef(1, KillGroup(BossGroupId, 3), RewardId));

            system.Report(KillType, Boss1Id, 2);
            system.Report(KillType, Boss2Id, 1);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.Completed));
            Assert.That(system.GetQuest(1).Progress, Is.EqualTo(3));
        }

        [Test]
        public void Report_NonMember_DoesNotCountTowardGroup()
        {
            var system = CreateSystem(_granter, new QuestDef(1, KillGroup(BossGroupId, 3), RewardId));

            system.Report(KillType, Enemy1Id, 5);

            Assert.That(system.GetQuest(1).Progress, Is.EqualTo(0));
        }

        [Test]
        public void Report_AnyTarget_CountsTowardAllGroup()
        {
            var system = CreateSystem(_granter, new QuestDef(1, KillGroup(Reserved.AllGroupId, 3), RewardId));

            system.Report(KillType, Enemy1Id, 1);
            system.Report(KillType, Boss1Id, 2);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.Completed));
        }
    }
}