using UnityEngine;
using UnityEngine.XR;

namespace GroundglassAtelier.Adapters.Quest
{
    internal static class QuestXrPoseReader
    {
        public static bool TryReadWorldPose(
            XRNode node,
            Transform trackingOrigin,
            out Pose worldPose,
            out InputTrackingState trackingState)
        {
            return TryReadWorldPose(
                node,
                trackingOrigin,
                InputDeviceCharacteristics.None,
                out worldPose,
                out trackingState);
        }

        public static bool TryReadWorldPose(
            XRNode node,
            Transform trackingOrigin,
            InputDeviceCharacteristics requiredCharacteristics,
            out Pose worldPose,
            out InputTrackingState trackingState)
        {
            var device = InputDevices.GetDeviceAtXRNode(node);
            if (!device.isValid ||
                (requiredCharacteristics != InputDeviceCharacteristics.None &&
                 (device.characteristics & requiredCharacteristics) != requiredCharacteristics))
            {
                worldPose = Pose.identity;
                trackingState = InputTrackingState.None;
                return false;
            }

            if (device.TryGetFeatureValue(CommonUsages.isTracked, out var isTracked) && !isTracked)
            {
                worldPose = Pose.identity;
                trackingState = InputTrackingState.None;
                return false;
            }

            device.TryGetFeatureValue(CommonUsages.trackingState, out trackingState);
            var hasPosition = device.TryGetFeatureValue(CommonUsages.devicePosition, out var localPosition);
            var hasRotation = device.TryGetFeatureValue(CommonUsages.deviceRotation, out var localRotation);

            if (!hasPosition)
                localPosition = Vector3.zero;
            if (!hasRotation)
                localRotation = Quaternion.identity;

            if (trackingOrigin == null)
            {
                worldPose = new Pose(localPosition, localRotation);
            }
            else
            {
                worldPose = new Pose(
                    trackingOrigin.TransformPoint(localPosition),
                    trackingOrigin.rotation * localRotation);
            }

            return hasPosition || hasRotation;
        }

        public static bool IsFullyTracked(InputTrackingState trackingState)
        {
            var required = InputTrackingState.Position | InputTrackingState.Rotation;
            return (trackingState & required) == required;
        }
    }
}
