using System;

namespace GroundglassAtelier.Core.Application.Session
{
    public enum AtelierInterfaceState
    {
        Threshold,
        StudyCabinet,
        Placement,
        WorkingView
    }

    /// <summary>
    /// Immutable state for the four-view MVP journey. Runtime presentation can adopt
    /// this incrementally without disturbing the verified Quest safety path.
    /// </summary>
    public sealed class AtelierSession
    {
        private AtelierSession(
            AtelierInterfaceState interfaceState,
            string activeStudyId,
            bool hasFixedPlacement,
            bool editingFixedPlacement,
            bool controlsVisible,
            bool trackingInterrupted)
        {
            InterfaceState = interfaceState;
            ActiveStudyId = activeStudyId ?? string.Empty;
            HasFixedPlacement = hasFixedPlacement;
            EditingFixedPlacement = editingFixedPlacement;
            ControlsVisible = controlsVisible;
            TrackingInterrupted = trackingInterrupted;
        }

        public AtelierInterfaceState InterfaceState { get; private set; }
        public string ActiveStudyId { get; private set; }
        public bool HasStudy { get { return !string.IsNullOrWhiteSpace(ActiveStudyId); } }
        public bool HasFixedPlacement { get; private set; }
        public bool EditingFixedPlacement { get; private set; }
        public bool ControlsVisible { get; private set; }
        public bool TrackingInterrupted { get; private set; }

        public static AtelierSession AtThreshold()
        {
            return new AtelierSession(AtelierInterfaceState.Threshold, string.Empty, false, false, true, false);
        }

        public AtelierSession EnterAtelier()
        {
            RequireState(AtelierInterfaceState.Threshold);
            return Copy(AtelierInterfaceState.StudyCabinet, string.Empty, false, false, true);
        }

        public AtelierSession Return()
        {
            if (InterfaceState == AtelierInterfaceState.StudyCabinet)
                return Copy(AtelierInterfaceState.Threshold, string.Empty, false, false, true);

            if (InterfaceState == AtelierInterfaceState.Placement)
                return CancelPlacement();

            if (InterfaceState == AtelierInterfaceState.WorkingView)
                return Copy(AtelierInterfaceState.StudyCabinet, string.Empty, false, false, true);

            throw InvalidTransition("Return");
        }

        public AtelierSession ChooseStudy(string studyId)
        {
            RequireState(AtelierInterfaceState.StudyCabinet);
            if (string.IsNullOrWhiteSpace(studyId))
                throw new ArgumentException("A Study id is required.", "studyId");
            return Copy(AtelierInterfaceState.Placement, studyId, false, false, true);
        }

        public AtelierSession FixPosition()
        {
            RequireState(AtelierInterfaceState.Placement);
            if (!HasStudy) throw new InvalidOperationException("A Study must be chosen before its position can be fixed.");
            return Copy(AtelierInterfaceState.WorkingView, ActiveStudyId, true, false, true);
        }

        public AtelierSession EditPlacement()
        {
            RequireState(AtelierInterfaceState.WorkingView);
            if (!HasFixedPlacement) throw new InvalidOperationException("There is no fixed position to edit.");
            return Copy(AtelierInterfaceState.Placement, ActiveStudyId, true, true, true);
        }

        public AtelierSession BeginAgain()
        {
            RequireState(AtelierInterfaceState.Placement);
            return Copy(AtelierInterfaceState.Placement, ActiveStudyId, false, false, true);
        }

        public AtelierSession CancelPlacement()
        {
            RequireState(AtelierInterfaceState.Placement);
            return EditingFixedPlacement
                ? Copy(AtelierInterfaceState.WorkingView, ActiveStudyId, true, false, true)
                : Copy(AtelierInterfaceState.StudyCabinet, string.Empty, false, false, true);
        }

        public AtelierSession ClearView()
        {
            RequireState(AtelierInterfaceState.WorkingView);
            return Copy(InterfaceState, ActiveStudyId, HasFixedPlacement, false, false);
        }

        public AtelierSession RestoreControls()
        {
            RequireState(AtelierInterfaceState.WorkingView);
            return Copy(InterfaceState, ActiveStudyId, HasFixedPlacement, false, true);
        }

        public AtelierSession InterruptTracking()
        {
            return new AtelierSession(
                InterfaceState,
                ActiveStudyId,
                HasFixedPlacement,
                EditingFixedPlacement,
                ControlsVisible,
                true);
        }

        public AtelierSession RestoreTracking()
        {
            return new AtelierSession(
                InterfaceState,
                ActiveStudyId,
                HasFixedPlacement,
                EditingFixedPlacement,
                ControlsVisible,
                false);
        }

        private AtelierSession Copy(
            AtelierInterfaceState interfaceState,
            string activeStudyId,
            bool hasFixedPlacement,
            bool editingFixedPlacement,
            bool controlsVisible)
        {
            return new AtelierSession(
                interfaceState,
                activeStudyId,
                hasFixedPlacement,
                editingFixedPlacement,
                controlsVisible,
                TrackingInterrupted);
        }

        private void RequireState(AtelierInterfaceState required)
        {
            if (InterfaceState != required)
                throw InvalidTransition("This action");
        }

        private InvalidOperationException InvalidTransition(string action)
        {
            return new InvalidOperationException(action + " is not available from " + InterfaceState + ".");
        }
    }
}
