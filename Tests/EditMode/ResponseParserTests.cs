using Yes.Internal;
using NUnit.Framework;

namespace Yes.Tests
{
    public class ResponseParserTests
    {
        [Test]
        public void ExtractValue_FindsTopLevelObject()
        {
            var json = "{\"type\":\"yes:submitScore:response\",\"requestId\":\"abc\",\"success\":true,\"data\":{\"isNewBest\":true,\"rank\":5,\"score\":100}}";
            var data = ResponseParser.ExtractValue(json, "data");
            Assert.AreEqual("{\"isNewBest\":true,\"rank\":5,\"score\":100}", data);
        }

        [Test]
        public void ExtractValue_FindsString()
        {
            var json = "{\"requestId\":\"abc-123\",\"success\":false,\"error\":\"oops\"}";
            var err = ResponseParser.ExtractValue(json, "error");
            Assert.AreEqual("\"oops\"", err);
        }

        [Test]
        public void ExtractValue_FindsBoolean()
        {
            var json = "{\"success\":true,\"data\":null}";
            Assert.AreEqual("true", ResponseParser.ExtractValue(json, "success"));
            Assert.AreEqual("null", ResponseParser.ExtractValue(json, "data"));
        }

        [Test]
        public void ExtractValue_IgnoresKeysInsideNestedObjects()
        {
            var json = "{\"data\":{\"data\":\"inner\"},\"success\":true}";
            var outer = ResponseParser.ExtractValue(json, "data");
            Assert.AreEqual("{\"data\":\"inner\"}", outer);
        }

        [Test]
        public void ExtractValue_IgnoresKeysInsideStrings()
        {
            var json = "{\"label\":\"\\\"data\\\": fake\",\"data\":42}";
            Assert.AreEqual("42", ResponseParser.ExtractValue(json, "data"));
        }

        [Test]
        public void ExtractValue_ReturnsNullWhenAbsent()
        {
            var json = "{\"success\":true}";
            Assert.IsNull(ResponseParser.ExtractValue(json, "data"));
        }
    }
}
