using System;
using System.Collections.Generic;

namespace Quest.Data
{
    /// <summary> 그룹 데이터의 한 행 </summary>
    public class TargetGroupDef
    {
        public int Id { get; }
        public IReadOnlyList<int> MemberIds { get; }

        public TargetGroupDef(int id, IReadOnlyList<int> memberIds)
        {
            Id = id;
            MemberIds = memberIds ?? Array.Empty<int>();
        }
    }
}