using System;
using NUnit.Framework;
using Quest.Data;
using Quest.Logic;

namespace Quest.Tests
{
    public class PeriodCalculatorTests
    {
        private static readonly TimeSpan KstOffset = TimeSpan.FromHours(9);
        private static readonly ResetConfig Config = new ResetConfig(5, KstOffset, DayOfWeek.Monday);

        private static DateTimeOffset Kst(int month, int day, int hour, int minute = 0) =>
            new DateTimeOffset(2026, month, day, hour, minute, 0, KstOffset);

        [Test]
        public void GetPeriodStart_Daily_AfterResetHour_StartsToday()
        {
            var start = PeriodCalculator.GetPeriodStart(ResetCycle.Daily, Config, Kst(12, 3, 10));

            Assert.That(start, Is.EqualTo(Kst(12, 3, 5)));
        }

        [Test]
        public void GetPeriodStart_Daily_BeforeResetHour_StartsYesterday()
        {
            var start = PeriodCalculator.GetPeriodStart(ResetCycle.Daily, Config, Kst(12, 3, 4, 59));

            Assert.That(start, Is.EqualTo(Kst(12, 2, 5)));
        }

        [Test]
        public void GetPeriodStart_Daily_UtcInput_UsesConfigOffset()
        {
            // UTC 12-02 21:00 = KST 12-03 06:00
            var utcNow = new DateTimeOffset(2026, 12, 2, 21, 0, 0, TimeSpan.Zero);

            var start = PeriodCalculator.GetPeriodStart(ResetCycle.Daily, Config, utcNow);

            Assert.That(start, Is.EqualTo(Kst(12, 3, 5)));
        }

        [Test]
        public void GetPeriodStart_Weekly_MidWeek_StartsMonday()
        {
            var start = PeriodCalculator.GetPeriodStart(ResetCycle.Weekly, Config, Kst(12, 3, 10));

            Assert.That(start, Is.EqualTo(Kst(11, 30, 5)));
        }

        [Test]
        public void GetPeriodStart_Weekly_MondayBeforeResetHour_StartsPreviousWeek()
        {
            var start = PeriodCalculator.GetPeriodStart(ResetCycle.Weekly, Config, Kst(11, 30, 4));

            Assert.That(start, Is.EqualTo(Kst(11, 23, 5)));
        }

        [Test]
        public void GetNextReset_Daily_IsNextDay()
        {
            var next = PeriodCalculator.GetNextReset(ResetCycle.Daily, Config, Kst(12, 3, 5));

            Assert.That(next, Is.EqualTo(Kst(12, 4, 5)));
        }
        
        [Test]
        public void GetNextReset_ResetHourChanged_NoDoubleReset()
        {
            var changed = new ResetConfig(6, KstOffset, DayOfWeek.Monday);

            var next = PeriodCalculator.GetNextReset(ResetCycle.Daily, changed, Kst(12, 3, 5));

            Assert.That(next, Is.EqualTo(Kst(12, 4, 6)));
        }
    }
}