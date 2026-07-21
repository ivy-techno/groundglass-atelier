#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

namespace GroundglassAtelier.Adapters.Quest.Editor
{
    internal static class QuestProjectConfigurator
    {
        private const string OpenXrLoaderType = "UnityEngine.XR.OpenXR.OpenXRLoader";
        private const string ApplicationId = "com.groundglass.atelier";

        [InitializeOnLoadMethod]
        private static void ScheduleLoaderConfiguration()
        {
            EditorApplication.delayCall += () => EnsureAndroidOpenXrLoader();
        }

        [MenuItem("Groundglass Atelier/Configure Quest Project")]
        public static void ConfigureQuestProject()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android &&
                !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            {
                throw new BuildFailedException(
                    "Groundglass Atelier could not switch the active build target to Android. " +
                    "Install Android Build Support, SDK, NDK, OpenJDK, and IL2CPP for this Unity editor.");
            }

            var namedTarget = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(namedTarget, ApplicationId);
            PlayerSettings.SetScriptingBackend(namedTarget, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });

            if (!EnsureAndroidOpenXrLoader())
                throw new BuildFailedException(
                    "The Android OpenXR loader could not be configured. " +
                    "Review XR Plug-in Management after package import completes.");
            if (!EnableRequiredOpenXrFeatures())
                throw new BuildFailedException(
                    "Required Quest OpenXR features are unavailable after configuration. " +
                    "Review OpenXR validation and the pinned package manifest.");
            AssetDatabase.SaveAssets();
            Debug.Log("Groundglass Atelier Quest settings configured. Review OpenXR validation before building to device.");
        }

        private static bool EnsureAndroidOpenXrLoader()
        {
            var generalSettings = EnsureAndroidXrSettings();
            if (generalSettings == null || generalSettings.Manager == null)
            {
                Debug.LogWarning("XR Plug-in Management has not created Android settings yet. Run Groundglass Atelier > Configure Quest Project after package import completes.");
                return false;
            }

            if (!XRPackageMetadataStore.AssignLoader(generalSettings.Manager, OpenXrLoaderType, BuildTargetGroup.Android))
            {
                Debug.LogWarning("OpenXR loader assignment was not confirmed. Check Project Settings > XR Plug-in Management > Android.");
                return false;
            }

            generalSettings.InitManagerOnStart = true;
            EditorUtility.SetDirty(generalSettings);
            EditorUtility.SetDirty(generalSettings.Manager);
            return true;
        }

        private static XRGeneralSettings EnsureAndroidXrSettings()
        {
            var existing = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
            if (existing != null && existing.Manager != null)
                return existing;

            // XR Management's supported creation entry point is internal in the
            // pinned package, so use reflection only for first-import asset creation.
            XRGeneralSettingsPerBuildTarget settingsPerTarget = null;
            try
            {
                var getOrCreate = typeof(XRGeneralSettingsPerBuildTarget).GetMethod(
                    "GetOrCreate",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                settingsPerTarget = getOrCreate == null
                    ? null
                    : getOrCreate.Invoke(null, null) as XRGeneralSettingsPerBuildTarget;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("XR Plug-in Management settings could not be created yet: " + exception.Message);
            }

            if (settingsPerTarget == null)
                return existing;

            if (!settingsPerTarget.HasManagerSettingsForBuildTarget(BuildTargetGroup.Android))
                settingsPerTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);

            EditorUtility.SetDirty(settingsPerTarget);
            return settingsPerTarget.SettingsForBuildTarget(BuildTargetGroup.Android);
        }

        private static bool EnableRequiredOpenXrFeatures()
        {
            var settings = OpenXRSettings.ActiveBuildTargetInstance;
            if (settings == null)
            {
                Debug.LogWarning("OpenXR Android settings are unavailable. Open Project Settings > XR Plug-in Management > OpenXR after switching to Android.");
                return false;
            }

            var features = settings.GetFeatures<OpenXRFeature>();
            for (var index = 0; index < features.Length; index++)
            {
                var feature = features[index];
                var typeName = feature.GetType().Name;
                if (IsRequiredFeature(typeName) && !feature.enabled)
                {
                    feature.enabled = true;
                    EditorUtility.SetDirty(feature);
                }
            }

            var hasMetaQuest = false;
            var hasSession = false;
            var hasCamera = false;
            var hasCompositionLayers = false;
            var hasController = false;
            for (var index = 0; index < features.Length; index++)
            {
                var feature = features[index];
                if (feature == null || !feature.enabled) continue;
                var typeName = feature.GetType().Name;
                hasMetaQuest |= string.Equals(typeName, "MetaQuestFeature", StringComparison.Ordinal);
                hasSession |= string.Equals(typeName, "ARSessionFeature", StringComparison.Ordinal);
                hasCamera |= string.Equals(typeName, "ARCameraFeature", StringComparison.Ordinal);
                hasCompositionLayers |= string.Equals(typeName, "OpenXRCompositionLayersFeature", StringComparison.Ordinal);
                hasController |= typeName.IndexOf("OculusTouchControllerProfile", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 typeName.IndexOf("MetaQuestTouchPlusControllerProfile", StringComparison.OrdinalIgnoreCase) >= 0;
            }

            return hasMetaQuest && hasSession && hasCamera && hasCompositionLayers && hasController;
        }

        private static bool IsRequiredFeature(string typeName)
        {
            return string.Equals(typeName, "ARSessionFeature", StringComparison.Ordinal) ||
                   string.Equals(typeName, "ARCameraFeature", StringComparison.Ordinal) ||
                   string.Equals(typeName, "MetaQuestFeature", StringComparison.Ordinal) ||
                   string.Equals(typeName, "OpenXRCompositionLayersFeature", StringComparison.Ordinal) ||
                   typeName.IndexOf("OculusTouchControllerProfile", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   typeName.IndexOf("MetaQuestTouchPlusControllerProfile", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
#endif
