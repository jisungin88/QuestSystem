namespace Quest.State
{
    /// <summary> 외부에 보여주는 퀘스트 상태(읽기 전용) </summary>
    public readonly struct QuestView
    {
        public int QuestId { get; }
        public QuestState State { get; }
        public long Progress { get; }
        public long TargetValue { get; }

        public QuestView(int questId, QuestState state, long progress, long targetValue)
        {
            QuestId = questId;
            State = state;
            Progress = progress;
            TargetValue = targetValue;
        }
    }
}