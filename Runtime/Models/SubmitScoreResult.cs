using System;

namespace Yes
{
    /// <summary>
    /// Result returned by <see cref="YesSDK.SubmitScoreAsync"/>.
    /// </summary>
    [Serializable]
    public sealed class SubmitScoreResult
    {
        /// <summary>Whether the submitted score is a new personal best.</summary>
        public bool isNewBest;

        /// <summary>Player rank on the leaderboard after this submission.</summary>
        public int rank;

        /// <summary>The score that was submitted.</summary>
        public int score;
    }
}
