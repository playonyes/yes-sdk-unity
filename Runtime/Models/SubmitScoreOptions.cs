using System;

namespace Yes
{
    /// <summary>
    /// Options for <see cref="YesSDK.SubmitScoreAsync"/>.
    /// </summary>
    [Serializable]
    public sealed class SubmitScoreOptions
    {
        /// <summary>
        /// Pre-serialised JSON object string stored alongside the score (e.g. <c>{"level":5}</c>).
        /// Unity's JsonUtility cannot serialise arbitrary dictionaries, so callers serialise their
        /// own metadata. Must be a JSON object or null. Strings that aren't valid JSON are rejected
        /// by the host app.
        /// </summary>
        public string MetadataJson;

        public SubmitScoreOptions() { }

        public SubmitScoreOptions(string metadataJson)
        {
            MetadataJson = metadataJson;
        }
    }
}
