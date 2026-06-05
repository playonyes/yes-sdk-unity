using UnityEditor;
using UnityEngine;

namespace Yes.Editor
{
    /// <summary>
    /// Adds a "YES SDK" section to Project Settings exposing the package version
    /// and a quick link to the README. The actual SDK runtime config is set in code
    /// via <c>YesSDK.Configure</c>; this panel is informational.
    /// </summary>
    internal static class YesSDKSettingsProvider
    {
        private const string Path = "Project/YES SDK";

        [SettingsProvider]
        public static SettingsProvider Create()
        {
            var provider = new SettingsProvider(Path, SettingsScope.Project)
            {
                label = "YES SDK",
                guiHandler = _ => OnGUI(),
                keywords = new[] { "yes", "leaderboard", "ads", "haptic", "purchase" }
            };
            return provider;
        }

        private static void OnGUI()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("YES SDK", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Version", YesSDK.Version);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "The YES SDK runs in WebGL builds and communicates with the host app via postMessage. " +
                "In the Editor and standalone builds a mock provider returns realistic stubbed responses " +
                "so games can be developed and play-tested without a host shell.",
                MessageType.Info);

            EditorGUILayout.Space();
            if (GUILayout.Button("Open README"))
            {
                var path = System.IO.Path.GetFullPath("Packages/com.yes.sdk/README.md");
                if (System.IO.File.Exists(path))
                {
                    EditorUtility.RevealInFinder(path);
                }
                else
                {
                    Debug.Log("[YES SDK] README not found at " + path);
                }
            }
        }
    }
}
