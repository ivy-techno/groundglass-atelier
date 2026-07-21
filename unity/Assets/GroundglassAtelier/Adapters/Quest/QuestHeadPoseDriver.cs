using UnityEngine;
using UnityEngine.XR;

namespace GroundglassAtelier.Adapters.Quest
{
    /// <summary>
    /// Applies the OpenXR head device's tracking-origin-local pose to this transform.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-30000)]
    public sealed class QuestHeadPoseDriver : MonoBehaviour
    {
        public bool HasTrackedPose { get; private set; }
        public InputTrackingState LastTrackingState { get; private set; }

        private void OnEnable()
        {
            Application.onBeforeRender += OnBeforeRender;
        }

        private void OnDisable()
        {
            Application.onBeforeRender -= OnBeforeRender;
            HasTrackedPose = false;
            LastTrackingState = InputTrackingState.None;
        }

        private void Update()
        {
            TryApplyLatestPose();
        }

        public bool TryApplyLatestPose()
        {
            var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            if (!head.isValid ||
                (head.TryGetFeatureValue(CommonUsages.isTracked, out var isTracked) && !isTracked))
            {
                HasTrackedPose = false;
                LastTrackingState = InputTrackingState.None;
                return false;
            }

            head.TryGetFeatureValue(CommonUsages.trackingState, out var trackingState);
            var hasPosition = head.TryGetFeatureValue(CommonUsages.devicePosition, out var position);
            var hasRotation = head.TryGetFeatureValue(CommonUsages.deviceRotation, out var rotation);

            if (hasPosition)
                transform.localPosition = position;
            if (hasRotation)
                transform.localRotation = rotation;

            LastTrackingState = trackingState;
            HasTrackedPose = hasPosition || hasRotation;
            return HasTrackedPose;
        }

        private void OnBeforeRender()
        {
            TryApplyLatestPose();
        }
    }
}
