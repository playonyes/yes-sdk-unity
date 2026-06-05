using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Yes.Internal;
using UnityEngine;

namespace Yes
{
    /// <summary>
    /// Public entry point for the YES SDK. All methods are static and safe to call from
    /// any script — the provider is initialised the first time it is needed.
    /// </summary>
    /// <remarks>
    /// In WebGL builds the SDK communicates with the host application via
    /// <c>postMessage</c>. In the Editor and other platforms a mock provider returns
    /// realistic stubbed responses so games can be developed without a host shell.
    /// </remarks>
    public static class YesSDK
    {
        /// <summary>SDK version string.</summary>
        public const string Version = "1.0.0";

        private static IYesProvider _provider;
        private static YesSDKConfig _config = new YesSDKConfig();
        private static bool _isReady;
        private static readonly List<Action> _readyCallbacks = new List<Action>();
        private static readonly object _lock = new object();

        /// <summary>True once the SDK has finished bootstrapping.</summary>
        public static bool IsReady => _isReady;

        /// <summary>
        /// Apply a custom configuration. Must be called before the first SDK method to
        /// take effect on the request timeout; the debug flag is honoured at any time.
        /// </summary>
        public static void Configure(YesSDKConfig config)
        {
            _config = config ?? new YesSDKConfig();
        }

        /// <summary>
        /// Registers a callback for when the SDK is ready. Invoked immediately if the SDK
        /// has already finished initialising.
        /// </summary>
        public static void OnReady(Action callback)
        {
            if (callback == null) return;
            EnsureBootstrapped();
            lock (_lock)
            {
                if (_isReady) { callback(); return; }
                _readyCallbacks.Add(callback);
            }
        }

        // ───────────────────────────────────── Score ─────────────────────────────────────

        /// <summary>
        /// Submits a score to the leaderboard.
        /// </summary>
        /// <param name="score">Score to submit. Must be non-negative.</param>
        /// <param name="options">Optional metadata.</param>
        public static Task<SubmitScoreResult> SubmitScoreAsync(int score, SubmitScoreOptions options = null)
        {
            if (score < 0) throw new ArgumentOutOfRangeException(nameof(score), "Score must be non-negative.");
            EnsureBootstrapped();
            string payload = BuildSubmitScorePayload(score, options);
            return _provider.SendAsync<SubmitScoreResult>("yes:submitScore", payload);
        }

        // ───────────────────────────────────── Player ────────────────────────────────────

        /// <summary>Returns the current player's profile (id, username, avatarUrl).</summary>
        public static Task<Player> GetPlayerAsync()
        {
            EnsureBootstrapped();
            return _provider.SendAsync<Player>("yes:getPlayer", null);
        }

        /// <summary>Returns the app's current language code (e.g. <c>"en"</c>, <c>"tr"</c>).</summary>
        public static string GetLanguage()
        {
            EnsureBootstrapped();
            return _provider.GetLanguage();
        }

        // ──────────────────────────────────── Ads ────────────────────────────────────────

        public static Task<RewardedAdResult> ShowRewardedAdAsync()
        {
            EnsureBootstrapped();
            return _provider.SendAsync<RewardedAdResult>("yes:showRewardedAd", null);
        }

        public static Task<AdReadyStatus> IsRewardedAdReadyAsync()
        {
            EnsureBootstrapped();
            return _provider.SendAsync<AdReadyStatus>("yes:isRewardedAdReady", null);
        }

        public static Task<InterstitialAdResult> ShowInterstitialAdAsync()
        {
            EnsureBootstrapped();
            return _provider.SendAsync<InterstitialAdResult>("yes:showInterstitialAd", null);
        }

        public static Task<AdReadyStatus> IsInterstitialAdReadyAsync()
        {
            EnsureBootstrapped();
            return _provider.SendAsync<AdReadyStatus>("yes:isInterstitialAdReady", null);
        }

        // ──────────────────────────────────── Haptic ─────────────────────────────────────

        /// <summary>Triggers haptic feedback on the host device. Fire-and-forget.</summary>
        public static void Haptic(HapticStyle style = HapticStyle.Medium)
        {
            EnsureBootstrapped();
            string payload = $"{{\"style\":\"{style.ToWireString()}\"}}";
            _provider.Fire("yes:haptic", payload);
        }

        // ─────────────────────────────────── Purchase ────────────────────────────────────

        /// <summary>Requests a coin purchase at one of the platform-defined tiers.</summary>
        public static Task<PurchaseResult> PurchaseAsync(PurchaseTier tier, PurchaseOptions options = null)
        {
            EnsureBootstrapped();
            string label = options?.Label;
            string payload = string.IsNullOrEmpty(label)
                ? $"{{\"tierId\":\"{tier.ToWireString()}\"}}"
                : $"{{\"tierId\":\"{tier.ToWireString()}\",\"label\":\"{JsonUtil.EscapeString(label)}\"}}";
            return _provider.SendAsync<PurchaseResult>("yes:purchase", payload);
        }

        // ────────────────────────────────── Internal ─────────────────────────────────────

        internal static string BuildSubmitScorePayload(int score, SubmitScoreOptions options)
        {
            string metadata = options?.MetadataJson;
            if (string.IsNullOrEmpty(metadata) || !JsonUtil.LooksLikeJsonObject(metadata))
            {
                return $"{{\"score\":{score}}}";
            }
            return $"{{\"score\":{score},\"metadata\":{metadata}}}";
        }

        private static void EnsureBootstrapped()
        {
            if (_provider != null) return;
            lock (_lock)
            {
                if (_provider != null) return;
                _provider = CreateProvider();
                SignalReady();
            }
        }

        private static IYesProvider CreateProvider()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var provider = new WebGLProvider(_config.TimeoutMs, _config.Debug);
            var handlerObj = new GameObject(YesCallbackHandler.GameObjectName);
            UnityEngine.Object.DontDestroyOnLoad(handlerObj);
            handlerObj.hideFlags = HideFlags.HideAndDontSave;
            var handler = handlerObj.AddComponent<YesCallbackHandler>();
            handler.Bind(provider);
            provider.InstallListener(YesCallbackHandler.GameObjectName);
            provider.NotifyGameReady();
            return provider;
#else
            if (_config.UseMockProviderOutsideWebGL)
            {
                return new MockProvider();
            }
            return new WebGLProvider(_config.TimeoutMs, _config.Debug);
#endif
        }

        private static void SignalReady()
        {
            _isReady = true;
            List<Action> snapshot;
            lock (_lock)
            {
                snapshot = new List<Action>(_readyCallbacks);
                _readyCallbacks.Clear();
            }
            foreach (var cb in snapshot)
            {
                try { cb(); }
                catch (Exception e) { Debug.LogException(e); }
            }
        }

        // Test hooks ─────────────────────────────────────────────────────────────────────

        internal static void ResetForTests()
        {
            lock (_lock)
            {
                _provider = null;
                _config = new YesSDKConfig();
                _isReady = false;
                _readyCallbacks.Clear();
            }
        }

        internal static void InjectProviderForTests(IYesProvider provider)
        {
            lock (_lock)
            {
                _provider = provider;
                SignalReady();
            }
        }
    }
}
