using System;
using System.Collections.Generic;
using GroundglassAtelier.Core.Domain.Geometry;
using GroundglassAtelier.Core.Domain.Murals;
using GroundglassAtelier.Core.Domain.Veil;

namespace GroundglassAtelier.Core.Domain.Studies
{
    public enum ReferenceSourceKind { Bundled, Imported, Captured, Frozen }
    public enum GroundKind { Page, Canvas, Wall, Mural, Other }
    public enum OpticalMode { CameraLucida, CameraObscura, ClaudeGlass }
    public enum CalibrationState { Unverified, Valid, Stale, Invalid }

    [Serializable]
    public struct NormalizedRect : IEquatable<NormalizedRect>
    {
        public readonly double X;
        public readonly double Y;
        public readonly double Width;
        public readonly double Height;

        public NormalizedRect(double x, double y, double width, double height)
        {
            Numeric.RequireFinite(x, "x"); Numeric.RequireFinite(y, "y");
            Numeric.RequireFinite(width, "width"); Numeric.RequireFinite(height, "height");
            if (x < 0d || y < 0d || width <= 0d || height <= 0d || x + width > 1d + Numeric.Epsilon || y + height > 1d + Numeric.Epsilon)
                throw new ArgumentOutOfRangeException("A normalized crop must be positive and contained in [0,1].");
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public static NormalizedRect Full { get { return new NormalizedRect(0d, 0d, 1d, 1d); } }
        public bool Contains(Vec2 point)
        {
            return point.X >= X && point.X <= X + Width && point.Y >= Y && point.Y <= Y + Height;
        }
        public bool Equals(NormalizedRect other)
        {
            return X.Equals(other.X) && Y.Equals(other.Y) && Width.Equals(other.Width) && Height.Equals(other.Height);
        }
        public override bool Equals(object obj) { return obj is NormalizedRect && Equals((NormalizedRect)obj); }
        public override int GetHashCode() { unchecked { return (((X.GetHashCode() * 397) ^ Y.GetHashCode()) * 397) ^ Width.GetHashCode() ^ Height.GetHashCode(); } }
    }

    [Serializable]
    public sealed class ReferenceDefinition
    {
        public ReferenceDefinition(
            string assetId,
            string contentHash,
            ReferenceSourceKind sourceKind,
            int pixelWidth,
            int pixelHeight,
            NormalizedRect crop,
            double horizonY,
            double fieldOfViewDegrees,
            bool rightsClearedForDemo)
        {
            if (string.IsNullOrWhiteSpace(assetId)) throw new ArgumentException("A reference asset id is required.", "assetId");
            if (pixelWidth <= 0 || pixelHeight <= 0) throw new ArgumentOutOfRangeException("Reference dimensions must be positive.");
            Numeric.RequireFinite(horizonY, "horizonY"); Numeric.RequireFinite(fieldOfViewDegrees, "fieldOfViewDegrees");
            if (horizonY < 0d || horizonY > 1d) throw new ArgumentOutOfRangeException("horizonY");
            if (fieldOfViewDegrees < 0d || fieldOfViewDegrees >= 180d) throw new ArgumentOutOfRangeException("fieldOfViewDegrees");
            AssetId = assetId;
            ContentHash = contentHash ?? string.Empty;
            SourceKind = sourceKind;
            PixelWidth = pixelWidth;
            PixelHeight = pixelHeight;
            Crop = crop;
            HorizonY = horizonY;
            FieldOfViewDegrees = fieldOfViewDegrees;
            RightsClearedForDemo = rightsClearedForDemo;
        }

        public string AssetId { get; private set; }
        public string ContentHash { get; private set; }
        public ReferenceSourceKind SourceKind { get; private set; }
        public int PixelWidth { get; private set; }
        public int PixelHeight { get; private set; }
        public NormalizedRect Crop { get; private set; }
        public double HorizonY { get; private set; }
        public double FieldOfViewDegrees { get; private set; }
        public bool RightsClearedForDemo { get; private set; }
    }

    [Serializable]
    public sealed class GroundDefinition
    {
        public GroundDefinition(GroundKind kind, string label, double widthMeters, double heightMeters)
        {
            Numeric.RequireFinite(widthMeters, "widthMeters"); Numeric.RequireFinite(heightMeters, "heightMeters");
            if (widthMeters <= 0d || heightMeters <= 0d) throw new ArgumentOutOfRangeException("Ground dimensions must be positive.");
            Kind = kind;
            Label = label ?? string.Empty;
            WidthMeters = widthMeters;
            HeightMeters = heightMeters;
        }

        public GroundKind Kind { get; private set; }
        public string Label { get; private set; }
        public double WidthMeters { get; private set; }
        public double HeightMeters { get; private set; }
        public Rect2 CanonicalBounds { get { return new Rect2(0d, 0d, WidthMeters, HeightMeters); } }
    }

    [Serializable]
    public sealed class RegistrationLandmark
    {
        public RegistrationLandmark(string label, Vec2 referenceUv, Vec2 groundPoint)
        {
            Label = label ?? string.Empty;
            ReferenceUv = referenceUv;
            GroundPoint = groundPoint;
        }
        public string Label { get; private set; }
        public Vec2 ReferenceUv { get; private set; }
        public Vec2 GroundPoint { get; private set; }
    }

    [Serializable]
    public sealed class CompositionRegistration
    {
        private readonly RegistrationLandmark[] _landmarks;

        public CompositionRegistration(
            NormalizedRect crop,
            Matrix3x3 referenceUvToGround,
            Vec2 translationMeters,
            Vec2 scaleMeters,
            double rotationDegrees,
            bool mirrorHorizontal,
            IEnumerable<RegistrationLandmark> landmarks)
        {
            Numeric.RequireFinite(rotationDegrees, "rotationDegrees");
            if (scaleMeters.X <= 0d || scaleMeters.Y <= 0d) throw new ArgumentOutOfRangeException("scaleMeters");
            Crop = crop;
            ReferenceUvToGround = referenceUvToGround;
            TranslationMeters = translationMeters;
            ScaleMeters = scaleMeters;
            RotationDegrees = rotationDegrees;
            MirrorHorizontal = mirrorHorizontal;
            _landmarks = landmarks == null ? new RegistrationLandmark[0] : new List<RegistrationLandmark>(landmarks).ToArray();
        }

        public NormalizedRect Crop { get; private set; }
        public Matrix3x3 ReferenceUvToGround { get; private set; }
        public Vec2 TranslationMeters { get; private set; }
        public Vec2 ScaleMeters { get; private set; }
        public double RotationDegrees { get; private set; }
        public bool MirrorHorizontal { get; private set; }
        public IReadOnlyList<RegistrationLandmark> Landmarks { get { return _landmarks; } }
        public Vec2 MapReferenceUvToGround(Vec2 referenceUv) { return ReferenceUvToGround.TransformPoint(referenceUv); }
    }

    [Serializable]
    public sealed class LucidaSettings
    {
        public LucidaSettings(bool restrainedContours) { RestrainedContours = restrainedContours; }
        public bool RestrainedContours { get; private set; }
    }

    [Serializable]
    public sealed class ObscuraSettings
    {
        public ObscuraSettings(int gridColumns, int gridRows, bool horizon, bool centerAxis, bool vanishingGuides)
        {
            if (gridColumns < 0 || gridRows < 0) throw new ArgumentOutOfRangeException("Grid counts cannot be negative.");
            GridColumns = gridColumns;
            GridRows = gridRows;
            Horizon = horizon;
            CenterAxis = centerAxis;
            VanishingGuides = vanishingGuides;
        }
        public int GridColumns { get; private set; }
        public int GridRows { get; private set; }
        public bool Horizon { get; private set; }
        public bool CenterAxis { get; private set; }
        public bool VanishingGuides { get; private set; }
    }

    [Serializable]
    public sealed class ClaudeGlassSettings
    {
        public ClaudeGlassSettings(int valueSteps, bool monochrome, bool mirror, double detailReduction, double tonalCompression, double temperatureModeration)
        {
            Numeric.RequireFinite(temperatureModeration, "temperatureModeration");
            if (valueSteps != 3 && valueSteps != 5 && valueSteps != 7) throw new ArgumentOutOfRangeException("valueSteps", "Claude Glass supports 3, 5, or 7 value steps.");
            ValueSteps = valueSteps;
            Monochrome = monochrome;
            Mirror = mirror;
            DetailReduction = Numeric.Clamp01(detailReduction);
            TonalCompression = Numeric.Clamp01(tonalCompression);
            TemperatureModeration = Math.Max(-1d, Math.Min(1d, temperatureModeration));
        }
        public int ValueSteps { get; private set; }
        public bool Monochrome { get; private set; }
        public bool Mirror { get; private set; }
        public double DetailReduction { get; private set; }
        public double TonalCompression { get; private set; }
        public double TemperatureModeration { get; private set; }
    }

    [Serializable]
    public sealed class OpticalLayerState
    {
        public OpticalLayerState(
            string layerId,
            OpticalMode mode,
            bool enabled,
            double opacity,
            int order,
            bool locked,
            LucidaSettings lucida,
            ObscuraSettings obscura,
            ClaudeGlassSettings claude)
        {
            if (string.IsNullOrWhiteSpace(layerId)) throw new ArgumentException("A layer id is required.", "layerId");
            LayerId = layerId;
            Mode = mode;
            Enabled = enabled;
            Opacity = Numeric.Clamp01(opacity);
            Order = order;
            Locked = locked;
            Lucida = lucida;
            Obscura = obscura;
            Claude = claude;
        }

        public string LayerId { get; private set; }
        public OpticalMode Mode { get; private set; }
        public bool Enabled { get; private set; }
        public double Opacity { get; private set; }
        public int Order { get; private set; }
        public bool Locked { get; private set; }
        public LucidaSettings Lucida { get; private set; }
        public ObscuraSettings Obscura { get; private set; }
        public ClaudeGlassSettings Claude { get; private set; }

        public OpticalLayerState WithVisibility(bool enabled, double opacity)
        {
            return new OpticalLayerState(LayerId, Mode, enabled, opacity, Order, Locked, Lucida, Obscura, Claude);
        }

        public static OpticalLayerState LucidaDefault()
        {
            return new OpticalLayerState("lucida", OpticalMode.CameraLucida, false, 0.28d, 0, false, new LucidaSettings(false), null, null);
        }
        public static OpticalLayerState ObscuraDefault()
        {
            return new OpticalLayerState("obscura", OpticalMode.CameraObscura, false, 0.55d, 1, false, null, new ObscuraSettings(3, 3, true, true, false), null);
        }
        public static OpticalLayerState ClaudeDefault()
        {
            return new OpticalLayerState("claude", OpticalMode.ClaudeGlass, false, 0.45d, 2, false, null, null, new ClaudeGlassSettings(5, false, false, 0.25d, 0.2d, 0d));
        }
    }

    [Serializable]
    public sealed class StudyNote
    {
        public StudyNote(string id, string text, DateTimeOffset createdUtc)
        {
            Id = id ?? string.Empty;
            Text = text ?? string.Empty;
            CreatedUtc = createdUtc;
        }
        public string Id { get; private set; }
        public string Text { get; private set; }
        public DateTimeOffset CreatedUtc { get; private set; }
    }

    [Serializable]
    public sealed class GuideObservation
    {
        public GuideObservation(string id, string promptSummary, string observation, bool localFallback, DateTimeOffset createdUtc)
        {
            Id = id ?? string.Empty;
            PromptSummary = promptSummary ?? string.Empty;
            Observation = observation ?? string.Empty;
            LocalFallback = localFallback;
            CreatedUtc = createdUtc;
        }
        public string Id { get; private set; }
        public string PromptSummary { get; private set; }
        public string Observation { get; private set; }
        public bool LocalFallback { get; private set; }
        public DateTimeOffset CreatedUtc { get; private set; }
    }

    [Serializable]
    public sealed class StudyState
    {
        private readonly OpticalLayerState[] _layers;
        private readonly StudyNote[] _notes;
        private readonly GuideObservation[] _guideHistory;

        public StudyState(
            string title,
            ReferenceDefinition reference,
            GroundDefinition ground,
            CompositionRegistration registration,
            IEnumerable<OpticalLayerState> layers,
            VeilPreferences veilPreferences,
            MuralPlan mural,
            IEnumerable<StudyNote> notes,
            IEnumerable<GuideObservation> guideHistory)
        {
            Title = title ?? string.Empty;
            Reference = reference;
            Ground = ground;
            Registration = registration;
            _layers = layers == null ? new OpticalLayerState[0] : new List<OpticalLayerState>(layers).ToArray();
            VeilPreferences = veilPreferences ?? new VeilPreferences(0d, 10d, 2d);
            Mural = mural;
            _notes = notes == null ? new StudyNote[0] : new List<StudyNote>(notes).ToArray();
            _guideHistory = guideHistory == null ? new GuideObservation[0] : new List<GuideObservation>(guideHistory).ToArray();
        }

        public string Title { get; private set; }
        public ReferenceDefinition Reference { get; private set; }
        public GroundDefinition Ground { get; private set; }
        public CompositionRegistration Registration { get; private set; }
        public IReadOnlyList<OpticalLayerState> Layers { get { return _layers; } }
        public VeilPreferences VeilPreferences { get; private set; }
        public MuralPlan Mural { get; private set; }
        public IReadOnlyList<StudyNote> Notes { get { return _notes; } }
        public IReadOnlyList<GuideObservation> GuideHistory { get { return _guideHistory; } }

        public StudyState WithLayers(IEnumerable<OpticalLayerState> layers)
        {
            return new StudyState(Title, Reference, Ground, Registration, layers, VeilPreferences, Mural, _notes, _guideHistory);
        }
    }

    [Serializable]
    public sealed class StudyEnvelope
    {
        public const int CurrentSchemaVersion = 1;

        public StudyEnvelope(int schemaVersion, string studyId, long revision, DateTimeOffset createdUtc, DateTimeOffset updatedUtc, StudyState study)
        {
            if (schemaVersion <= 0) throw new ArgumentOutOfRangeException("schemaVersion");
            if (string.IsNullOrWhiteSpace(studyId)) throw new ArgumentException("A Study id is required.", "studyId");
            if (revision < 0) throw new ArgumentOutOfRangeException("revision");
            SchemaVersion = schemaVersion;
            StudyId = studyId;
            Revision = revision;
            CreatedUtc = createdUtc;
            UpdatedUtc = updatedUtc;
            Study = study ?? throw new ArgumentNullException("study");
        }

        public int SchemaVersion { get; private set; }
        public string StudyId { get; private set; }
        public long Revision { get; private set; }
        public DateTimeOffset CreatedUtc { get; private set; }
        public DateTimeOffset UpdatedUtc { get; private set; }
        public StudyState Study { get; private set; }

        public StudyEnvelope NextRevision(StudyState study, DateTimeOffset updatedUtc)
        {
            if (updatedUtc < UpdatedUtc) throw new ArgumentException("Updated time cannot move backwards.", "updatedUtc");
            return new StudyEnvelope(SchemaVersion, StudyId, Revision + 1L, CreatedUtc, updatedUtc, study ?? Study);
        }

        public static StudyEnvelope Create(string title, DateTimeOffset nowUtc)
        {
            var state = new StudyState(
                title,
                null,
                null,
                null,
                new[] { OpticalLayerState.LucidaDefault(), OpticalLayerState.ObscuraDefault(), OpticalLayerState.ClaudeDefault() },
                new VeilPreferences(0d, 10d, 2d),
                null,
                null,
                null);
            return new StudyEnvelope(CurrentSchemaVersion, Guid.NewGuid().ToString("N"), 0L, nowUtc, nowUtc, state);
        }
    }

    [Serializable]
    public sealed class DeviceCalibration
    {
        private readonly Vec3[] _measuredCorners;

        public DeviceCalibration(
            string studyId,
            string instrumentId,
            string trackingSpaceId,
            Pose3 groundToTracking,
            CalibrationState state,
            double confidence,
            DateTimeOffset lastVerifiedUtc,
            Vec3[] measuredCorners)
        {
            StudyId = studyId ?? string.Empty;
            InstrumentId = instrumentId ?? string.Empty;
            TrackingSpaceId = trackingSpaceId ?? string.Empty;
            GroundToTracking = groundToTracking;
            State = state;
            Confidence = Numeric.Clamp01(confidence);
            LastVerifiedUtc = lastVerifiedUtc;
            _measuredCorners = measuredCorners == null ? new Vec3[0] : (Vec3[])measuredCorners.Clone();
        }

        public string StudyId { get; private set; }
        public string InstrumentId { get; private set; }
        public string TrackingSpaceId { get; private set; }
        public Pose3 GroundToTracking { get; private set; }
        public CalibrationState State { get; private set; }
        public double Confidence { get; private set; }
        public DateTimeOffset LastVerifiedUtc { get; private set; }
        public IReadOnlyList<Vec3> MeasuredCorners { get { return _measuredCorners; } }
        public bool IsValidated
        {
            get
            {
                if (State != CalibrationState.Valid || Confidence < 0.7d ||
                    string.IsNullOrWhiteSpace(StudyId) || string.IsNullOrWhiteSpace(InstrumentId) ||
                    string.IsNullOrWhiteSpace(TrackingSpaceId) || !GroundToTracking.IsValid || _measuredCorners.Length != 4)
                    return false;
                return RegistrationMath.TryFitFourCornerGround(_measuredCorners, 0.05d, out _, out _);
            }
        }
    }
}
