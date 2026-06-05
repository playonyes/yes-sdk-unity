using System;
using System.Threading.Tasks;

namespace Yes.Internal
{
    /// <summary>
    /// Abstraction over the bridge to the host application. Two implementations:
    /// <see cref="WebGLProvider"/> uses a real jslib bridge in WebGL builds, and
    /// <see cref="MockProvider"/> returns realistic stubbed responses for Editor
    /// and standalone testing.
    /// </summary>
    internal interface IYesProvider
    {
        /// <summary>
        /// Sends a request whose response is a JSON object that can be deserialised into
        /// <typeparamref name="TResponse"/>. <paramref name="payloadJson"/> may be null
        /// or an already-serialised JSON object — the provider does not validate or
        /// mutate it.
        /// </summary>
        Task<TResponse> SendAsync<TResponse>(string type, string payloadJson) where TResponse : class;

        /// <summary>Fire-and-forget message (e.g. haptic).</summary>
        void Fire(string type, string payloadJson);

        /// <summary>Synchronous read of the app's current language code.</summary>
        string GetLanguage();

        /// <summary>Notifies the host that the game has finished mounting (mirrors JS SDK's gameReady).</summary>
        void NotifyGameReady();
    }
}
