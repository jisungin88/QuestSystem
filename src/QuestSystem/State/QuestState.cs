namespace Quest.State
{
    /// <summary> 퀘스트 진행 상태 </summary>
    public enum QuestState
    {
        Locked,
        InProgress,
        Completed,
        Rewarded,
        Expired,
    }
}