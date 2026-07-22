using GroundglassAtelier.Core.Application.Session;
using GroundglassAtelier.Core.Domain.Geometry;
using GroundglassAtelier.Core.Domain.Studies;
using GroundglassAtelier.Ports.Input;
using GroundglassAtelier.Presentation.Rendering;
using UnityEngine;

namespace GroundglassAtelier.Presentation.Runtime
{
    [DisallowMultipleComponent]
    public sealed class StudyPlacementRuntimeController : MonoBehaviour
    {
        private const string BundledStudyId = "owner-landscape-demo";

        private GroundglassAppController app;
        private RegisteredGroundVisual groundVisual;
        private MinimalStatusView statusView;
        private AtelierSession session = AtelierSession.AtThreshold();
        private StudyPlacement placement;
        private StudyPlacement fixedSnapshot;
        private int referencePixelWidth;
        private int referencePixelHeight;

        public AtelierInterfaceState InterfaceState => session.InterfaceState;
        public StudyPlacement Placement => placement;
        public bool IsPlacementActive => session.InterfaceState == AtelierInterfaceState.Placement;
        public bool HasFixedPlacement => session.HasFixedPlacement;

        public void Initialize(
            GroundglassAppController controller,
            RegisteredGroundVisual visual,
            MinimalStatusView view,
            int pixelWidth,
            int pixelHeight)
        {
            app = controller;
            groundVisual = visual;
            statusView = view;
            referencePixelWidth = Mathf.Max(1, pixelWidth);
            referencePixelHeight = Mathf.Max(1, pixelHeight);
        }

        public bool BeginOrEditPlacement()
        {
            if (!CanPlaceStudy()) return false;

            if (session.InterfaceState == AtelierInterfaceState.Threshold)
                session = session.EnterAtelier();

            if (session.InterfaceState == AtelierInterfaceState.StudyCabinet)
            {
                session = session.ChooseStudy(BundledStudyId);
                placement = CreateFittedPlacement();
                fixedSnapshot = null;
                // Placement is an alignment task, so begin with an unmistakable
                // Study. The artist can lower it with Veil after Fix Position.
                app.SetLayerState("lucida", true, 0.85f);
                app.ConfigureVeil(0.75f, app.FadeDurationSeconds, app.PulseDurationSeconds);
                // Placement must reveal the nominated Veil explicitly. RestoreView
                // restores historical visibility and can legitimately restore zero
                // after Direct View, leaving a correctly placed Study transparent.
                app.Execute(new AtelierCommand(
                    AtelierCommandKind.StartVeil,
                    targetId: "placement-entry",
                    durationSeconds: 0d));
            }
            else if (session.InterfaceState == AtelierInterfaceState.WorkingView)
            {
                session = session.EditPlacement();
                fixedSnapshot = placement;
                placement = placement.Reopen();
            }

            ApplyPlacement();
            statusView?.SetCurrentInstrument("Place Study");
            statusView?.ShowStatus(
                "Place Study: right stick moves; left stick scales or rotates. Hold right grip for fine adjustment. A fixes position; X begins again; Menu cancels.");
            return true;
        }

        public bool Move(Vec2 deltaMetres)
        {
            if (!IsPlacementActive || placement == null) return false;
            placement = placement.MoveBy(deltaMetres);
            RecoverIfNeeded();
            ApplyPlacement();
            return true;
        }

        public bool Scale(double multiplier)
        {
            if (!IsPlacementActive || placement == null) return false;
            var proposed = placement.ScaleBy(multiplier);
            if (multiplier > 1d && !PlacementAreaContains(proposed.AxisAlignedBounds))
            {
                statusView?.ShowStatus(
                    "The Study has reached the edge of the drawing surface. Reduce its size or move it before enlarging further.");
                return true;
            }

            placement = proposed;
            ApplyPlacement();
            return true;
        }

        public bool Rotate(double degrees)
        {
            if (!IsPlacementActive || placement == null) return false;
            placement = placement.RotateBy(degrees);
            ApplyPlacement();
            return true;
        }

        public bool FixPosition()
        {
            if (!IsPlacementActive || placement == null) return false;
            placement = placement.FixPosition();
            fixedSnapshot = placement;
            session = session.FixPosition();
            ApplyPlacement();
            statusView?.SetCurrentInstrument("Working View");
            statusView?.ShowStatus("Position fixed. Open Tools and choose Revise Study Placement to make a correction.");
            return true;
        }

        public bool BeginAgain()
        {
            if (!IsPlacementActive || placement == null) return false;
            placement = placement.BeginAgain();
            fixedSnapshot = null;
            session = session.BeginAgain();
            ApplyPlacement();
            statusView?.ShowStatus("Study returned to its fitted position.");
            return true;
        }

        public bool Cancel()
        {
            if (!IsPlacementActive) return false;

            var wasEditing = session.EditingFixedPlacement;
            session = session.CancelPlacement();
            if (wasEditing && fixedSnapshot != null)
            {
                placement = fixedSnapshot;
                ApplyPlacement();
                statusView?.SetCurrentInstrument("Working View");
                statusView?.ShowStatus("Placement changes cancelled. The fixed position was preserved.");
            }
            else
            {
                placement = null;
                fixedSnapshot = null;
                groundVisual?.ClearStudyPlacement();
                app?.ResetToDirectView();
                statusView?.SetCurrentInstrument("Study Cabinet");
                statusView?.ShowStatus("Placement cancelled. Choose Place Study when ready.");
            }
            return true;
        }

        public bool ReturnToWorkingArea()
        {
            if (!IsPlacementActive || placement == null) return false;
            placement = placement.ReturnToWorkingArea();
            fixedSnapshot = null;
            session = session.BeginAgain();
            ApplyPlacement();
            statusView?.ShowStatus("The Study was outside the working area and has been returned to view.");
            return true;
        }

        private bool CanPlaceStudy()
        {
            if (app == null || groundVisual == null)
            {
                statusView?.ShowStatus("Study placement is not ready.");
                return false;
            }

            if (app.IsClearViewLatched)
            {
                statusView?.ShowClearCue("Restore controls before revising Study placement.");
                return false;
            }

            if (!app.PreciseOverlayAllowed || !app.RegistrationAllowsOverlay)
            {
                statusView?.ShowStatus("Verify tracking and the drawing surface before placing the Study.");
                return false;
            }

            return true;
        }

        private StudyPlacement CreateFittedPlacement()
        {
            var dimensions = groundVisual.DimensionsMetres;
            return StudyPlacement.CreateFitted(
                referencePixelWidth,
                referencePixelHeight,
                new Rect2(0d, 0d, dimensions.x, dimensions.y));
        }

        private bool PlacementAreaContains(Rect2 bounds)
        {
            var dimensions = groundVisual.DimensionsMetres;
            const double tolerance = 0.000001d;
            return bounds.X >= -tolerance &&
                   bounds.Y >= -tolerance &&
                   bounds.X + bounds.Width <= dimensions.x + tolerance &&
                   bounds.Y + bounds.Height <= dimensions.y + tolerance;
        }

        private void RecoverIfNeeded()
        {
            var dimensions = groundVisual.DimensionsMetres;
            var area = new Rect2(0d, 0d, dimensions.x, dimensions.y);
            if (placement.NeedsRecovery(area))
            {
                placement = placement.ReturnToWorkingArea();
                fixedSnapshot = null;
                session = session.BeginAgain();
                statusView?.ShowStatus("The Study moved outside the working area and was returned to view.");
            }
        }

        private void ApplyPlacement()
        {
            if (groundVisual == null || placement == null) return;
            var centre = placement.Center;
            var size = placement.Size;
            groundVisual.SetStudyPlacement(
                new Vector2((float)centre.X, (float)centre.Y),
                new Vector2((float)size.X, (float)size.Y),
                (float)placement.RotationDegrees);
        }
    }
}
