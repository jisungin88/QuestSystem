using System;

namespace Quest
{
    /// <summary> 현재 시간 제공. 서버와 동기화되어야 함 </summary>
    public interface IClock
    {
        DateTimeOffset Now { get; }
    }
}