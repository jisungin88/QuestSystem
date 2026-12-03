using NUnit.Framework;
using Quest.Data;
using Quest.State;
using static Quest.Tests.TestData;

namespace Quest.Tests
{
    public class ClaimTests
    {
        private const int QuestId = 1;

        private FakeRewardGranter _granter;
        private QuestSystem _system;

        [SetUp]
        public void SetUp()
        {
            _granter = new FakeRewardGranter();
            var goal = Kill(Enemy1Id, 3);
            _system = CreateSystem(_granter, new QuestDef(QuestId, goal, RewardId));
        }

        [Test]
        public void Claim_NotCompleted_ReturnsNotCompleted()
        {
            Assert.That(_system.Claim(QuestId), Is.EqualTo(ClaimResult.NotCompleted));
            Assert.That(_granter.GrantCount, Is.EqualTo(0));
        }

        [Test]
        public void Claim_Completed_GrantsAndBecomesRewarded()
        {
            _system.Report(KillType, Enemy1Id, 3);

            Assert.That(_system.Claim(QuestId), Is.EqualTo(ClaimResult.Success));
            Assert.That(_system.GetQuest(QuestId).State, Is.EqualTo(QuestState.Rewarded));
            Assert.That(_granter.GrantCount, Is.EqualTo(1));
        }

        [Test]
        public void Claim_Twice_ReturnsAlreadyRewarded()
        {
            _system.Report(KillType, Enemy1Id, 3);
            _system.Claim(QuestId);

            Assert.That(_system.Claim(QuestId), Is.EqualTo(ClaimResult.AlreadyRewarded));
            Assert.That(_granter.GrantCount, Is.EqualTo(1));
        }

        [Test]
        public void Claim_GrantFails_StaysCompletedAndCanRetry()
        {
            _system.Report(KillType, Enemy1Id, 3);
            _granter.IsFailing = true;

            Assert.That(_system.Claim(QuestId), Is.EqualTo(ClaimResult.GrantFailed));
            Assert.That(_system.GetQuest(QuestId).State, Is.EqualTo(QuestState.Completed));

            _granter.IsFailing = false;
            Assert.That(_system.Claim(QuestId), Is.EqualTo(ClaimResult.Success));
        }
    }
}