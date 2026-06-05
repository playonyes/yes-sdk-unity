using UnityEngine;

namespace Yes.Internal
{
    /// <summary>
    /// MonoBehaviour that the jslib bridge targets via <c>unityInstance.SendMessage</c>.
    /// One instance lives on a hidden, persistent GameObject named <c>YesSDK</c>.
    /// </summary>
    internal sealed class YesCallbackHandler : MonoBehaviour
    {
        internal const string GameObjectName = "YesSDK";

        private WebGLProvider _provider;

        public void Bind(WebGLProvider provider)
        {
            _provider = provider;
        }

        /// <summary>
        /// Entry point invoked by <c>YesBridge.jslib</c> when the host posts a response.
        /// Method name must match the SendMessage target in the jslib.
        /// </summary>
        public void OnHostResponse(string rawJson)
        {
            _provider?.OnHostResponse(rawJson);
        }
    }
}
