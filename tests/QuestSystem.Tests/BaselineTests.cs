using NUnit.Framework;
using Quest.Data;
using Quest.State;
using static Quest.Tests.TestData;

namespace Quest.Tests
{
    public class BaselineTests
    {
        private FakeRewardGranter _granter;

        [SetUp]
        public void SetUp()
        {
            _granter = new FakeRewardGranter();
        }

        [Test]
        public void Unlock_NonCumulative_CountsFromUnlock()
        {
            var first = new QuestDef(1, Kill(Enemy1Id, 1), RewardId);
            var second = new QuestDef(2, Kill(Enemy1Id, 3), RewardId, new[] { Rewarded(1) });
            var system = CreateSystem(_granter, first, second);

            system.Report(KillType, Enemy1Id, 5);
            system.Claim(1);
            Assert.That(system.GetQuest(2).State, Is.EqualTo(QuestState.InProgress));
            Assert.That(system.GetQuest(2).Progress, Is.EqualTo(0));

            system.Report(KillType, Enemy1Id, 3);
            Assert.That(system.GetQuest(2).State, Is.EqualTo(QuestState.Completed));
            Assert.That(system.GetQuest(2).Progress, Is.EqualTo(3));
        }

        [Test]
        public void Unlock_Cumulative_IncludesPastCount()
        {
            var first = new QuestDef(1, Kill(Enemy1Id, 1), RewardId);
            var achievement = new QuestDef(2, Kill(Enemy1Id, 10), RewardId, new[] { Rewarded(1) }, isCumulative: true);
            var system = CreateSystem(_granter, first, achievement);

            system.Report(KillType, Enemy1Id, 5);
            system.Claim(1);

            Assert.That(system.GetQuest(2).State, Is.EqualTo(QuestState.InProgress));
            Assert.That(system.GetQuest(2).Progress, Is.EqualTo(5));
        }

        [Test]
        public void GetQuest_Locked_ShowsZeroProgress()
        {
            var system = CreateSystem(_granter,
                new QuestDef(1, Kill(Enemy1Id, 3), RewardId, new[] { Kill(Enemy2Id, 1) }));

            system.Report(KillType, Enemy1Id, 2);

            Assert.That(system.GetQuest(1).Progress, Is.EqualTo(0));
        }
    }
}