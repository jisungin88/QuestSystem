namespace Quest.Data
{
    public static class Reserved
    {
        /// <summary> 보상 수령 기록용 조건 타입. 대상 ID는 퀘스트 ID </summary>
        public const int QuestRewardedType = 0;
        /// <summary> 그룹 ID가 0일 경우 전체 그룹 </summary>
        public const int AllGroupId = 0;
        /// <summary> 이벤트가 아닌 퀘스트 </summary>
        public const int NoEvent = 0;
    }
}