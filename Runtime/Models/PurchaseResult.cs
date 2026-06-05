using System;

namespace Yes
{
    /// <summary>Result returned by <see cref="YesSDK.PurchaseAsync"/>.</summary>
    [Serializable]
    public sealed class PurchaseResult
    {
        /// <summary>True when the purchase was completed.</summary>
        public bool success;

        /// <summary>The tier that was purchased (wire format: <c>tier_1</c>..<c>tier_4</c>).</summary>
        public string tierId;

        /// <summary>Number of coins spent on a successful purchase.</summary>
        public int coinsSpent;

        /// <summary>Failure reason when <see cref="success"/> is false: <c>cancelled</c>, <c>insufficient_funds</c>, or <c>error</c>.</summary>
        public string reason;
    }
}
