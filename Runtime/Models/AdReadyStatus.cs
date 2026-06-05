using System;

namespace Yes
{
    /// <summary>Reports whether an ad is currently ready to show.</summary>
    [Serializable]
    public sealed class AdReadyStatus
    {
        public bool ready;
    }
}
