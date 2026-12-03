namespace Quest.Data
{
    /// <summary> 조건 유형 데이터 한 행 </summary>
    public class ConditionTypeDef
    {
        public int Type { get; }
        public CounterOp Op { get; }
        /// <summary> true면 모든 대상 저장, false면 참조하는 대상만 </summary>
        public bool IsAlwaysRecord { get; }

        public ConditionTypeDef(int type, CounterOp op, bool isAlwaysRecord)
        {
            Type = type;
            Op = op;
            IsAlwaysRecord = isAlwaysRecord;
        }
    }
}