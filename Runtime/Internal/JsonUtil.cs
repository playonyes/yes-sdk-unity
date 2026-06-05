using System.Text;
using UnityEngine;

namespace Yes.Internal
{
    /// <summary>
    /// Thin wrappers around <see cref="JsonUtility"/> plus a couple of escape helpers for
    /// values that need to be embedded into hand-built JSON. JsonUtility can't serialise
    /// dictionaries or top-level primitives, so payloads that need either are assembled
    /// manually in this layer.
    /// </summary>
    internal static class JsonUtil
    {
        public static string ToJson<T>(T value) where T : class
        {
            return value == null ? "null" : JsonUtility.ToJson(value);
        }

        public static T FromJson<T>(string json) where T : class
        {
            if (string.IsNullOrEmpty(json) || json == "null") return null;
            return JsonUtility.FromJson<T>(json);
        }

        /// <summary>Escapes a string for embedding inside a JSON string literal (quotes excluded).</summary>
        public static string EscapeString(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            var sb = new StringBuilder(s.Length + 8);
            foreach (var c in s)
            {
                switch (c)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '"':  sb.Append("\\\""); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20)
                        {
                            sb.Append("\\u").Append(((int)c).ToString("x4"));
                        }
                        else
                        {
                            sb.Append(c);
                        }
                        break;
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// Returns true when the input is a well-formed JSON object literal (starts with
        /// '{' and ends with '}' after trimming). The full validation happens host-side;
        /// this just rejects obvious garbage before sending.
        /// </summary>
        public static bool LooksLikeJsonObject(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            var t = s.Trim();
            return t.Length >= 2 && t[0] == '{' && t[t.Length - 1] == '}';
        }
    }
}
