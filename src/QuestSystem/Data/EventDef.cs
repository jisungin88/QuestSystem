using System;

namespace Quest.Data
{
    /// <summary> 이벤트 데이터 한 행</summary>
    public class EventDef
    {
        public int Id { get; }
        public DateTimeOffset StartAt { get; }
        public DateTimeOffset EndAt { get; }

        public EventDef(int id, DateTimeOffset startAt, DateTimeOffset endAt)
        {
            Id = id;
            StartAt = startAt;
            EndAt = endAt;
        }
        
        public bool IsInPeriod(DateTimeOffset now) => StartAt <= now && now < EndAt;
    }
}