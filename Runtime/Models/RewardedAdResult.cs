using System;

namespace Yes
{
    /// <summary>Result of <see cref="YesSDK.ShowRewardedAdAsync"/>.</summary>
    [Serializable]
    public sealed class RewardedAdResult
    {
        /// <summary>True when the user finished the ad and earned the reward.</summary>
        public bool rewarded;

        /// <summary>Optional error code: NOT_LOADED, USER_DISMISSED, FAILED_TO_SHOW, UNKNOWN.</summary>
        public string errorCode;

        /// <summary>Optional human-readable error message.</summary>
        public string errorMessage;
    }
}
