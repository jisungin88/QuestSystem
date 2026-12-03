namespace Quest.State
{
    /// <summary> 보상 수령 결과 </summary>
    public enum ClaimResult
    {
        Success,
        NotCompleted,
        AlreadyRewarded,
        GrantFailed,
        Expired,
    }
}