# Changelog

All notable changes to this package are documented here.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and
this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-05-19

### Added
- Initial release. Mirrors the YES JavaScript SDK 1:1.
- `YesSDK.SubmitScoreAsync` — submit scores with optional metadata.
- `YesSDK.GetPlayerAsync` / `YesSDK.GetLanguage` — current player and app language.
- `YesSDK.ShowRewardedAdAsync` / `IsRewardedAdReadyAsync`.
- `YesSDK.ShowInterstitialAdAsync` / `IsInterstitialAdReadyAsync`.
- `YesSDK.Haptic` — fire-and-forget haptic feedback.
- `YesSDK.PurchaseAsync` — platform-tier coin purchases.
- `YesSDK.OnReady` / `YesSDK.IsReady` — readiness handshake.
- WebGL bridge via `YesBridge.jslib`.
- `MockProvider` for Editor and standalone play-testing.
- EditMode tests covering pending-request lifecycle, request IDs, JSON round-trips, and mock provider behaviour.
