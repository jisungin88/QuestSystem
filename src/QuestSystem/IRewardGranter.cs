using Quest.State;

namespace Quest
{
    /// <summary> 보상 지급을 게임쪽에서 한다 </summary>
    public interface IRewardGranter
    {
        /// <summary>
        /// 지급 성공 시 true. 같은 키로 호출되면 중복 지급 없이 true
        /// </summary>
        bool Grant(int rewardId, RewardKey key);
    }
}