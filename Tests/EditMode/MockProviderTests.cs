using System.Threading.Tasks;
using Yes.Internal;
using NUnit.Framework;
using UnityEngine.TestTools;
using System.Collections;
using UnityEngine;

namespace Yes.Tests
{
    public class MockProviderTests
    {
        [UnityTest]
        public IEnumerator SubmitScore_ReturnsRealisticShape()
        {
            var mock = new MockProvider(new System.Random(42));
            var task = mock.SendAsync<SubmitScoreResult>("yes:submitScore", "{\"score\":250}");
            yield return WaitForTask(task);
            Assert.IsNotNull(task.Result);
            Assert.AreEqual(250, task.Result.score);
            Assert.AreEqual(5, task.Result.rank);
        }

        [UnityTest]
        public IEnumerator SubmitScore_TracksPersonalBest()
        {
            var mock = new MockProvider(new System.Random(1));

            var t1 = mock.SendAsync<SubmitScoreResult>("yes:submitScore", "{\"score\":100}");
            yield return WaitForTask(t1);
            Assert.IsTrue(t1.Result.isNewBest, "First score should be best");

            var t2 = mock.SendAsync<SubmitScoreResult>("yes:submitScore", "{\"score\":50}");
            yield return WaitForTask(t2);
            Assert.IsFalse(t2.Result.isNewBest, "Lower score is not best");

            var t3 = mock.SendAsync<SubmitScoreResult>("yes:submitScore", "{\"score\":200}");
            yield return WaitForTask(t3);
            Assert.IsTrue(t3.Result.isNewBest, "Higher score is new best");
        }

        [UnityTest]
        public IEnumerator GetPlayer_ReturnsStubbedPlayer()
        {
            var mock = new MockProvider(new System.Random(0));
            var task = mock.SendAsync<Player>("yes:getPlayer", null);
            yield return WaitForTask(task);
            Assert.IsNotNull(task.Result);
            Assert.AreEqual("mock-user-123", task.Result.id);
            Assert.AreEqual("TestPlayer", task.Result.username);
        }

        [UnityTest]
        public IEnumerator Purchase_ParsesTierFromPayload()
        {
            var mock = new MockProvider(new System.Random(0));
            var task = mock.SendAsync<PurchaseResult>("yes:purchase", "{\"tierId\":\"tier_3\"}");
            yield return WaitForTask(task);
            Assert.IsNotNull(task.Result);
            Assert.AreEqual("tier_3", task.Result.tierId);
        }

        [Test]
        public void GetLanguage_ReturnsEnOrTr()
        {
            var mock = new MockProvider();
            var lang = mock.GetLanguage();
            Assert.That(lang, Is.EqualTo("en").Or.EqualTo("tr"));
        }

        [Test]
        public void Fire_DoesNotThrow()
        {
            var mock = new MockProvider();
            Assert.DoesNotThrow(() => mock.Fire("yes:haptic", "{\"style\":\"medium\"}"));
        }

        private static IEnumerator WaitForTask(Task task)
        {
            while (!task.IsCompleted) yield return null;
            if (task.IsFaulted) throw task.Exception;
        }
    }
}
