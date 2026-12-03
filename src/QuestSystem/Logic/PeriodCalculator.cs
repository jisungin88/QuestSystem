using System;
using Quest.Data;

namespace Quest.Logic
{
    /// <summary> 초기화 주기 계산 </summary>
    internal static class PeriodCalculator
    {
        /// <summary> 시작 시간 </summary>
        public static DateTimeOffset GetPeriodStart(ResetCycle cycle, ResetConfig config, DateTimeOffset now)
        {
            var local = now.ToOffset(config.UtcOffset);
            var start = new DateTimeOffset(local.Year, local.Month, local.Day, config.ResetHour, 0, 0,
                config.UtcOffset);

            // 당일 초기화 시간 전이면 전일 기간으로.
            if (local < start)
                start = start.AddDays(-1);

            if (cycle == ResetCycle.Weekly)
            {
                int daysBack = ((int)start.DayOfWeek - (int)config.WeeklyResetDay + 7) % 7;
                start = start.AddDays(-daysBack);
            }
            
            return start;
        }

        /// <summary> 초기화 시간 </summary>
        public static DateTimeOffset GetNextReset(ResetCycle cycle, ResetConfig config, DateTimeOffset periodStart)
        {
            var length = GetLength(cycle);

            // 기간 중간 시점으로 계산 > 12시간 미만의 설정 변경은 하루 두 번 초기화되지 않음
            var middle = periodStart + TimeSpan.FromTicks(length.Ticks / 2);
            return GetPeriodStart(cycle, config, middle) + length;
        }

        private static TimeSpan GetLength(ResetCycle cycle)
        {
            switch (cycle)
            {
                case ResetCycle.Daily:
                    return TimeSpan.FromDays(1);
                case ResetCycle.Weekly:
                    return TimeSpan.FromDays(7);
                default:
                    throw new ArgumentOutOfRangeException(nameof(cycle), cycle, "초기화 주기가 없음");
            }
        }
    }
}