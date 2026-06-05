namespace Yes
{
    /// <summary>Optional configuration for the YES SDK.</summary>
    public sealed class YesSDKConfig
    {
        /// <summary>When true, the SDK logs every bridge message via <see cref="UnityEngine.Debug.Log"/>.</summary>
        public bool Debug = false;

        /// <summary>Per-request timeout in milliseconds. Default 10s, matching the JS SDK.</summary>
        public int TimeoutMs = 10000;

        /// <summary>
        /// When true (default), the Editor and standalone builds use <see cref="Internal.MockProvider"/>.
        /// Disable to force <see cref="Internal.WebGLProvider"/> in non-WebGL builds (only useful for
        /// debugging the bridge layer itself).
        /// </summary>
        public bool UseMockProviderOutsideWebGL = true;
    }
}
