using System;

namespace Quest.Data
{
    /// <summary> 카운터 하나를 가리키는 키 </summary>
    public readonly struct ConditionKey : IEquatable<ConditionKey>
    {
        public int Type { get; }
        public TargetKind Kind { get; }
        public int Id { get; }

        public ConditionKey(int type, TargetKind kind, int id)
        {
            Type = type;
            Kind = kind;
            Id = id;
        }

        public static ConditionKey ForTarget(int type, int targetId) =>
            new ConditionKey(type, TargetKind.Target, targetId);

        public static ConditionKey ForGroup(int type, int groupId) =>
            new ConditionKey(type, TargetKind.Group, groupId);

        // struct의 기본 Equals는 박싱과 리플렉션을 써서 느림.
        public bool Equals(ConditionKey other) => Type == other.Type && Kind == other.Kind && Id == other.Id;
        public override bool Equals(object obj) => obj is ConditionKey other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Type, Kind, Id);
    }
}