namespace Yes
{
    /// <summary>
    /// Haptic feedback style for <see cref="YesSDK.Haptic"/>. The wire value sent to the host
    /// is the lowercase enum name (e.g. <c>HapticStyle.Selection</c> → <c>"selection"</c>),
    /// matching the JS SDK.
    /// </summary>
    public enum HapticStyle
    {
        Light,
        Medium,
        Heavy,
        Success,
        Warning,
        Error,
        Selection
    }

    internal static class HapticStyleExtensions
    {
        public static string ToWireString(this HapticStyle style)
        {
            switch (style)
            {
                case HapticStyle.Light:     return "light";
                case HapticStyle.Medium:    return "medium";
                case HapticStyle.Heavy:     return "heavy";
                case HapticStyle.Success:   return "success";
                case HapticStyle.Warning:   return "warning";
                case HapticStyle.Error:     return "error";
                case HapticStyle.Selection: return "selection";
                default:                    return "medium";
            }
        }
    }
}
