using System;
using System.Text;
using Yes;
using UnityEngine;

namespace Yes.Samples
{
    /// <summary>
    /// Drop this script onto any GameObject in a scene and press Play. The on-screen
    /// IMGUI exercises every YES SDK API end-to-end. In the Editor it runs against
    /// the mock provider; in a WebGL build it talks to the real host app.
    /// </summary>
    public class YesSDKDemo : MonoBehaviour
    {
        private readonly StringBuilder _log = new StringBuilder();
        private Vector2 _scroll;
        private string _scoreInput = "1000";

        private void Start()
        {
            YesSDK.OnReady(() => Log($"SDK ready (v{YesSDK.Version}, lang={YesSDK.GetLanguage()})"));
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 10, 360, Screen.height - 20), GUI.skin.box);
            GUILayout.Label("YES SDK demo", GUI.skin.label);

            GUILayout.Space(4);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Score:", GUILayout.Width(50));
            _scoreInput = GUILayout.TextField(_scoreInput, GUILayout.Width(120));
            if (GUILayout.Button("Submit"))
            {
                if (int.TryParse(_scoreInput, out var s)) _ = SubmitScore(s);
                else Log("Invalid score input");
            }
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Get Player"))           _ = GetPlayer();
            if (GUILayout.Button("Show Rewarded Ad"))     _ = ShowRewardedAd();
            if (GUILayout.Button("Is Rewarded Ready?"))   _ = IsRewardedReady();
            if (GUILayout.Button("Show Interstitial"))    _ = ShowInterstitial();
            if (GUILayout.Button("Is Interstitial Ready?")) _ = IsInterstitialReady();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Haptic·Light"))  YesSDK.Haptic(HapticStyle.Light);
            if (GUILayout.Button("Haptic·Medium")) YesSDK.Haptic(HapticStyle.Medium);
            if (GUILayout.Button("Haptic·Heavy"))  YesSDK.Haptic(HapticStyle.Heavy);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Tier1 (50)"))   _ = Purchase(PurchaseTier.Tier1);
            if (GUILayout.Button("Tier2 (150)"))  _ = Purchase(PurchaseTier.Tier2);
            if (GUILayout.Button("Tier3 (500)"))  _ = Purchase(PurchaseTier.Tier3);
            if (GUILayout.Button("Tier4 (1000)")) _ = Purchase(PurchaseTier.Tier4);
            GUILayout.EndHorizontal();

            GUILayout.Space(8);
            GUILayout.Label("Log");
            _scroll = GUILayout.BeginScrollView(_scroll);
            GUILayout.TextArea(_log.ToString(), GUILayout.ExpandHeight(true));
            GUILayout.EndScrollView();

            GUILayout.EndArea();
        }

        private async System.Threading.Tasks.Task SubmitScore(int score)
        {
            try
            {
                var r = await YesSDK.SubmitScoreAsync(score, new SubmitScoreOptions("{\"source\":\"demo\"}"));
                Log($"submitScore → rank #{r.rank}{(r.isNewBest ? " (new best!)" : "")}");
            }
            catch (Exception e) { Log($"submitScore ✗ {e.Message}"); }
        }

        private async System.Threading.Tasks.Task GetPlayer()
        {
            try
            {
                var p = await YesSDK.GetPlayerAsync();
                Log($"player → id={p.id} name={p.username}");
            }
            catch (Exception e) { Log($"getPlayer ✗ {e.Message}"); }
        }

        private async System.Threading.Tasks.Task ShowRewardedAd()
        {
            try
            {
                var r = await YesSDK.ShowRewardedAdAsync();
                Log(r.rewarded ? "rewarded ✓" : $"rewarded ✗ {r.errorCode}");
            }
            catch (Exception e) { Log($"rewardedAd ✗ {e.Message}"); }
        }

        private async System.Threading.Tasks.Task IsRewardedReady()
        {
            var s = await YesSDK.IsRewardedAdReadyAsync();
            Log($"rewardedReady → {s.ready}");
        }

        private async System.Threading.Tasks.Task ShowInterstitial()
        {
            var r = await YesSDK.ShowInterstitialAdAsync();
            Log(r.shown ? "interstitial ✓" : $"interstitial ✗ {r.errorCode}");
        }

        private async System.Threading.Tasks.Task IsInterstitialReady()
        {
            var s = await YesSDK.IsInterstitialAdReadyAsync();
            Log($"interstitialReady → {s.ready}");
        }

        private async System.Threading.Tasks.Task Purchase(PurchaseTier tier)
        {
            try
            {
                var r = await YesSDK.PurchaseAsync(tier, new PurchaseOptions("Demo purchase"));
                Log(r.success
                    ? $"purchase ✓ {r.tierId} (-{r.coinsSpent} coins)"
                    : $"purchase ✗ {r.reason}");
            }
            catch (Exception e) { Log($"purchase ✗ {e.Message}"); }
        }

        private void Log(string line)
        {
            _log.Insert(0, line + "\n");
            Debug.Log("[YES Demo] " + line);
        }
    }
}
