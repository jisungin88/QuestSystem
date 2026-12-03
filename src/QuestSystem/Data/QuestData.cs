using System;
using System.Collections.Generic;

namespace Quest.Data
{
    /// <summary> 기획 데이터 묶음 </summary>
    public class QuestData
    {
        public IReadOnlyList<ConditionTypeDef> ConditionTypes { get; }
        public IReadOnlyList<TargetGroupDef> Groups { get; }
        public IReadOnlyList<QuestDef> Quests { get; }
        public ResetConfig Reset { get; }
        public IReadOnlyList<EventDef> Events { get; }
        
        public QuestData(IReadOnlyList<ConditionTypeDef> conditionTypes, 
            IReadOnlyList<TargetGroupDef> groups, 
            IReadOnlyList<QuestDef> quests, 
            ResetConfig reset,
            IReadOnlyList<EventDef> events = null)
        {
            ConditionTypes = conditionTypes ?? Array.Empty<ConditionTypeDef>();
            Groups = groups ?? Array.Empty<TargetGroupDef>();
            Quests = quests ?? Array.Empty<QuestDef>();
            Reset = reset ??  throw new ArgumentNullException(nameof(reset));
            Events = events ?? Array.Empty<EventDef>();
        }
    }
}