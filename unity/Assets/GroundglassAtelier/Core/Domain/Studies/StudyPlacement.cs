using System;
using GroundglassAtelier.Core.Domain.Geometry;

namespace GroundglassAtelier.Core.Domain.Studies
{
    public enum StudyPlacementState
    {
        Editable,
        Fixed
    }

    /// <summary>
    /// Device-independent 2D placement on a registered physical ground.
    /// The Study's aspect ratio is always preserved in the MVP.
    /// </summary>
    [Serializable]
    public sealed class StudyPlacement
    {
        public const double MinimumScale = 0.05d;
        public const double MaximumScale = 8d;

        private StudyPlacement(
            double aspectRatio,
            Vec2 fittedSize,
            Vec2 initialCenter,
            Vec2 center,
            double uniformScale,
            double rotationDegrees,
            StudyPlacementState state)
        {
            AspectRatio = aspectRatio;
            FittedSize = fittedSize;
            InitialCenter = initialCenter;
            Center = center;
            UniformScale = uniformScale;
            RotationDegrees = NormalizeDegrees(rotationDegrees);
            State = state;
        }

        public double AspectRatio { get; private set; }
        public Vec2 FittedSize { get; private set; }
        public Vec2 InitialCenter { get; private set; }
        public Vec2 Center { get; private set; }
        public double UniformScale { get; private set; }
        public double RotationDegrees { get; private set; }
        public StudyPlacementState State { get; private set; }
        public bool IsFixed { get { return State == StudyPlacementState.Fixed; } }
        public Vec2 Size { get { return FittedSize * UniformScale; } }

        public static StudyPlacement CreateFitted(
            int pixelWidth,
            int pixelHeight,
            Rect2 usableArea,
            double insetFraction = 0.08d)
        {
            if (pixelWidth <= 0) throw new ArgumentOutOfRangeException("pixelWidth");
            if (pixelHeight <= 0) throw new ArgumentOutOfRangeException("pixelHeight");
            Numeric.RequireFinite(insetFraction, "insetFraction");
            if (usableArea.Width <= 0d || usableArea.Height <= 0d)
                throw new ArgumentOutOfRangeException("usableArea", "The usable placement area must be positive.");
            if (insetFraction < 0d || insetFraction >= 0.5d)
                throw new ArgumentOutOfRangeException("insetFraction");

            var aspectRatio = (double)pixelWidth / pixelHeight;
            var availableWidth = usableArea.Width * (1d - (2d * insetFraction));
            var availableHeight = usableArea.Height * (1d - (2d * insetFraction));
            var fittedWidth = availableWidth;
            var fittedHeight = fittedWidth / aspectRatio;
            if (fittedHeight > availableHeight)
            {
                fittedHeight = availableHeight;
                fittedWidth = fittedHeight * aspectRatio;
            }

            var fittedSize = new Vec2(fittedWidth, fittedHeight);
            return new StudyPlacement(
                aspectRatio,
                fittedSize,
                usableArea.Center,
                usableArea.Center,
                1d,
                0d,
                StudyPlacementState.Editable);
        }

        public StudyPlacement MoveBy(Vec2 delta)
        {
            RequireEditable();
            return Copy(Center + delta, UniformScale, RotationDegrees, State);
        }

        public StudyPlacement ScaleBy(double multiplier)
        {
            RequireEditable();
            Numeric.RequireFinite(multiplier, "multiplier");
            if (multiplier <= 0d) throw new ArgumentOutOfRangeException("multiplier");
            return Copy(Center, ClampScale(UniformScale * multiplier), RotationDegrees, State);
        }

        public StudyPlacement RotateBy(double degrees)
        {
            RequireEditable();
            Numeric.RequireFinite(degrees, "degrees");
            return Copy(Center, UniformScale, RotationDegrees + degrees, State);
        }

        public StudyPlacement FixPosition()
        {
            RequireEditable();
            return Copy(Center, UniformScale, RotationDegrees, StudyPlacementState.Fixed);
        }

        public StudyPlacement Reopen()
        {
            return IsFixed
                ? Copy(Center, UniformScale, RotationDegrees, StudyPlacementState.Editable)
                : this;
        }

        public StudyPlacement BeginAgain()
        {
            return Copy(InitialCenter, 1d, 0d, StudyPlacementState.Editable);
        }

        public bool NeedsRecovery(Rect2 usableArea)
        {
            var bounds = AxisAlignedBounds;
            var tooSmall = bounds.Width < usableArea.Width * 0.02d ||
                           bounds.Height < usableArea.Height * 0.02d;
            var tooLarge = bounds.Width > usableArea.Width * 4d ||
                           bounds.Height > usableArea.Height * 4d;
            return !usableArea.Contains(Center) || tooSmall || tooLarge;
        }

        public StudyPlacement ReturnToWorkingArea()
        {
            return BeginAgain();
        }

        public Rect2 AxisAlignedBounds
        {
            get
            {
                var radians = RotationDegrees * (Math.PI / 180d);
                var cosine = Math.Abs(Math.Cos(radians));
                var sine = Math.Abs(Math.Sin(radians));
                var size = Size;
                var width = (size.X * cosine) + (size.Y * sine);
                var height = (size.X * sine) + (size.Y * cosine);
                return new Rect2(Center.X - (width * 0.5d), Center.Y - (height * 0.5d), width, height);
            }
        }

        private StudyPlacement Copy(Vec2 center, double uniformScale, double rotationDegrees, StudyPlacementState state)
        {
            return new StudyPlacement(
                AspectRatio,
                FittedSize,
                InitialCenter,
                center,
                uniformScale,
                rotationDegrees,
                state);
        }

        private void RequireEditable()
        {
            if (IsFixed)
                throw new InvalidOperationException("Reopen placement controls before changing a fixed Study.");
        }

        private static double ClampScale(double scale)
        {
            return Math.Max(MinimumScale, Math.Min(MaximumScale, scale));
        }

        private static double NormalizeDegrees(double degrees)
        {
            var normalized = degrees % 360d;
            if (normalized >= 180d) normalized -= 360d;
            if (normalized < -180d) normalized += 360d;
            return normalized;
        }
    }
}
