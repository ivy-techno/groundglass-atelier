using System.Collections;
using System.Collections.Generic;
using GroundglassAtelier.Adapters.Quest;
using GroundglassAtelier.Ports.View;
using GroundglassAtelier.Presentation.Rendering;
using UnityEngine;
using UnityEngine.XR;

namespace GroundglassAtelier.Presentation.Runtime
{
    public enum GroundCaptureStage
    {
        Inactive,
        Capturing,
        Sampling,
        Reviewing
    }

    public readonly struct StableContactEstimate
    {
        public StableContactEstimate(Vector3 position, int acceptedSamples, float maximumDeviationMetres)
        {
            Position = position;
            AcceptedSamples = acceptedSamples;
            MaximumDeviationMetres = maximumDeviationMetres;
        }

        public Vector3 Position { get; }
        public int AcceptedSamples { get; }
        public float MaximumDeviationMetres { get; }
    }

    public static class StableContactEstimator
    {
        public static bool TryEstimate(
            IReadOnlyList<Vector3> samples,
            int minimumStableSamples,
            float maximumJitterMetres,
            out StableContactEstimate estimate,
            out string failure)
        {
            estimate = default;
            failure = string.Empty;
            if (samples == null || samples.Count < Mathf.Max(3, minimumStableSamples))
            {
                failure = "Not enough stable controller samples were recorded. Hold the probe still and try again.";
                return false;
            }

            var xs = new List<float>(samples.Count);
            var ys = new List<float>(samples.Count);
            var zs = new List<float>(samples.Count);
            for (var index = 0; index < samples.Count; index++)
            {
                var sample = samples[index];
                if (!IsFinite(sample)) continue;
                xs.Add(sample.x);
                ys.Add(sample.y);
                zs.Add(sample.z);
            }

            if (xs.Count < Mathf.Max(3, minimumStableSamples))
            {
                failure = "Controller tracking was incomplete during contact. Keep the controller visible and try again.";
                return false;
            }

            xs.Sort();
            ys.Sort();
            zs.Sort();
            var median = new Vector3(Median(xs), Median(ys), Median(zs));
            var allowedJitter = Mathf.Max(0.001f, maximumJitterMetres);
            var inliers = new List<Vector3>(samples.Count);
            for (var index = 0; index < samples.Count; index++)
            {
                var sample = samples[index];
                if (IsFinite(sample) && Vector3.Distance(sample, median) <= allowedJitter)
                    inliers.Add(sample);
            }

            var requiredInliers = Mathf.Max(
                Mathf.Max(3, minimumStableSamples),
                Mathf.CeilToInt(samples.Count * 0.7f));
            if (inliers.Count < requiredInliers)
            {
                failure = "The controller moved while the corner was sampled. Rest the visible probe on the mark and try again.";
                return false;
            }

            var mean = Vector3.zero;
            for (var index = 0; index < inliers.Count; index++) mean += inliers[index];
            mean /= inliers.Count;

            var maximumDeviation = 0f;
            for (var index = 0; index < inliers.Count; index++)
                maximumDeviation = Mathf.Max(maximumDeviation, Vector3.Distance(inliers[index], mean));

            if (maximumDeviation > allowedJitter)
            {
                failure = "The controller contact was not steady enough. Hold the visible probe still and try again.";
                return false;
            }

            estimate = new StableContactEstimate(mean, inliers.Count, maximumDeviation);
            return true;
        }

        private static float Median(IReadOnlyList<float> sorted)
        {
            var middle = sorted.Count / 2;
            return sorted.Count % 2 == 0
                ? (sorted[middle - 1] + sorted[middle]) * 0.5f
                : sorted[middle];
        }

        private static bool IsFinite(Vector3 value)
        {
            return !float.IsNaN(value.x) && !float.IsInfinity(value.x) &&
                   !float.IsNaN(value.y) && !float.IsInfinity(value.y) &&
                   !float.IsNaN(value.z) && !float.IsInfinity(value.z);
        }
    }

    public static class RectangularCornerSnapper
    {
        public static bool TryPredict(
            IReadOnlyList<Vector3> firstThree,
            Vector2 declaredDimensions,
            out Vector3[] snappedCorners,
            out string failure)
        {
            snappedCorners = null;
            failure = string.Empty;
            if (firstThree == null || firstThree.Count != 3)
            {
                failure = "Three ordered corners are required before the final corner can snap.";
                return false;
            }
            if (declaredDimensions.x <= 0f || declaredDimensions.y <= 0f)
            {
                failure = "Declared ground dimensions are required for rectangular corner snapping.";
                return false;
            }

            var topDirection = firstThree[1] - firstThree[0];
            var downHint = firstThree[2] - firstThree[1];
            if (topDirection.sqrMagnitude < 0.0001f || downHint.sqrMagnitude < 0.0001f)
            {
                failure = "The first three marks are too close together to establish the ground.";
                return false;
            }

            var right = topDirection.normalized;
            var down = downHint - right * Vector3.Dot(downHint, right);
            if (down.sqrMagnitude < 0.0001f)
            {
                failure = "The first three marks do not establish two distinct ground edges.";
                return false;
            }
            down.Normalize();

            var topLeft = firstThree[0];
            var topRight = topLeft + right * declaredDimensions.x;
            var bottomRight = topRight + down * declaredDimensions.y;
            var bottomLeft = topLeft + down * declaredDimensions.y;
            snappedCorners = new[] { topLeft, topRight, bottomRight, bottomLeft };
            return true;
        }

        public static bool TryComplete(
            IReadOnlyList<Vector3> firstThree,
            Vector3 observedFourth,
            Vector2 declaredDimensions,
            float maximumSnapDistanceMetres,
            out Vector3[] snappedCorners,
            out float maximumObservedDeviationMetres,
            out string failure)
        {
            maximumObservedDeviationMetres = 0f;
            if (!TryPredict(firstThree, declaredDimensions, out snappedCorners, out failure))
                return false;

            maximumObservedDeviationMetres = Mathf.Max(
                Vector3.Distance(firstThree[1], snappedCorners[1]),
                Mathf.Max(
                    Vector3.Distance(firstThree[2], snappedCorners[2]),
                    Vector3.Distance(observedFourth, snappedCorners[3])));
            if (maximumObservedDeviationMetres > Mathf.Max(0.001f, maximumSnapDistanceMetres))
            {
                failure =
                    $"The probe is {maximumObservedDeviationMetres * 1000f:0} mm from the rectangular guide. Move it toward the red target and try again.";
                snappedCorners = null;
                return false;
            }

            failure = string.Empty;
            return true;
        }
    }

    /// <summary>
    /// Guides a rectangular ground capture from the right-controller contact probe
    /// while Clear View is latched. Corners are TL, TR, BR, BL. Each press samples
    /// a short stable pose window before accepting a physical contact point.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FourCornerCaptureController : MonoBehaviour
    {
        private static readonly string[] CornerNames =
        {
            "top-left",
            "top-right",
            "bottom-right",
            "bottom-left"
        };

        [SerializeField] private Vector2 declaredDimensionsMetres = new Vector2(0.42f, 0.594f);
        [SerializeField] private Vector3 controllerContactOffsetLocal = new Vector3(0f, 0f, 0.08f);
        [SerializeField, Range(0.12f, 0.5f)] private float stableSampleWindowSeconds = 0.22f;
        [SerializeField, Range(3, 30)] private int minimumStableSamples = 6;
        [SerializeField, Range(0.002f, 0.025f)] private float maximumContactJitterMetres = 0.008f;
        [SerializeField, Range(0.02f, 0.12f)] private float maximumCornerSnapDistanceMetres = 0.075f;

        private readonly List<Vector3> corners = new List<Vector3>(4);
        private readonly List<Vector3> contactSamples = new List<Vector3>(32);
        private readonly List<GameObject> cornerMarkers = new List<GameObject>(4);
        private GroundglassAppController app;
        private QuestOpenXRViewSource viewSource;
        private MinimalStatusView status;
        private Coroutine samplingRoutine;
        private GameObject captureVisualRoot;
        private GameObject probeObject;
        private GameObject reviewObject;
        private LineRenderer reviewLine;
        private Material markerMaterial;
        private Material reviewMaterial;
        private float lastCornerSnapDeviationMetres;

        public int CapturedCornerCount => corners.Count;
        public string NextCornerName => corners.Count < CornerNames.Length ? CornerNames[corners.Count] : string.Empty;
        public bool IsReviewPending => Stage == GroundCaptureStage.Reviewing;
        public bool IsCaptureActive => Stage != GroundCaptureStage.Inactive;
        public bool IsSampling => Stage == GroundCaptureStage.Sampling;
        public GroundCaptureStage Stage { get; private set; }
        public Vector2 DeclaredDimensionsMetres => declaredDimensionsMetres;

        public void Initialize(
            GroundglassAppController controller,
            QuestOpenXRViewSource source,
            MinimalStatusView statusView)
        {
            Unsubscribe();
            app = controller;
            viewSource = source;
            status = statusView;
            if (app != null) app.ClearViewChanged += OnClearViewChanged;
            if (viewSource != null) viewSource.TrackingChanged += OnTrackingChanged;
        }

        private void Update()
        {
            if (!IsCaptureActive || IsReviewPending || IsSampling) return;
            if (TryReadContact(out var contact)) UpdateProbe(contact, true);
            else UpdateProbe(Vector3.zero, false);
        }

        public bool BeginGuidedCapture()
        {
            if (app == null || viewSource == null)
            {
                Report("Set Ground is unavailable because the Quest pose source is not ready.");
                return false;
            }

            if (IsCaptureActive)
            {
                Report(IsReviewPending
                    ? "Review the boundary. Press Menu to accept it, or X to retake the last corner."
                    : $"Set Ground is active. Touch {NextCornerName} with the red probe and press A.");
                return true;
            }

            if (!app.BeginPhysicalGroundCapture()) return false;
            corners.Clear();
            lastCornerSnapDeviationMetres = 0f;
            HideReview();
            EnsureCaptureVisuals();
            SetCornerMarkersVisible();
            Stage = GroundCaptureStage.Capturing;
            status?.SetCurrentInstrument("Set Ground");
            Report("SET GROUND — A2 portrait, 420 × 594 mm. Touch the top-left mark with the red probe and press A. X undoes; Menu cancels.");
            return true;
        }

        public void ResetCapture()
        {
            StopSampling();
            corners.Clear();
            HideReview();
            Stage = GroundCaptureStage.Inactive;
            SetCaptureVisualsActive(false);
            status?.SetCurrentInstrument("Direct View");
        }

        public void CompleteReview(bool accepted)
        {
            if (!accepted)
            {
                Report("The boundary was not accepted. Press X to retake the last corner or Menu to cancel.");
                return;
            }

            corners.Clear();
            HideReview();
            Stage = GroundCaptureStage.Inactive;
            SetCaptureVisualsActive(false);
            status?.SetCurrentInstrument("Direct View");
        }

        public bool CancelGuidedCapture()
        {
            if (!IsCaptureActive) return false;
            StopSampling();
            corners.Clear();
            HideReview();
            Stage = GroundCaptureStage.Inactive;
            SetCaptureVisualsActive(false);
            status?.SetCurrentInstrument("Direct View");
            var restored = app != null && app.RestorePreparedFixtureAfterCancelledCapture();
            Report(restored
                ? "Set Ground cancelled. The prepared Demo alignment is available; press left trigger to restore it."
                : "Set Ground cancelled. Guidance remains hidden until a ground is registered.");
            return true;
        }

        public bool CancelPartialCapture()
        {
            return CancelGuidedCapture();
        }

        public bool UndoLastCorner()
        {
            if (!IsCaptureActive)
            {
                Report("Open Tools and choose Set My Ground before capturing corners.");
                return false;
            }

            StopSampling();
            if (IsReviewPending)
            {
                HideReview();
                if (app == null || !app.BeginPhysicalGroundCapture())
                {
                    Report("Tracking is not ready to retake this corner. Guidance remains hidden.");
                    return false;
                }
            }

            if (corners.Count == 0)
            {
                Stage = GroundCaptureStage.Capturing;
                Report("No corner has been captured. Touch the top-left mark with the red probe and press A.");
                return false;
            }

            var removedName = CornerNames[corners.Count - 1];
            corners.RemoveAt(corners.Count - 1);
            Stage = GroundCaptureStage.Capturing;
            SetCornerMarkersVisible();
            Report($"Removed {removedName}. Touch {NextCornerName} with the red probe and press A.");
            return true;
        }

        public bool CaptureNextCorner()
        {
            if (!IsCaptureActive)
            {
                Report("Open Tools and choose Set My Ground before capturing corners.");
                return false;
            }

            if (IsReviewPending)
            {
                Report("Review the boundary. Press Menu to accept it, or X to retake the last corner.");
                return false;
            }

            if (IsSampling)
            {
                Report("Keep the red probe still while this corner is sampled.");
                return false;
            }

            if (app == null || viewSource == null || !app.IsClearViewLatched)
            {
                Report("Set Ground requires Clear View and a current Quest controller pose.");
                return false;
            }

            samplingRoutine = StartCoroutine(SampleStableContact());
            return true;
        }

        private IEnumerator SampleStableContact()
        {
            Stage = GroundCaptureStage.Sampling;
            contactSamples.Clear();
            Report($"Hold the red probe still on the {NextCornerName} mark…");
            var deadline = Time.realtimeSinceStartup + Mathf.Max(0.12f, stableSampleWindowSeconds);
            while (Time.realtimeSinceStartup < deadline)
            {
                if (TryReadContact(out var contact))
                {
                    contactSamples.Add(contact);
                    UpdateProbe(contact, true);
                }
                else
                {
                    UpdateProbe(Vector3.zero, false);
                }
                yield return null;
            }

            samplingRoutine = null;
            Stage = GroundCaptureStage.Capturing;
            if (!StableContactEstimator.TryEstimate(
                    contactSamples,
                    minimumStableSamples,
                    maximumContactJitterMetres,
                    out var estimate,
                    out var failure))
            {
                Report(failure + $" The next mark is {NextCornerName}.");
                yield break;
            }

            AcceptContact(estimate);
        }

        private void AcceptContact(StableContactEstimate estimate)
        {
            if (corners.Count == 3)
            {
                if (!RectangularCornerSnapper.TryComplete(
                        corners,
                        estimate.Position,
                        declaredDimensionsMetres,
                        maximumCornerSnapDistanceMetres,
                        out var snappedCorners,
                        out lastCornerSnapDeviationMetres,
                        out var snapFailure))
                {
                    Report(snapFailure + " The bottom-left mark remains active.");
                    return;
                }

                corners.Clear();
                corners.AddRange(snappedCorners);
            }
            else
            {
                corners.Add(estimate.Position);
            }
            SetCornerMarkersVisible();
            SendCaptureHaptic();
            if (corners.Count < 4)
            {
                Report(corners.Count == 3
                    ? $"Captured bottom-right ({estimate.MaximumDeviationMetres * 1000f:0.0} mm movement). Move the probe to the red bottom-left target and press A; the final corner will snap square."
                    : $"Captured {CornerNames[corners.Count - 1]} ({estimate.MaximumDeviationMetres * 1000f:0.0} mm movement). Touch {NextCornerName} and press A.");
                return;
            }

            var captured = corners.ToArray();
            if (!app.TrySetGroundFromCorners(captured, declaredDimensionsMetres, out var solved, out var failure))
            {
                corners.RemoveAt(corners.Count - 1);
                SetCornerMarkersVisible();
                Report(failure + " Retake bottom-left with A, or press X to undo another corner.");
                return;
            }

            if (!ShowReview(AppliedCorners(solved)))
            {
                app.InvalidateRegistration("Calibration boundary could not be shown; capture again after resolving the shader fault.", true);
                Stage = GroundCaptureStage.Capturing;
                return;
            }

            Stage = GroundCaptureStage.Reviewing;
            var widthResidual = Mathf.Abs(solved.MeasuredDimensions.x - solved.AppliedDimensions.x) * 1000f;
            var heightResidual = Mathf.Abs(solved.MeasuredDimensions.y - solved.AppliedDimensions.y) * 1000f;
            Report($"CHECK THE RED BOUNDARY — final corner snapped from {lastCornerSnapDeviationMetres * 1000f:0} mm; plane {solved.PlanarityErrorMetres * 1000f:0.0} mm; size residual {widthResidual:0.0}/{heightResidual:0.0} mm. Menu accepts; X retakes the last corner.");
        }

        private bool TryReadContact(out Vector3 contact)
        {
            contact = default;
            if (viewSource == null ||
                !viewSource.TryGetLatestSample(out var sample) ||
                sample.Tracking == null ||
                !sample.Tracking.AllowsPreciseOverlay ||
                !sample.RightController.IsAvailable ||
                sample.RightController.Confidence < 0.7d)
            {
                return false;
            }

            var pose = sample.RightController.Pose;
            var position = new Vector3((float)pose.Position.X, (float)pose.Position.Y, (float)pose.Position.Z);
            var rotation = new Quaternion(
                (float)pose.Rotation.X,
                (float)pose.Rotation.Y,
                (float)pose.Rotation.Z,
                (float)pose.Rotation.W);
            contact = position + rotation * controllerContactOffsetLocal;
            return true;
        }

        private static Vector3[] AppliedCorners(GroundCalibrationResult solved)
        {
            var halfWidth = solved.AppliedDimensions.x * 0.5f;
            var halfHeight = solved.AppliedDimensions.y * 0.5f;
            return new[]
            {
                solved.Centre + solved.Orientation * new Vector3(-halfWidth, halfHeight, 0f),
                solved.Centre + solved.Orientation * new Vector3(halfWidth, halfHeight, 0f),
                solved.Centre + solved.Orientation * new Vector3(halfWidth, -halfHeight, 0f),
                solved.Centre + solved.Orientation * new Vector3(-halfWidth, -halfHeight, 0f)
            };
        }

        private void Report(string message)
        {
            status?.ShowStatus(message);
            if (app != null && app.IsClearViewLatched) status?.ShowClearCue(message);
        }

        private void OnClearViewChanged(bool active, string reason)
        {
            if (active || !IsCaptureActive) return;
            var wasReviewing = IsReviewPending;
            ResetCapture();
            if (wasReviewing)
                app?.InvalidateRegistration("Calibration review ended before confirmation. Capture the four marks again.", true);
            status?.ShowStatus("Set Ground stopped because Clear View ended before confirmation.");
        }

        private void OnTrackingChanged(TrackingStatus tracking)
        {
            if ((tracking != null && tracking.AllowsPreciseOverlay) || !IsCaptureActive) return;
            StopSampling();
            corners.Clear();
            HideReview();
            Stage = GroundCaptureStage.Capturing;
            SetCornerMarkersVisible();
            Report("Tracking changed. Set Ground restarted at top-left; guidance remains hidden.");
        }

        private void EnsureCaptureVisuals()
        {
            if (captureVisualRoot != null) return;
            captureVisualRoot = new GameObject("Set Ground Contact Visuals");
            captureVisualRoot.transform.SetParent(transform, false);

            var shader = Shader.Find("Groundglass Atelier/Quiet Line");
            if (shader != null)
            {
                markerMaterial = new Material(shader) { name = "Set Ground Contact (Runtime)" };
                var colour = GroundglassTheme.RedChalk;
                colour.a = 0.94f;
                markerMaterial.color = colour;
            }

            probeObject = CreateMarker("Controller Contact Probe", 0.014f);
            for (var index = 0; index < 4; index++)
                cornerMarkers.Add(CreateMarker("Captured " + CornerNames[index], 0.018f));
        }

        private GameObject CreateMarker(string label, float diameter)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = label;
            marker.transform.SetParent(captureVisualRoot.transform, false);
            marker.transform.localScale = Vector3.one * diameter;
            var collider = marker.GetComponent<Collider>();
            DestroyOwned(collider);
            var renderer = marker.GetComponent<MeshRenderer>();
            if (renderer != null && markerMaterial != null) renderer.sharedMaterial = markerMaterial;
            marker.SetActive(false);
            return marker;
        }

        private void UpdateProbe(Vector3 contact, bool available)
        {
            EnsureCaptureVisuals();
            if (probeObject == null) return;
            probeObject.SetActive(available && IsCaptureActive && !IsReviewPending);
            if (available)
            {
                probeObject.transform.position =
                    TryGetSnappedFourthTarget(out var target) &&
                    Vector3.Distance(contact, target) <= maximumCornerSnapDistanceMetres
                        ? target
                        : contact;
            }
        }

        private void SetCornerMarkersVisible()
        {
            EnsureCaptureVisuals();
            for (var index = 0; index < cornerMarkers.Count; index++)
            {
                var snapTarget = Vector3.zero;
                var isSnapTarget = index == 3 && corners.Count == 3 &&
                                   TryGetSnappedFourthTarget(out snapTarget);
                var visible = (index < corners.Count || isSnapTarget) && IsCaptureActive;
                cornerMarkers[index].SetActive(visible);
                if (!visible) continue;
                cornerMarkers[index].transform.position = isSnapTarget ? snapTarget : corners[index];
                cornerMarkers[index].transform.localScale = Vector3.one * (isSnapTarget ? 0.032f : 0.018f);
            }
        }

        private bool TryGetSnappedFourthTarget(out Vector3 target)
        {
            target = default;
            if (corners.Count != 3 ||
                !RectangularCornerSnapper.TryPredict(
                    corners,
                    declaredDimensionsMetres,
                    out var predicted,
                    out _))
            {
                return false;
            }

            target = predicted[3];
            return true;
        }

        private void SetCaptureVisualsActive(bool active)
        {
            if (captureVisualRoot != null) captureVisualRoot.SetActive(active);
            if (active) SetCornerMarkersVisible();
        }

        private bool ShowReview(IReadOnlyList<Vector3> captured)
        {
            if (reviewObject == null)
            {
                var shader = Shader.Find("Groundglass Atelier/Quiet Line");
                if (shader == null)
                {
                    Report("Calibration review shader is unavailable.");
                    return false;
                }

                reviewObject = new GameObject("Essential Set Ground Boundary Review");
                reviewObject.transform.SetParent(transform, false);
                reviewLine = reviewObject.AddComponent<LineRenderer>();
                reviewLine.useWorldSpace = true;
                reviewLine.loop = true;
                reviewLine.widthMultiplier = 0.006f;
                reviewLine.positionCount = 4;
                reviewMaterial = new Material(shader) { name = "Set Ground Review (Runtime)" };
                var colour = GroundglassTheme.RedChalk;
                colour.a = 0.82f;
                reviewMaterial.color = colour;
                reviewLine.sharedMaterial = reviewMaterial;
            }

            for (var index = 0; index < 4; index++) reviewLine.SetPosition(index, captured[index]);
            reviewObject.SetActive(true);
            return true;
        }

        private void HideReview()
        {
            if (reviewObject != null) reviewObject.SetActive(false);
        }

        private void StopSampling()
        {
            if (samplingRoutine != null)
            {
                StopCoroutine(samplingRoutine);
                samplingRoutine = null;
            }
            contactSamples.Clear();
            if (Stage == GroundCaptureStage.Sampling) Stage = GroundCaptureStage.Capturing;
        }

        private static void SendCaptureHaptic()
        {
            var controller = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            if (!controller.isValid ||
                !controller.TryGetHapticCapabilities(out var capabilities) ||
                !capabilities.supportsImpulse)
            {
                return;
            }
            controller.SendHapticImpulse(0u, 0.18f, 0.04f);
        }

        private void OnDestroy()
        {
            Unsubscribe();
            StopSampling();
            DestroyOwned(reviewMaterial);
            DestroyOwned(reviewObject);
            DestroyOwned(markerMaterial);
            DestroyOwned(captureVisualRoot);
        }

        private void Unsubscribe()
        {
            if (app != null) app.ClearViewChanged -= OnClearViewChanged;
            if (viewSource != null) viewSource.TrackingChanged -= OnTrackingChanged;
        }

        private static void DestroyOwned(Object value)
        {
            if (value == null) return;
            if (Application.isPlaying) Destroy(value);
            else DestroyImmediate(value);
        }
    }
}
