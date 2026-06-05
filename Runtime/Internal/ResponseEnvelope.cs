using System;

namespace Yes.Internal
{
    /// <summary>
    /// Mirrors <c>SDKResponse</c> in the JS SDK minus the <c>data</c> field. The data
    /// payload is extracted as a raw JSON substring via <see cref="ResponseParser"/>
    /// because Unity's <see cref="UnityEngine.JsonUtility"/> can't hold a heterogeneous
    /// JSON subtree.
    /// </summary>
    [Serializable]
    internal sealed class ResponseEnvelope
    {
        public string type;
        public string requestId;
        public bool success;
        public string error;
    }
}
