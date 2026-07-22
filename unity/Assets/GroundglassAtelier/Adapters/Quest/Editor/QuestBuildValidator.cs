#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.Management;
using UnityEngine.XR.OpenXR;

namespace GroundglassAtelier.Adapters.Quest.Editor
{
    internal sealed class QuestBuildValidator : IPreprocessBuildWithReport
    {
        public int callbackOrder { get { return -100; } }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
                return;

            var namedTarget = NamedBuildTarget.Android;
            if (PlayerSettings.GetScriptingBackend(namedTarget) != ScriptingImplementation.IL2CPP)
                throw new BuildFailedException("Quest builds require the IL2CPP scripting backend.");

            if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                throw new BuildFailedException("Quest builds must target ARM64 only.");

            if (PlayerSettings.Android.minSdkVersion < AndroidSdkVersions.AndroidApiLevel32)
                throw new BuildFailedException("Meta Quest camera passthrough requires Android minimum SDK API 32 or newer.");

            var settings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
            var loaderAssigned = settings != null &&
                                 settings.Manager != null &&
                                 settings.Manager.activeLoaders.Any(loader =>
                                     loader != null && loader.GetType().FullName == "UnityEngine.XR.OpenXR.OpenXRLoader");
            if (!loaderAssigned)
                throw new BuildFailedException("The Android OpenXR loader is not assigned. Run Groundglass Atelier > Configure Quest Project.");

            var openXrSettings = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
            var features = openXrSettings == null ? null : openXrSettings.GetFeatures();
            if (features == null ||
                !IsEnabled(features, "MetaQuestFeature") ||
                !IsEnabled(features, "ARSessionFeature") ||
                !IsEnabled(features, "ARCameraFeature") ||
                !IsEnabled(features, "OpenXRCompositionLayersFeature") ||
                (!IsEnabled(features, "OculusTouchControllerProfile") &&
                 !IsEnabled(features, "MetaQuestTouchPlusControllerProfile")))
            {
                throw new BuildFailedException(
                    "Quest builds require Meta Quest Support, Meta Session, Meta Camera (Passthrough), Composition Layers, and an Oculus Touch Controller OpenXR feature. " +
                    "Run Groundglass Atelier > Configure Quest Project and review OpenXR validation.");
            }
        }

        private static bool IsEnabled(
            UnityEngine.XR.OpenXR.Features.OpenXRFeature[] features,
            string typeName)
        {
            return features.Any(feature =>
                feature != null &&
                feature.enabled &&
                feature.GetType().Name == typeName);
        }
    }
}
#endif
