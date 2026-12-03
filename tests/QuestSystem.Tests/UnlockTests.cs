using System;
using NUnit.Framework;
using Quest.Data;
using Quest.State;
using static Quest.Tests.TestData;

namespace Quest.Tests
{
    public class UnlockTests
    {
        private FakeRewardGranter _granter;

        [SetUp]
        public void SetUp()
        {
            _granter = new FakeRewardGranter();
        }

        [Test]
        public void Constructor_NoUnlocks_StartsInProgress()
        {
            var system = CreateSystem(_granter, new QuestDef(1, Kill(Enemy1Id, 3), RewardId));

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.InProgress));
        }

        [Test]
        public void Report_UnlockNotMet_StaysLocked()
        {
            var system = CreateSystem(_granter,
                new QuestDef(1, Kill(Enemy1Id, 3), RewardId, new[] { Kill(Enemy2Id, 5) }));

            system.Report(KillType, Enemy1Id, 3);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.Locked));
        }

        [Test]
        public void Report_MeetsUnlock_BecomesInProgress()
        {
            var system = CreateSystem(_granter,
                new QuestDef(1, Kill(Enemy1Id, 3), RewardId, new[] { Kill(Enemy2Id, 5) }));

            system.Report(KillType, Enemy2Id, 5);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.InProgress));
        }

        [Test]
        public void Claim_PrecedingQuest_UnlocksNext()
        {
            var first = new QuestDef(1, Kill(Enemy1Id, 1), RewardId);
            var second = new QuestDef(2, Kill(Enemy2Id, 1), RewardId, new[] { Rewarded(1) });
            var system = CreateSystem(_granter, first, second);

            system.Report(KillType, Enemy1Id, 1);
            Assert.That(system.GetQuest(2).State, Is.EqualTo(QuestState.Locked));

            system.Claim(1);
            Assert.That(system.GetQuest(2).State, Is.EqualTo(QuestState.InProgress));
        }

        [Test]
        public void Report_ReservedType_Throws()
        {
            var system = CreateSystem(_granter, new QuestDef(1, Kill(Enemy1Id, 3), RewardId));

            Assert.Throws<ArgumentException>(() => system.Report(Reserved.QuestRewardedType, 1, 1));
        }
    }
}