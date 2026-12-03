using System;

namespace Quest.Tests
{
    /// <summary> 테스트용 시간 </summary>
    public class FakeClock : IClock
    {
        public DateTimeOffset Now { get; set; }

        public FakeClock(DateTimeOffset now)
        {
            Now = now;
        }
    }
}