namespace Yes.Internal
{
    /// <summary>
    /// Extracts the raw JSON substring associated with a top-level key. Used to pull the
    /// <c>data</c> subtree out of a response envelope so the caller can deserialise it
    /// into the type-specific result class.
    ///
    /// Not a full JSON parser — only handles top-level keys, but tolerates nested objects,
    /// arrays, and escaped quotes inside string values, which is all the SDK protocol
    /// needs.
    /// </summary>
    internal static class ResponseParser
    {
        /// <summary>
        /// Returns the raw JSON value (object, array, string with quotes, number, boolean,
        /// or <c>null</c>) for the top-level <paramref name="key"/> in <paramref name="json"/>,
        /// or <c>null</c> if the key is absent.
        /// </summary>
        public static string ExtractValue(string json, string key)
        {
            if (string.IsNullOrEmpty(json)) return null;
            string needle = "\"" + key + "\"";
            int start = FindKey(json, needle);
            if (start < 0) return null;

            int i = start + needle.Length;
            // Skip whitespace, then the colon, then whitespace.
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
            if (i >= json.Length || json[i] != ':') return null;
            i++;
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
            if (i >= json.Length) return null;

            int valueStart = i;
            int valueEnd = ScanValueEnd(json, i);
            if (valueEnd < 0) return null;
            return json.Substring(valueStart, valueEnd - valueStart);
        }

        /// <summary>
        /// Finds a top-level (depth-0) occurrence of <paramref name="needle"/> in
        /// <paramref name="json"/>, ignoring matches that appear inside string literals
        /// or nested objects/arrays. Returns the start index or -1.
        /// </summary>
        private static int FindKey(string json, string needle)
        {
            int depth = 0;
            bool inString = false;
            bool escape = false;
            for (int i = 0; i < json.Length; i++)
            {
                char c = json[i];
                if (inString)
                {
                    if (escape) { escape = false; continue; }
                    if (c == '\\') { escape = true; continue; }
                    if (c == '"') { inString = false; }
                    continue;
                }
                if (c == '"')
                {
                    // Check whether this string literal is the key we want at depth 1
                    // (top-level object keys live at depth 1 inside the outer braces).
                    if (depth == 1 && i + needle.Length <= json.Length &&
                        string.CompareOrdinal(json, i, needle, 0, needle.Length) == 0)
                    {
                        return i;
                    }
                    inString = true;
                    continue;
                }
                if (c == '{' || c == '[') depth++;
                else if (c == '}' || c == ']') depth--;
            }
            return -1;
        }

        /// <summary>Scans forward from <paramref name="start"/> over a single JSON value and
        /// returns the index just past it. Returns -1 on malformed input.</summary>
        private static int ScanValueEnd(string json, int start)
        {
            char c = json[start];
            if (c == '"') return ScanStringEnd(json, start);
            if (c == '{' || c == '[') return ScanContainerEnd(json, start);
            // Number, true, false, null — read until comma / closing brace / whitespace.
            int i = start;
            while (i < json.Length)
            {
                char ch = json[i];
                if (ch == ',' || ch == '}' || ch == ']' || char.IsWhiteSpace(ch)) break;
                i++;
            }
            return i;
        }

        private static int ScanStringEnd(string json, int start)
        {
            bool escape = false;
            for (int i = start + 1; i < json.Length; i++)
            {
                char c = json[i];
                if (escape) { escape = false; continue; }
                if (c == '\\') { escape = true; continue; }
                if (c == '"') return i + 1;
            }
            return -1;
        }

        private static int ScanContainerEnd(string json, int start)
        {
            char open = json[start];
            char close = open == '{' ? '}' : ']';
            int depth = 0;
            bool inString = false;
            bool escape = false;
            for (int i = start; i < json.Length; i++)
            {
                char c = json[i];
                if (inString)
                {
                    if (escape) { escape = false; continue; }
                    if (c == '\\') { escape = true; continue; }
                    if (c == '"') inString = false;
                    continue;
                }
                if (c == '"') { inString = true; continue; }
                if (c == open) depth++;
                else if (c == close)
                {
                    depth--;
                    if (depth == 0) return i + 1;
                }
            }
            return -1;
        }
    }
}
