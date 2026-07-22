using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace GroundglassAtelier.Adapters.Quest
{
    [DisallowMultipleComponent]
    public sealed class QuestTrackingOriginBootstrap : MonoBehaviour
    {
        [SerializeField] private bool requestFloorOrigin = true;
        [SerializeField, Min(0f)] private float initializationTimeoutSeconds = 5f;

        private readonly List<XRInputSubsystem> _inputSubsystems = new List<XRInputSubsystem>();
        private XRInputSubsystem _subscribedSubsystem;

        public event Action<string> TrackingOriginInvalidated;

        private IEnumerator Start()
        {
            if (!requestFloorOrigin)
                yield break;

            var deadline = Time.realtimeSinceStartup + initializationTimeoutSeconds;
            while (Time.realtimeSinceStartup <= deadline)
            {
                SubsystemManager.GetSubsystems(_inputSubsystems);
                for (var index = 0; index < _inputSubsystems.Count; index++)
                {
                    var subsystem = _inputSubsystems[index];
                    if (subsystem != null && subsystem.running &&
                        subsystem.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor))
                    {
                        Subscribe(subsystem);
                        yield break;
                    }
                }

                yield return null;
            }

            Debug.LogWarning("Groundglass Atelier could not establish a floor tracking origin. Registration must be verified before precise overlays are shown.", this);
        }

        private void Subscribe(XRInputSubsystem subsystem)
        {
            Unsubscribe();
            _subscribedSubsystem = subsystem;
            _subscribedSubsystem.trackingOriginUpdated += OnTrackingOriginUpdated;
        }

        private void OnTrackingOriginUpdated(XRInputSubsystem subsystem)
        {
            var handler = TrackingOriginInvalidated;
            if (handler != null)
                handler("OpenXR tracking origin changed. Physical registration must be captured again.");
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            if (_subscribedSubsystem == null) return;
            _subscribedSubsystem.trackingOriginUpdated -= OnTrackingOriginUpdated;
            _subscribedSubsystem = null;
        }
    }
}
