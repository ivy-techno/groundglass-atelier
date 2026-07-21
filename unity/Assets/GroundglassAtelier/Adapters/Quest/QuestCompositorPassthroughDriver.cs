using System;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace GroundglassAtelier.Adapters.Quest
{
    public enum QuestPassthroughDriverState
    {
        Uninitialized,
        Available,
        Enabling,
        Enabled,
        Unavailable,
        Faulted
    }

    /// <summary>
    /// Controls compositor passthrough through AR Foundation's camera subsystem.
    /// On Quest, ARCameraManager requests compositor passthrough. ARCameraBackground
    /// is not used as readiness evidence because it has no effect on the Meta provider.
    /// This driver never acquires a CPU camera image or requests raw-camera access.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class QuestCompositorPassthroughDriver : MonoBehaviour
    {
        [SerializeField] private ARCameraManager cameraManager;
        [SerializeField] private Camera xrCamera;
        [SerializeField] private bool enableOnStart = true;
        [SerializeField, Min(0.25f)] private float confirmationTimeoutSeconds = 5f;

        private CameraClearFlags _clearFlagsBeforePassthrough;
        private Color _backgroundBeforePassthrough;
        private bool _hasSavedCameraState;
        private Coroutine _confirmationRoutine;

        public event Action<QuestPassthroughDriverState, string> StateChanged;

        public QuestPassthroughDriverState State { get; private set; } = QuestPassthroughDriverState.Uninitialized;
        public string Detail { get; private set; } = "Waiting for XR initialization.";
        public bool IsEnabled { get { return State == QuestPassthroughDriverState.Enabled; } }

        private void Reset()
        {
            ResolveDependencies();
        }

        private void Awake()
        {
            ResolveDependencies();
        }

        private void Start()
        {
            if (enableOnStart)
            {
                string failureReason;
                if (!TrySetEnabled(true, out failureReason))
                    Publish(QuestPassthroughDriverState.Unavailable, failureReason);
            }
            else
            {
                RefreshAvailability();
            }
        }

        private void OnDisable()
        {
            CancelConfirmation();
            DisableRequestedPassthrough();

            if (State == QuestPassthroughDriverState.Enabled || State == QuestPassthroughDriverState.Enabling)
                Publish(QuestPassthroughDriverState.Available, "Quest compositor passthrough was disabled with its driver.");
        }

        public void RefreshAvailability()
        {
            string failureReason;
            if (!ValidateDependencies(out failureReason))
            {
                Publish(QuestPassthroughDriverState.Unavailable, failureReason);
                return;
            }

            string runtimeName;
            if (!OpenXrRuntimeReadiness.TryDescribe(out runtimeName, out failureReason))
            {
                Publish(QuestPassthroughDriverState.Unavailable, failureReason);
                return;
            }

            if (!cameraManager.enabled)
            {
                Publish(QuestPassthroughDriverState.Available,
                    "Quest compositor passthrough is available through AR Foundation but is not requested.");
                return;
            }

            if (HasProviderEvidence())
            {
                CancelConfirmation();
                Publish(QuestPassthroughDriverState.Enabled,
                    "The Quest AR camera subsystem is running after the passthrough request; confirm the compositor view on-device.");
                return;
            }

            Publish(QuestPassthroughDriverState.Enabling,
                "Passthrough was requested; waiting for the Quest AR camera subsystem.");
        }

        public bool TrySetEnabled(bool enabled, out string failureReason)
        {
            if (!ValidateDependencies(out failureReason))
            {
                Publish(QuestPassthroughDriverState.Unavailable, failureReason);
                return false;
            }

            if (!enabled)
            {
                try
                {
                    CancelConfirmation();
                    DisableRequestedPassthrough();
                    Publish(QuestPassthroughDriverState.Available, "Quest compositor passthrough is available but disabled.");
                    failureReason = string.Empty;
                    return true;
                }
                catch (Exception exception)
                {
                    TryRestoreFallbackView();
                    failureReason = "Passthrough could not be disabled cleanly: " + exception.Message;
                    Publish(QuestPassthroughDriverState.Faulted, failureReason);
                    return false;
                }
            }

            string runtimeName;
            if (!OpenXrRuntimeReadiness.TryDescribe(out runtimeName, out failureReason))
            {
                Publish(QuestPassthroughDriverState.Unavailable, failureReason);
                return false;
            }

            try
            {
                SaveCameraStateOnce();
                xrCamera.clearFlags = CameraClearFlags.SolidColor;
                xrCamera.backgroundColor = Color.clear;
                cameraManager.enabled = true;
                Publish(QuestPassthroughDriverState.Enabling,
                    "Passthrough was requested; waiting for the Quest AR camera subsystem.");
                BeginConfirmation();

                failureReason = string.Empty;
                return true;
            }
            catch (Exception exception)
            {
                CancelConfirmation();
                TryRestoreFallbackView();
                failureReason = "Passthrough could not be changed: " + exception.Message;
                Publish(QuestPassthroughDriverState.Faulted, failureReason);
                return false;
            }
        }

        private void BeginConfirmation()
        {
            CancelConfirmation();
            if (HasProviderEvidence())
            {
                Publish(QuestPassthroughDriverState.Enabled,
                    "The Quest AR camera subsystem is running after the passthrough request; confirm the compositor view on-device.");
                return;
            }

            _confirmationRoutine = StartCoroutine(ConfirmProviderRunning());
        }

        private IEnumerator ConfirmProviderRunning()
        {
            var deadline = Time.realtimeSinceStartup + Mathf.Max(0.25f, confirmationTimeoutSeconds);
            while (Time.realtimeSinceStartup < deadline)
            {
                if (!cameraManager.enabled)
                {
                    _confirmationRoutine = null;
                    yield break;
                }

                if (HasProviderEvidence())
                {
                    _confirmationRoutine = null;
                    Publish(QuestPassthroughDriverState.Enabled,
                        "The Quest AR camera subsystem started after the passthrough request; confirm the compositor view on-device.");
                    yield break;
                }

                yield return null;
            }

            _confirmationRoutine = null;
            DisableRequestedPassthrough();
            Publish(QuestPassthroughDriverState.Faulted,
                "Passthrough was requested, but the Quest AR camera subsystem did not start before timeout.");
        }

        private bool HasProviderEvidence()
        {
            return cameraManager.enabled &&
                   cameraManager.subsystem != null &&
                   cameraManager.subsystem.running;
        }

        private void CancelConfirmation()
        {
            if (_confirmationRoutine != null)
            {
                StopCoroutine(_confirmationRoutine);
                _confirmationRoutine = null;
            }
        }

        private void DisableRequestedPassthrough()
        {
            if (cameraManager != null)
                cameraManager.enabled = false;
            if (xrCamera != null)
                RestoreCameraState();
        }

        private void TryRestoreFallbackView()
        {
            try
            {
                DisableRequestedPassthrough();
            }
            catch (Exception restoreException)
            {
                Debug.LogError("The fallback camera view could not be restored: " + restoreException.Message, this);
            }
        }

        private bool ValidateDependencies(out string failureReason)
        {
            ResolveDependencies();
            if (xrCamera == null || cameraManager == null)
            {
                failureReason = "The XR camera requires Camera and ARCameraManager components.";
                return false;
            }

            failureReason = string.Empty;
            return true;
        }

        private void ResolveDependencies()
        {
            if (xrCamera == null)
                xrCamera = GetComponent<Camera>();
            if (cameraManager == null)
                cameraManager = GetComponent<ARCameraManager>();
        }

        private void SaveCameraStateOnce()
        {
            if (_hasSavedCameraState)
                return;

            _clearFlagsBeforePassthrough = xrCamera.clearFlags;
            _backgroundBeforePassthrough = xrCamera.backgroundColor;
            _hasSavedCameraState = true;
        }

        private void RestoreCameraState()
        {
            if (!_hasSavedCameraState)
                return;

            xrCamera.clearFlags = _clearFlagsBeforePassthrough;
            xrCamera.backgroundColor = _backgroundBeforePassthrough;
            _hasSavedCameraState = false;
        }

        private void Publish(QuestPassthroughDriverState state, string detail)
        {
            if (State == state && string.Equals(Detail, detail, StringComparison.Ordinal))
                return;

            State = state;
            Detail = detail ?? string.Empty;
            var handler = StateChanged;
            if (handler != null)
                handler(State, Detail);
        }
    }
}
