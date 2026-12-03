using System;
using System.Collections.Generic;
using Quest.Data;

namespace Quest.Logic
{
    /// <summary> 공유 카운터. 저장된 값은 줄지 않음 </summary>
    internal class CounterStore
    {
        // 저장되는 값
        private readonly Dictionary<ConditionKey, long> _valuesByKey = new Dictionary<ConditionKey, long>();

        // 정의
        private readonly Dictionary<int, ConditionTypeDef> _typeDefsByType = new Dictionary<int, ConditionTypeDef>();
        private readonly Dictionary<int, TargetGroupDef> _groupsById = new Dictionary<int, TargetGroupDef>();
        
        // IsAlwaysRecord가 꺼진 유형은 이 키들만 저장
        private readonly HashSet<ConditionKey> _referencedKeys = new HashSet<ConditionKey>();

        public CounterStore(IReadOnlyList<ConditionTypeDef> typeDefs, IReadOnlyList<TargetGroupDef> groups, IEnumerable<ConditionKey> referencedKeys)
        {
            // 수령 기록은 나중에 추가된 퀘스트도 참조 할 수 있음
            _typeDefsByType.Add(Reserved.QuestRewardedType,
                new ConditionTypeDef(Reserved.QuestRewardedType, CounterOp.Add, true));

            foreach (var typeDef in typeDefs)
            {
                _typeDefsByType.Add(typeDef.Type, typeDef);
            }
            
            foreach (var group in groups)
                _groupsById.Add(group.Id, group);

            foreach (var key in referencedKeys)
                AddReferenced(key);
        }

        public bool IsDefined(int type) => _typeDefsByType.ContainsKey(type);

        /// <summary> 대상 카운터와 전체 그룹 카운터를 갱신. 하나라도 바뀌면 true </summary>
        public bool Apply(int type, int targetId, long value)
        {
            var typeDef = _typeDefsByType[type];
            bool isChanged = false;
            
            var targetKey = ConditionKey.ForTarget(type, targetId);
            if (typeDef.IsAlwaysRecord || _referencedKeys.Contains(targetKey))
                isChanged |= Write(targetKey, typeDef.Op, value);
            
            isChanged |= Write(ConditionKey.ForGroup(type, Reserved.AllGroupId), typeDef.Op, value);
            return isChanged;
        }

        public long GetValue(ConditionKey key)
        {
            if (key.Kind == TargetKind.Target || key.Id == Reserved.AllGroupId)
                return GetStored(key);
            
            // 그룹은 저장하지 않고 멤버에서 계산
            var op = _typeDefsByType[key.Type].Op;
            long value = 0;
            foreach (int memberId in _groupsById[key.Id].MemberIds)
            {
                long memberValue = GetStored(ConditionKey.ForTarget(key.Type, memberId));
                value = op == CounterOp.Add ? memberValue + value : Math.Max(value, memberValue);
            }
            
            return value;
        }
        
        // 그룹 키는 멤버 키를 참조한 것으로 함
        private void AddReferenced(ConditionKey key)
        {
            if (key.Kind == TargetKind.Target)
            {
                _referencedKeys.Add(key);
                return;
            }

            if (key.Id == Reserved.AllGroupId)
                return;
            
            foreach (int memberId in _groupsById[key.Id].MemberIds)
                _referencedKeys.Add(ConditionKey.ForTarget(key.Type, memberId));
        }

        private long GetStored(ConditionKey key)
        {
            _valuesByKey.TryGetValue(key, out long value);
            return value;
        }

        private bool Write(ConditionKey key, CounterOp op, long value)
        {
            long oldValue = GetStored(key);
            long newValue = op == CounterOp.Add ? oldValue + value : Math.Max(oldValue, value);
            if (newValue == oldValue)
                return false;
            
            _valuesByKey[key] =  newValue;
            return true;
        }
    }
}