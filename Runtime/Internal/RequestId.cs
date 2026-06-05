using System;
using System.Text;

namespace Yes.Internal
{
    /// <summary>
    /// Generates request IDs in the same format as the JS SDK's messenger:
    /// <c>{unixMs}-{9 base36 chars}</c>. The shape isn't load-bearing on the host
    /// side (it just echoes the value back), but matching the JS format keeps logs
    /// consistent across SDKs.
    /// </summary>
    internal static class RequestId
    {
        private const string Base36 = "0123456789abcdefghijklmnopqrstuvwxyz";
        private static readonly System.Random Rng = new System.Random();
        private static readonly object Lock = new object();

        public static string New()
        {
            long ms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var sb = new StringBuilder(24);
            sb.Append(ms);
            sb.Append('-');
            lock (Lock)
            {
                for (int i = 0; i < 9; i++)
                {
                    sb.Append(Base36[Rng.Next(Base36.Length)]);
                }
            }
            return sb.ToString();
        }
    }
}
