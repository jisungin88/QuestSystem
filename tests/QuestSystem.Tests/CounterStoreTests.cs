using System.Collections.Generic;
using NUnit.Framework;
using Quest.Data;
using Quest.Logic;
using static Quest.Tests.TestData;

namespace Quest.Tests
{
    public class CounterStoreTests
    {
        private static readonly ConditionKey PlayerLevel = ConditionKey.ForTarget(LevelType, Player1Id);
        private static CounterStore Create(params ConditionKey[] referencedKeys)=>
            new CounterStore(ConditionTypes, Groups, referencedKeys);

        [Test]
        public void Apply_Add_Accumulates()
        {
            // KillType은 항상 기록됨. 참조 키 없이도 저장
            var store = Create();

            store.Apply(KillType, Enemy1Id, 2);
            store.Apply(KillType, Enemy1Id, 3);

            Assert.That(store.GetValue(ConditionKey.ForTarget(KillType, Enemy1Id)), Is.EqualTo(5));
        }

        [Test]
        public void Apply_SetMaxLower_KeepsMaxAndReturnsFalse()
        {
            var store = Create(PlayerLevel);

            Assert.That(store.Apply(LevelType, Player1Id, 10), Is.True);
            Assert.That(store.Apply(LevelType, Player1Id, 7), Is.False);
            Assert.That(store.GetValue(PlayerLevel), Is.EqualTo(10));
        }

        [Test]
        public void Apply_NotAlwaysRecordAndNotReferenced_OnlyAllGroupStored()
        {
            var store = Create(PlayerLevel);

            store.Apply(LevelType, 999, 5);

            Assert.That(store.GetValue(ConditionKey.ForTarget(LevelType, 999)), Is.EqualTo(0));
            Assert.That(store.GetValue(ConditionKey.ForGroup(LevelType, Reserved.AllGroupId)), Is.EqualTo(5));
        }
        
        [Test]
        public void GetValue_SetMaxGroup_ReturnsMemberMax()
        {
            // 항상 기록이 꺼진 유형이지만, 그룹을 참조하면 멤버 키가 저장됨
            var store = Create(ConditionKey.ForGroup(LevelType, PlayerGroupId));

            store.Apply(LevelType, Player1Id, 10);
            store.Apply(LevelType, Player2Id, 7);

            Assert.That(store.GetValue(ConditionKey.ForGroup(LevelType, PlayerGroupId)), Is.EqualTo(10));
        }
    }
}