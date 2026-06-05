# YES SDK for Unity

Unity SDK for the **YES** entertainment platform. Submit scores, fetch the current player, show
rewarded and interstitial ads, trigger haptic feedback, and request coin purchases — all from
your Unity WebGL build.

Mirrors the YES JavaScript SDK 1:1.

- **Unity:** 2021.3 LTS or newer
- **Platform:** WebGL (Editor and other platforms use a built-in mock provider)
- **Async style:** `Task<T>` / `async`/`await`

## Install

In Unity, open **Window → Package Manager → + → Add package from git URL** and paste:

```
https://github.com/playonyes/yes-sdk-unity.git#v1.0.0
```

Pin to a release by keeping the `#v1.0.0` tag; drop it to track the latest commit on the default branch.

## Quickstart

```csharp
using Yes;
using UnityEngine;

public class Game : MonoBehaviour
{
    private async void Start()
    {
        YesSDK.OnReady(() => Debug.Log($"YES SDK ready (v{YesSDK.Version})"));

        var result = await YesSDK.SubmitScoreAsync(1000);
        if (result.isNewBest) Debug.Log($"New best! Rank #{result.rank}");
    }
}
```

## API

### Score

```csharp
Task<SubmitScoreResult> YesSDK.SubmitScoreAsync(int score, SubmitScoreOptions options = null);
```

- `score` must be non-negative.
- `options.MetadataJson` is a pre-serialised JSON object string (e.g. `{"level":5}`) attached to
  the score. Unity's `JsonUtility` can't serialise arbitrary dictionaries, so callers serialise
  their own metadata. Invalid JSON is silently dropped.

### Player

```csharp
Task<Player> YesSDK.GetPlayerAsync();   // id, username, avatarUrl
string YesSDK.GetLanguage();            // "en", "tr", …
```

### Ads

```csharp
Task<RewardedAdResult>     YesSDK.ShowRewardedAdAsync();
Task<AdReadyStatus>        YesSDK.IsRewardedAdReadyAsync();
Task<InterstitialAdResult> YesSDK.ShowInterstitialAdAsync();
Task<AdReadyStatus>        YesSDK.IsInterstitialAdReadyAsync();
```

Interstitials are rate-limited platform-side (30s grace, 90s cooldown, max 6/session). When
rate-limited, `ShowInterstitialAdAsync` resolves with `shown: false, errorCode: "RATE_LIMITED"`.

### Haptic

```csharp
YesSDK.Haptic();                            // medium impact (default)
YesSDK.Haptic(HapticStyle.Light);
YesSDK.Haptic(HapticStyle.Heavy);
YesSDK.Haptic(HapticStyle.Success);
YesSDK.Haptic(HapticStyle.Warning);
YesSDK.Haptic(HapticStyle.Error);
YesSDK.Haptic(HapticStyle.Selection);
```

Fire-and-forget — returns immediately.

### Purchase

```csharp
Task<PurchaseResult> YesSDK.PurchaseAsync(PurchaseTier tier, PurchaseOptions options = null);
```

Platform tiers (coin pricing is platform-controlled):

| Tier            | Coins |
| --------------- | ----- |
| `PurchaseTier.Tier1` |    50 |
| `PurchaseTier.Tier2` |   150 |
| `PurchaseTier.Tier3` |   500 |
| `PurchaseTier.Tier4` |  1000 |

```csharp
var r = await YesSDK.PurchaseAsync(PurchaseTier.Tier2, new PurchaseOptions("Unlock Level Pack"));
if (r.success)               { /* grant content */ }
else if (r.reason == "cancelled") { /* player tapped Cancel */ }
else if (r.reason == "insufficient_funds") { /* show top-up UI */ }
```

## Configuration

Optional — defaults are sensible.

```csharp
YesSDK.Configure(new YesSDKConfig {
    Debug = true,
    TimeoutMs = 15000,
});
```

`Configure` must be called before the first SDK method to affect the timeout.

## Editor / standalone testing

Outside WebGL builds the SDK uses a built-in mock provider that returns realistic responses
(matching the JS SDK's own standalone mock). You can play-test every API in the Editor without
a host shell. See `Samples~/BasicIntegration` for a ready-to-go demo scene.

## How it works

In WebGL builds the SDK speaks the same `postMessage` protocol as the JS SDK:

```
Unity (C#) ──jslib──> postMessage ──> host app (React Native WebView / iframe parent)
                                          │
                          response ◀──────┘
                          (window 'message' → SendMessage → YesSDK)
```

All async methods round-trip through this bridge with a configurable timeout (10 s default).

## License

MIT
