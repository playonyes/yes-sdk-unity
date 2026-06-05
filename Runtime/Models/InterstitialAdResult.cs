using System;

namespace Yes
{
    /// <summary>Result of <see cref="YesSDK.ShowInterstitialAdAsync"/>.</summary>
    [Serializable]
    public sealed class InterstitialAdResult
    {
        /// <summary>True when the interstitial was displayed.</summary>
        public bool shown;

        /// <summary>Optional error code: NOT_LOADED, RATE_LIMITED, FAILED_TO_SHOW, UNKNOWN.</summary>
        public string errorCode;

        /// <summary>Optional human-readable error message.</summary>
        public string errorMessage;
    }
}
