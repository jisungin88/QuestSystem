using NUnit.Framework;
using Quest.Data;
using Quest.State;
using static Quest.Tests.TestData;

namespace Quest.Tests
{
    public class ResetTests
    {
        private FakeClock _clock;
        private FakeRewardGranter _granter;

        [SetUp]
        public void SetUp()
        {
            _clock = new FakeClock(Kst(12, 3, 10));
            _granter = new FakeRewardGranter();
        }

        private QuestSystem CreateDaily(bool isAutoClaimOnExpire = false) =>
            CreateSystem(_clock, _granter, new QuestDef(1, Kill(Enemy1Id, 3), RewardId,
                cycle: ResetCycle.Daily, isAutoClaimOnExpire: isAutoClaimOnExpire));

        [Test]
        public void Refresh_UnlockedLateInDay_ResetsNextMorning()
        {
            _clock.Now = Kst(12, 3, 20);
            var system = CreateDaily();
            system.Report(KillType, Enemy1Id, 2);

            _clock.Now = Kst(12, 4, 5);

            Assert.That(system.GetQuest(1).Progress, Is.EqualTo(0));
        }
        
        [Test]
        public void Refresh_BeforeResetTime_KeepsProgress()
        {
            var system = CreateDaily();
            system.Report(KillType, Enemy1Id, 2);

            _clock.Now = Kst(12, 4, 4, 59);

            Assert.That(system.GetQuest(1).Progress, Is.EqualTo(2));
        }

        [Test]
        public void Refresh_AtResetTime_ResetsProgress()
        {
            var system = CreateDaily();
            system.Report(KillType, Enemy1Id, 2);

            _clock.Now = Kst(12, 4, 5);

            var view = system.GetQuest(1);
            Assert.That(view.State, Is.EqualTo(QuestState.InProgress));
            Assert.That(view.Progress, Is.EqualTo(0));
        }

        [Test]
        public void Refresh_RewardedDaily_CanClaimAgainNextDay()
        {
            var system = CreateDaily();
            system.Report(KillType, Enemy1Id, 3);
            Assert.That(system.Claim(1), Is.EqualTo(ClaimResult.Success));

            _clock.Now = Kst(12, 4, 5);
            system.Report(KillType, Enemy1Id, 3);

            Assert.That(system.Claim(1), Is.EqualTo(ClaimResult.Success));
            Assert.That(_granter.GrantCount, Is.EqualTo(2));
        }

        [Test]
        public void Refresh_CompletedWithAutoClaim_GrantsOnReset()
        {
            var system = CreateDaily(isAutoClaimOnExpire: true);
            system.Report(KillType, Enemy1Id, 3);

            _clock.Now = Kst(12, 4, 5);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.InProgress));
            Assert.That(_granter.GrantCount, Is.EqualTo(1));
        }

        [Test]
        public void Refresh_CompletedWithoutAutoClaim_RewardLost()
        {
            var system = CreateDaily();
            system.Report(KillType, Enemy1Id, 3);

            _clock.Now = Kst(12, 4, 5);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.InProgress));
            Assert.That(_granter.GrantCount, Is.EqualTo(0));
        }
    }
}