using Yes.Internal;
using NUnit.Framework;

namespace Yes.Tests
{
    public class RequestIdTests
    {
        [Test]
        public void New_ReturnsTimestampDashSuffix()
        {
            var id = RequestId.New();
            Assert.That(id, Does.Match(@"^\d+-[0-9a-z]{9}$"));
        }

        [Test]
        public void New_GeneratesUniqueValues()
        {
            var seen = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < 1000; i++)
            {
                Assert.IsTrue(seen.Add(RequestId.New()), "Duplicate request id generated");
            }
        }
    }
}
