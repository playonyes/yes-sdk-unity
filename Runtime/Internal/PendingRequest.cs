using System;

namespace Yes.Internal
{
    /// <summary>
    /// Tracks a single in-flight request awaiting a response from the host.
    /// </summary>
    internal sealed class PendingRequest
    {
        /// <summary>Resolves the awaiting <c>Task</c> with the deserialised response data.</summary>
        public readonly Action<string> Resolve;

        /// <summary>Rejects the awaiting <c>Task</c> with an exception.</summary>
        public readonly Action<Exception> Reject;

        public PendingRequest(Action<string> resolve, Action<Exception> reject)
        {
            Resolve = resolve;
            Reject = reject;
        }
    }
}
