using System.Collections.Generic;
using Quest.State;

namespace Quest.Tests
{
    /// <summary> 테스트용 가짜 보상 지급 클래스 </summary>
    public class FakeRewardGranter : IRewardGranter
    {
        private readonly HashSet<RewardKey> _grantedKeys = new HashSet<RewardKey>();

        public bool IsFailing { get; set; }
        public int GrantCount => _grantedKeys.Count;

        public bool Grant(int rewardId, RewardKey key)
        {
            if (IsFailing)
                return false;

            _grantedKeys.Add(key);
            return true;
        }
    }
}