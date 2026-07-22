#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GroundglassAtelier.Adapters.Quest.Editor
{
    internal static class QuestBatchBuilder
    {
        private const string OutputEnvironmentVariable = "GROUNDGLASS_APK_PATH";
        private const string DevelopmentEnvironmentVariable = "GROUNDGLASS_DEVELOPMENT_BUILD";

        public static void Build()
        {
            QuestProjectConfigurator.ConfigureQuestProject();

            var scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled && !string.IsNullOrWhiteSpace(scene.path))
                .Select(scene => scene.path)
                .ToArray();
            if (scenes.Length == 0)
                throw new BuildFailedException("No enabled scene is present in Editor Build Settings.");

            var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            var configuredOutput = Environment.GetEnvironmentVariable(OutputEnvironmentVariable);
            var output = string.IsNullOrWhiteSpace(configuredOutput)
                ? Path.Combine(projectRoot, "Builds", "Quest", "GroundglassAtelier.apk")
                : configuredOutput;
            if (!Path.IsPathRooted(output)) output = Path.Combine(projectRoot, output);
            output = Path.GetFullPath(output);
            Directory.CreateDirectory(Path.GetDirectoryName(output));

            var development = string.Equals(
                Environment.GetEnvironmentVariable(DevelopmentEnvironmentVariable),
                "1",
                StringComparison.Ordinal);
            // Quest APKs must be reproducible from a clean player cache. Without
            // this flag, Unity/Gradle can retain an orphaned native-library entry
            // when rebuilding the same output path, producing a valid but bloated APK.
            var options = BuildOptions.CleanBuildCache;
            if (development)
                options |= BuildOptions.Development | BuildOptions.AllowDebugging;

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = options
            });

            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException(
                    "Quest build failed with " + report.summary.totalErrors + " error(s). See the Unity log.");

            Debug.Log(
                "Groundglass Atelier Quest APK built: " + output +
                " (" + report.summary.totalSize + " bytes)");
        }
    }
}
#endif
