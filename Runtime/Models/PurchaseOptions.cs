using System;

namespace Yes
{
    /// <summary>Options for <see cref="YesSDK.PurchaseAsync"/>.</summary>
    [Serializable]
    public sealed class PurchaseOptions
    {
        /// <summary>Display label shown in the host's confirmation modal (e.g. "Unlock Level Pack").</summary>
        public string Label;

        public PurchaseOptions() { }

        public PurchaseOptions(string label)
        {
            Label = label;
        }
    }
}
