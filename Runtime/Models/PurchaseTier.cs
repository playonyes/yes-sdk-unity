namespace Yes
{
    /// <summary>
    /// Platform-defined coin purchase tiers. The wire value is <c>tier_1</c>..<c>tier_4</c>.
    /// Coin pricing is controlled by the platform; developers just pick a tier.
    /// </summary>
    public enum PurchaseTier
    {
        /// <summary>50 coins.</summary>
        Tier1,
        /// <summary>150 coins.</summary>
        Tier2,
        /// <summary>500 coins.</summary>
        Tier3,
        /// <summary>1000 coins.</summary>
        Tier4
    }

    internal static class PurchaseTierExtensions
    {
        public static string ToWireString(this PurchaseTier tier)
        {
            switch (tier)
            {
                case PurchaseTier.Tier1: return "tier_1";
                case PurchaseTier.Tier2: return "tier_2";
                case PurchaseTier.Tier3: return "tier_3";
                case PurchaseTier.Tier4: return "tier_4";
                default: return "tier_1";
            }
        }
    }
}
