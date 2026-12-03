namespace Quest.Data
{
    /// <summary> 카운터 갱신 방식 </summary>
    public enum CounterOp
    {
        Add,
        /// <summary> 기존 값보다 클 때 기록 (레벨, 최고 점수 등) </summary>
        SetMax,
    }
}