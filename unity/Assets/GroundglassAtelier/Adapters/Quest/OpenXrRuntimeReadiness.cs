using System;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;

namespace GroundglassAtelier.Adapters.Quest
{
    public static class OpenXrRuntimeReadiness
    {
        public static bool TryDescribe(out string runtimeName, out string failureReason)
        {
            runtimeName = string.Empty;
            var manager = XRGeneralSettings.Instance == null ? null : XRGeneralSettings.Instance.Manager;
            if (manager == null || manager.activeLoader == null)
            {
                failureReason = "The XR manager has no active loader.";
                return false;
            }

            if (!(manager.activeLoader is OpenXRLoader))
            {
                failureReason = "The active XR loader is not OpenXR.";
                return false;
            }

            try
            {
                runtimeName = OpenXRRuntime.name ?? string.Empty;
            }
            catch (Exception)
            {
                runtimeName = string.Empty;
            }

            failureReason = string.Empty;
            return true;
        }
    }
}
