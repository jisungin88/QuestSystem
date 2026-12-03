namespace Quest.Data
{
    /// <summary> 목표/해금 조건 공용(어떤 카운터가 얼마에 도달하는지) </summary>
    public class Condition
    {
        public ConditionKey Key { get; }
        public long TargetValue { get; }

        public Condition(ConditionKey key, long targetValue)
        {
            Key = key;
            TargetValue = targetValue;
        }
    }
}