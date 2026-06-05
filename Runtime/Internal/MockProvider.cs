using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Yes.Internal
{
    /// <summary>
    /// In-memory provider used in the Editor and standalone builds where no host app
    /// is available. Returns realistic responses that match the JS SDK's own standalone
    /// mock so games can be developed and play-tested without a WebView shell.
    /// </summary>
    internal sealed class MockProvider : IYesProvider
    {
        private readonly System.Random _rng;
        private int _bestScore = 0;

        public MockProvider() : this(new System.Random()) { }

        internal MockProvider(System.Random rng)
        {
            _rng = rng;
        }

        public async Task<TResponse> SendAsync<TResponse>(string type, string payloadJson) where TResponse : class
        {
            await Task.Yield();
            await Task.Delay(_rng.Next(50, 200));

            string dataJson = BuildMockData(type, payloadJson);
            if (string.IsNullOrEmpty(dataJson)) return null;
            return JsonUtility.FromJson<TResponse>(dataJson);
        }

        public void Fire(string type, string payloadJson)
        {
            Debug.Log($"[YES SDK · mock] fire {type} payload={payloadJson ?? "null"}");
        }

        public string GetLanguage()
        {
            return Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en";
        }

        public void NotifyGameReady()
        {
            Debug.Log("[YES SDK · mock] gameReady");
        }

        private string BuildMockData(string type, string payloadJson)
        {
            switch (type)
            {
                case "yes:submitScore":
                {
                    int score = ExtractInt(payloadJson, "score");
                    bool isNewBest = score > _bestScore;
                    if (isNewBest) _bestScore = score;
                    return $"{{\"isNewBest\":{(isNewBest ? "true" : "false")},\"rank\":5,\"score\":{score}}}";
                }
                case "yes:getPlayer":
                    return "{\"id\":\"mock-user-123\",\"username\":\"TestPlayer\",\"avatarUrl\":\"\"}";

                case "yes:showRewardedAd":
                    return _rng.NextDouble() > 0.2
                        ? "{\"rewarded\":true}"
                        : "{\"rewarded\":false,\"errorCode\":\"USER_DISMISSED\",\"errorMessage\":\"User closed the ad\"}";

                case "yes:isRewardedAdReady":
                    return _rng.NextDouble() > 0.3 ? "{\"ready\":true}" : "{\"ready\":false}";

                case "yes:showInterstitialAd":
                    return _rng.NextDouble() > 0.1
                        ? "{\"shown\":true}"
                        : "{\"shown\":false,\"errorCode\":\"NOT_LOADED\",\"errorMessage\":\"No interstitial ad available\"}";

                case "yes:isInterstitialAdReady":
                    return _rng.NextDouble() > 0.3 ? "{\"ready\":true}" : "{\"ready\":false}";

                case "yes:purchase":
                {
                    string tier = ExtractString(payloadJson, "tierId") ?? "tier_1";
                    int coins = tier == "tier_1" ? 50 : tier == "tier_2" ? 150 : tier == "tier_3" ? 500 : 1000;
                    return _rng.NextDouble() > 0.1
                        ? $"{{\"success\":true,\"tierId\":\"{tier}\",\"coinsSpent\":{coins}}}"
                        : $"{{\"success\":false,\"tierId\":\"{tier}\",\"reason\":\"cancelled\"}}";
                }

                default:
                    return null;
            }
        }

        private static int ExtractInt(string json, string key)
        {
            var raw = ResponseParser.ExtractValue(json, key);
            if (string.IsNullOrEmpty(raw)) return 0;
            return int.TryParse(raw, out var v) ? v : 0;
        }

        private static string ExtractString(string json, string key)
        {
            var raw = ResponseParser.ExtractValue(json, key);
            if (string.IsNullOrEmpty(raw)) return null;
            if (raw.Length >= 2 && raw[0] == '"' && raw[raw.Length - 1] == '"')
            {
                return raw.Substring(1, raw.Length - 2);
            }
            return raw;
        }
    }
}
