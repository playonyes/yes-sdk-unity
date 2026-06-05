using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Yes.Internal
{
    /// <summary>
    /// Real bridge between C# and the host application's <c>postMessage</c> channel.
    /// Active in WebGL builds; the non-WebGL branch keeps the type compilable elsewhere
    /// but routes calls into no-ops so unit tests can still load the assembly.
    /// </summary>
    internal sealed class WebGLProvider : IYesProvider
    {
        private readonly ConcurrentDictionary<string, PendingRequest> _pending =
            new ConcurrentDictionary<string, PendingRequest>();
        private readonly int _timeoutMs;
        private readonly bool _debug;

        public WebGLProvider(int timeoutMs, bool debug)
        {
            _timeoutMs = timeoutMs;
            _debug = debug;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void Yes_InstallListener(string gameObjectName);
        [DllImport("__Internal")] private static extern void Yes_Send(string requestId, string type, string payloadJson);
        [DllImport("__Internal")] private static extern void Yes_FireAndForget(string type, string payloadJson);
        [DllImport("__Internal")] private static extern string Yes_GetLanguage();
        [DllImport("__Internal")] private static extern void Yes_NotifyGameReady();
#else
        private static void Yes_InstallListener(string _) { }
        private static void Yes_Send(string _, string __, string ___) { }
        private static void Yes_FireAndForget(string _, string __) { }
        private static string Yes_GetLanguage() => "en";
        private static void Yes_NotifyGameReady() { }
#endif

        public void InstallListener(string gameObjectName)
        {
            Yes_InstallListener(gameObjectName);
        }

        public Task<TResponse> SendAsync<TResponse>(string type, string payloadJson) where TResponse : class
        {
            var tcs = new TaskCompletionSource<TResponse>();
            var id = RequestId.New();

            Action<string> resolve = dataJson =>
            {
                try
                {
                    TResponse result = JsonUtil.FromJson<TResponse>(dataJson);
                    tcs.TrySetResult(result);
                }
                catch (Exception e)
                {
                    tcs.TrySetException(e);
                }
            };

            Action<Exception> reject = e => tcs.TrySetException(e);

            _pending[id] = new PendingRequest(resolve, reject);

            ScheduleTimeout(id);

            if (_debug) Debug.Log($"[YES SDK] → {type} (id={id}) payload={payloadJson ?? "null"}");
            Yes_Send(id, type, payloadJson ?? "null");

            return tcs.Task;
        }

        public void Fire(string type, string payloadJson)
        {
            if (_debug) Debug.Log($"[YES SDK] → {type} (fire-and-forget) payload={payloadJson ?? "null"}");
            Yes_FireAndForget(type, payloadJson ?? "null");
        }

        public string GetLanguage()
        {
            var lang = Yes_GetLanguage();
            return string.IsNullOrEmpty(lang) ? "en" : lang;
        }

        public void NotifyGameReady()
        {
            Yes_NotifyGameReady();
        }

        /// <summary>
        /// Called by <see cref="YesCallbackHandler"/> when a response arrives from the host.
        /// </summary>
        public void OnHostResponse(string rawJson)
        {
            if (_debug) Debug.Log($"[YES SDK] ← {rawJson}");

            ResponseEnvelope env;
            try { env = JsonUtility.FromJson<ResponseEnvelope>(rawJson); }
            catch (Exception e) { Debug.LogWarning($"[YES SDK] Malformed response: {e.Message}"); return; }

            if (env == null || string.IsNullOrEmpty(env.requestId)) return;

            if (!_pending.TryRemove(env.requestId, out var pending)) return;

            if (env.success)
            {
                var data = ResponseParser.ExtractValue(rawJson, "data");
                pending.Resolve(data);
            }
            else
            {
                pending.Reject(new Exception(env.error ?? "Unknown error"));
            }
        }

        private async void ScheduleTimeout(string id)
        {
            try
            {
                await Task.Delay(_timeoutMs);
            }
            catch (Exception) { return; }

            if (_pending.TryRemove(id, out var pending))
            {
                pending.Reject(new TimeoutException($"YES SDK request {id} timed out after {_timeoutMs}ms"));
            }
        }

        /// <summary>Test hook — number of in-flight requests.</summary>
        internal int PendingCount => _pending.Count;
    }
}
