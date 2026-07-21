using GroundglassAtelier.Adapters.Quest;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace GroundglassAtelier.Presentation.Runtime
{
    [DisallowMultipleComponent]
    public sealed class QuestRegistrationSafetyBridge : MonoBehaviour
    {
        private GroundglassAppController app;
        private QuestTrackingOriginBootstrap trackingOrigin;
        private bool sessionWasTracking;
        private bool applicationWasPaused;
        private bool applicationLostFocus;

        public void Initialize(
            GroundglassAppController controller,
            QuestTrackingOriginBootstrap originBootstrap)
        {
            Unsubscribe();
            app = controller;
            trackingOrigin = originBootstrap;
            if (trackingOrigin != null)
                trackingOrigin.TrackingOriginInvalidated += OnTrackingOriginInvalidated;
            ARSession.stateChanged += OnArSessionStateChanged;
        }

        private void OnTrackingOriginInvalidated(string reason)
        {
            app?.InvalidateRegistration(reason, true);
        }

        private void OnArSessionStateChanged(ARSessionStateChangedEventArgs args)
        {
            if (args.state == ARSessionState.SessionTracking)
            {
                sessionWasTracking = true;
                return;
            }

            if (!sessionWasTracking) return;
            sessionWasTracking = false;
            app?.InvalidateRegistration(
                "The AR session stopped tracking. Physical registration must be captured again.",
                true);
        }

        private void OnApplicationPause(bool paused)
        {
            if (Application.isEditor) return;
            if (paused)
            {
                applicationWasPaused = true;
                return;
            }

            if (!applicationWasPaused) return;
            applicationWasPaused = false;
            app?.InvalidateRegistration(
                "The application resumed. Verify the rehearsal fixture or recapture physical registration.",
                true);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (Application.isEditor) return;
            if (!focused)
            {
                applicationLostFocus = true;
                return;
            }

            if (!applicationLostFocus) return;
            applicationLostFocus = false;
            app?.InvalidateRegistration(
                "XR focus returned. Verify the rehearsal fixture or recapture physical registration.",
                true);
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            if (trackingOrigin != null)
                trackingOrigin.TrackingOriginInvalidated -= OnTrackingOriginInvalidated;
            ARSession.stateChanged -= OnArSessionStateChanged;
        }
    }
}
