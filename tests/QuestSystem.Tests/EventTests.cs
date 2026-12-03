using NUnit.Framework;
using Quest.Data;
using Quest.State;
using static Quest.Tests.TestData;

namespace Quest.Tests
{
    public class EventTests
    {
        private FakeClock _clock;
        private FakeRewardGranter _granter;

        [SetUp]
        public void SetUp()
        {
            _clock = new FakeClock(Kst(12, 3, 10));
            _granter = new FakeRewardGranter();
        }

        private QuestSystem CreateEvent(ResetCycle cycle = ResetCycle.None, bool isAutoClaimOnExpire = false) =>
            CreateSystem(_clock, _granter, new QuestDef(1, Kill(Enemy1Id, 3), RewardId,
                cycle: cycle, isAutoClaimOnExpire: isAutoClaimOnExpire, eventId: EventId));

        [Test]
        public void Report_BeforeStart_StaysLocked()
        {
            _clock.Now = Kst(12, 3, 4);
            var system = CreateEvent();

            system.Report(KillType, Enemy1Id, 3);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.Locked));
        }

        [Test]
        public void Refresh_AtStart_Unlocks()
        {
            _clock.Now = Kst(12, 3, 4);
            var system = CreateEvent();

            _clock.Now = Kst(12, 3, 5);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.InProgress));
        }

        [Test]
        public void Claim_JustBeforeEnd_Succeeds()
        {
            var system = CreateEvent();
            system.Report(KillType, Enemy1Id, 3);

            _clock.Now = Kst(12, 5, 4, 59);

            Assert.That(system.Claim(1), Is.EqualTo(ClaimResult.Success));
        }

        [Test]
        public void Refresh_AtEnd_UnclaimedExpires()
        {
            var system = CreateEvent();
            system.Report(KillType, Enemy1Id, 3);

            _clock.Now = Kst(12, 5, 5);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.Expired));
            Assert.That(system.Claim(1), Is.EqualTo(ClaimResult.Expired));
            Assert.That(_granter.GrantCount, Is.EqualTo(0));
        }

        [Test]
        public void Refresh_AtEndWithAutoClaim_Grants()
        {
            var system = CreateEvent(isAutoClaimOnExpire: true);
            system.Report(KillType, Enemy1Id, 3);

            _clock.Now = Kst(12, 5, 5);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.Rewarded));
            Assert.That(_granter.GrantCount, Is.EqualTo(1));
        }

        [Test]
        public void Refresh_DailyEventEndsAtResetTime_ExpiresWithoutRestart()
        {
            var system = CreateEvent(ResetCycle.Daily);
            system.Report(KillType, Enemy1Id, 1);

            // 12-05 05:00은 일일 초기화 시각이자 이벤트 종료 시각
            _clock.Now = Kst(12, 5, 5);

            Assert.That(system.GetQuest(1).State, Is.EqualTo(QuestState.Expired));
        }
    }
}