using Yes.Internal;
using NUnit.Framework;
using UnityEngine;

namespace Yes.Tests
{
    public class JsonPayloadTests
    {
        [Test]
        public void SubmitScoreResult_RoundTrips()
        {
            var json = "{\"isNewBest\":true,\"rank\":3,\"score\":1500}";
            var result = JsonUtility.FromJson<SubmitScoreResult>(json);
            Assert.IsTrue(result.isNewBest);
            Assert.AreEqual(3, result.rank);
            Assert.AreEqual(1500, result.score);
        }

        [Test]
        public void Player_RoundTrips()
        {
            var json = "{\"id\":\"u1\",\"username\":\"Ada\",\"avatarUrl\":\"https://x/y.png\"}";
            var p = JsonUtility.FromJson<Player>(json);
            Assert.AreEqual("u1", p.id);
            Assert.AreEqual("Ada", p.username);
            Assert.AreEqual("https://x/y.png", p.avatarUrl);
        }

        [Test]
        public void RewardedAdResult_ParsesErrorVariant()
        {
            var json = "{\"rewarded\":false,\"errorCode\":\"USER_DISMISSED\",\"errorMessage\":\"closed\"}";
            var r = JsonUtility.FromJson<RewardedAdResult>(json);
            Assert.IsFalse(r.rewarded);
            Assert.AreEqual("USER_DISMISSED", r.errorCode);
            Assert.AreEqual("closed", r.errorMessage);
        }

        [Test]
        public void InterstitialAdResult_ParsesSuccessVariant()
        {
            var json = "{\"shown\":true}";
            var r = JsonUtility.FromJson<InterstitialAdResult>(json);
            Assert.IsTrue(r.shown);
            Assert.IsNullOrEmpty(r.errorCode);
        }

        [Test]
        public void PurchaseResult_ParsesSuccessAndFailure()
        {
            var ok = JsonUtility.FromJson<PurchaseResult>("{\"success\":true,\"tierId\":\"tier_2\",\"coinsSpent\":150}");
            Assert.IsTrue(ok.success);
            Assert.AreEqual("tier_2", ok.tierId);
            Assert.AreEqual(150, ok.coinsSpent);

            var fail = JsonUtility.FromJson<PurchaseResult>("{\"success\":false,\"reason\":\"cancelled\"}");
            Assert.IsFalse(fail.success);
            Assert.AreEqual("cancelled", fail.reason);
        }

        [Test]
        public void BuildSubmitScorePayload_OmitsMetadataWhenAbsent()
        {
            var payload = YesSDK.BuildSubmitScorePayload(100, null);
            Assert.AreEqual("{\"score\":100}", payload);
        }

        [Test]
        public void BuildSubmitScorePayload_IncludesValidMetadata()
        {
            var payload = YesSDK.BuildSubmitScorePayload(100, new SubmitScoreOptions("{\"level\":5}"));
            Assert.AreEqual("{\"score\":100,\"metadata\":{\"level\":5}}", payload);
        }

        [Test]
        public void BuildSubmitScorePayload_DropsInvalidMetadata()
        {
            var payload = YesSDK.BuildSubmitScorePayload(100, new SubmitScoreOptions("not json"));
            Assert.AreEqual("{\"score\":100}", payload);
        }

        [Test]
        public void HapticStyle_WireValuesAreLowercase()
        {
            Assert.AreEqual("light", HapticStyle.Light.ToWireString());
            Assert.AreEqual("medium", HapticStyle.Medium.ToWireString());
            Assert.AreEqual("heavy", HapticStyle.Heavy.ToWireString());
            Assert.AreEqual("success", HapticStyle.Success.ToWireString());
            Assert.AreEqual("warning", HapticStyle.Warning.ToWireString());
            Assert.AreEqual("error", HapticStyle.Error.ToWireString());
            Assert.AreEqual("selection", HapticStyle.Selection.ToWireString());
        }

        [Test]
        public void PurchaseTier_WireValuesAreSnake()
        {
            Assert.AreEqual("tier_1", PurchaseTier.Tier1.ToWireString());
            Assert.AreEqual("tier_4", PurchaseTier.Tier4.ToWireString());
        }

        [Test]
        public void JsonUtil_EscapeString_HandlesQuotesAndControlChars()
        {
            Assert.AreEqual("a\\\"b", JsonUtil.EscapeString("a\"b"));
            Assert.AreEqual("a\\nb", JsonUtil.EscapeString("a\nb"));
            Assert.AreEqual("a\\\\b", JsonUtil.EscapeString("a\\b"));
        }
    }
}
