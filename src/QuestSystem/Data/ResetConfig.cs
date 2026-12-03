using System;

namespace Quest.Data
{
    /// <summary> 전역 초기화 설정 </summary>
    public class ResetConfig
    {
        /// <summary> 초기화 시간 </summary>
        public int ResetHour { get; }
        /// <summary> utc 오프셋 </summary>
        public TimeSpan UtcOffset { get; }
        /// <summary> 초기화 요일 </summary>
        public DayOfWeek WeeklyResetDay { get; }

        public ResetConfig(int resetHour, TimeSpan utcOffset, DayOfWeek weeklyResetDay)
        {
            ResetHour = resetHour;
            UtcOffset = utcOffset;
            WeeklyResetDay = weeklyResetDay;
        }
    }
}