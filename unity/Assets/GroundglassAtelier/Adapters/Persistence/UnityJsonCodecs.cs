using System;
using System.Collections.Generic;
using System.Globalization;
using GroundglassAtelier.Core.Domain.Geometry;
using GroundglassAtelier.Core.Domain.Murals;
using GroundglassAtelier.Core.Domain.Studies;
using GroundglassAtelier.Core.Domain.Veil;
using GroundglassAtelier.Ports.Persistence;
using UnityEngine;

namespace GroundglassAtelier.Adapters.Persistence
{
    public sealed class StudyPersistenceException : Exception
    {
        public StudyPersistenceException(string message) : base(message) { }
        public StudyPersistenceException(string message, Exception inner) : base(message, inner) { }
    }

    public sealed class UnityJsonStudyCodec : IStudyJsonCodec
    {
        public string Serialize(StudyEnvelope study)
        {
            if (study == null) throw new ArgumentNullException("study");
            return JsonUtility.ToJson(DtoMapper.ToDto(study), true);
        }

        public StudyEnvelope Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new StudyPersistenceException("Study JSON is empty.");
            try
            {
                var dto = JsonUtility.FromJson<StudyEnvelopeDto>(json);
                if (dto == null || dto.study == null) throw new StudyPersistenceException("Study JSON has no payload.");
                if (dto.schemaVersion != StudyEnvelope.CurrentSchemaVersion)
                    throw new StudyPersistenceException("Unsupported Study schema version " + dto.schemaVersion + ".");
                return DtoMapper.FromDto(dto);
            }
            catch (StudyPersistenceException) { throw; }
            catch (Exception exception)
            {
                throw new StudyPersistenceException("Study JSON could not be read.", exception);
            }
        }
    }

    public sealed class UnityJsonCalibrationCodec : ICalibrationJsonCodec
    {
        public string Serialize(DeviceCalibration calibration)
        {
            if (calibration == null) throw new ArgumentNullException("calibration");
            return JsonUtility.ToJson(DtoMapper.ToDto(calibration), true);
        }

        public DeviceCalibration Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new StudyPersistenceException("Calibration JSON is empty.");
            try
            {
                var dto = JsonUtility.FromJson<CalibrationDto>(json);
                if (dto == null || dto.schemaVersion != 1) throw new StudyPersistenceException("Unsupported calibration schema.");
                return DtoMapper.FromDto(dto);
            }
            catch (StudyPersistenceException) { throw; }
            catch (Exception exception)
            {
                throw new StudyPersistenceException("Calibration JSON could not be read.", exception);
            }
        }
    }

    internal static class DtoMapper
    {
        public static StudyEnvelopeDto ToDto(StudyEnvelope source)
        {
            return new StudyEnvelopeDto
            {
                schemaVersion = source.SchemaVersion,
                studyId = source.StudyId,
                revision = source.Revision,
                createdUtc = Time(source.CreatedUtc),
                updatedUtc = Time(source.UpdatedUtc),
                study = ToDto(source.Study)
            };
        }

        public static StudyEnvelope FromDto(StudyEnvelopeDto source)
        {
            return new StudyEnvelope(
                source.schemaVersion,
                source.studyId,
                source.revision,
                ParseTime(source.createdUtc),
                ParseTime(source.updatedUtc),
                FromDto(source.study));
        }

        public static CalibrationDto ToDto(DeviceCalibration source)
        {
            var corners = new Vec3Dto[source.MeasuredCorners.Count];
            for (var i = 0; i < corners.Length; i++) corners[i] = ToDto(source.MeasuredCorners[i]);
            return new CalibrationDto
            {
                schemaVersion = 1,
                studyId = source.StudyId,
                instrumentId = source.InstrumentId,
                trackingSpaceId = source.TrackingSpaceId,
                groundToTracking = ToDto(source.GroundToTracking),
                state = (int)source.State,
                confidence = source.Confidence,
                lastVerifiedUtc = Time(source.LastVerifiedUtc),
                measuredCorners = corners
            };
        }

        public static DeviceCalibration FromDto(CalibrationDto source)
        {
            var dtoCorners = source.measuredCorners ?? new Vec3Dto[0];
            var corners = new Vec3[dtoCorners.Length];
            for (var i = 0; i < corners.Length; i++) corners[i] = FromDto(dtoCorners[i]);
            return new DeviceCalibration(
                source.studyId,
                source.instrumentId,
                source.trackingSpaceId,
                FromDto(source.groundToTracking),
                EnumValue<CalibrationState>(source.state, "calibration state"),
                source.confidence,
                ParseTime(source.lastVerifiedUtc),
                corners);
        }

        private static StudyDto ToDto(StudyState source)
        {
            var layers = new LayerDto[source.Layers.Count];
            for (var i = 0; i < layers.Length; i++) layers[i] = ToDto(source.Layers[i]);
            var notes = new NoteDto[source.Notes.Count];
            for (var i = 0; i < notes.Length; i++) notes[i] = ToDto(source.Notes[i]);
            var guide = new GuideDto[source.GuideHistory.Count];
            for (var i = 0; i < guide.Length; i++) guide[i] = ToDto(source.GuideHistory[i]);
            return new StudyDto
            {
                title = source.Title,
                reference = source.Reference == null ? null : ToDto(source.Reference),
                ground = source.Ground == null ? null : ToDto(source.Ground),
                registration = source.Registration == null ? null : ToDto(source.Registration),
                layers = layers,
                veil = ToDto(source.VeilPreferences),
                mural = source.Mural == null ? null : ToDto(source.Mural),
                notes = notes,
                guideHistory = guide
            };
        }

        private static StudyState FromDto(StudyDto source)
        {
            var layerDtos = source.layers ?? new LayerDto[0];
            var layers = new OpticalLayerState[layerDtos.Length];
            for (var i = 0; i < layers.Length; i++) layers[i] = FromDto(layerDtos[i]);
            var noteDtos = source.notes ?? new NoteDto[0];
            var notes = new StudyNote[noteDtos.Length];
            for (var i = 0; i < notes.Length; i++) notes[i] = FromDto(noteDtos[i]);
            var guideDtos = source.guideHistory ?? new GuideDto[0];
            var guide = new GuideObservation[guideDtos.Length];
            for (var i = 0; i < guide.Length; i++) guide[i] = FromDto(guideDtos[i]);
            return new StudyState(
                source.title,
                source.reference == null ? null : FromDto(source.reference),
                source.ground == null ? null : FromDto(source.ground),
                source.registration == null ? null : FromDto(source.registration),
                layers,
                source.veil == null ? new VeilPreferences(0d, 10d, 2d) : FromDto(source.veil),
                source.mural == null ? null : FromDto(source.mural),
                notes,
                guide);
        }

        private static ReferenceDto ToDto(ReferenceDefinition source)
        {
            return new ReferenceDto
            {
                assetId=source.AssetId, contentHash=source.ContentHash, sourceKind=(int)source.SourceKind,
                pixelWidth=source.PixelWidth, pixelHeight=source.PixelHeight, crop=ToDto(source.Crop),
                horizonY=source.HorizonY, fieldOfViewDegrees=source.FieldOfViewDegrees,
                rightsClearedForDemo=source.RightsClearedForDemo
            };
        }

        private static ReferenceDefinition FromDto(ReferenceDto source)
        {
            return new ReferenceDefinition(source.assetId, source.contentHash,
                EnumValue<ReferenceSourceKind>(source.sourceKind, "reference source"),
                source.pixelWidth, source.pixelHeight, FromDto(source.crop), source.horizonY,
                source.fieldOfViewDegrees, source.rightsClearedForDemo);
        }

        private static GroundDto ToDto(GroundDefinition source)
        {
            return new GroundDto { kind=(int)source.Kind, label=source.Label, widthMeters=source.WidthMeters, heightMeters=source.HeightMeters };
        }

        private static GroundDefinition FromDto(GroundDto source)
        {
            return new GroundDefinition(EnumValue<GroundKind>(source.kind, "ground kind"), source.label, source.widthMeters, source.heightMeters);
        }

        private static RegistrationDto ToDto(CompositionRegistration source)
        {
            var landmarks = new LandmarkDto[source.Landmarks.Count];
            for (var i = 0; i < landmarks.Length; i++)
                landmarks[i] = new LandmarkDto { label=source.Landmarks[i].Label, referenceUv=ToDto(source.Landmarks[i].ReferenceUv), groundPoint=ToDto(source.Landmarks[i].GroundPoint) };
            return new RegistrationDto
            {
                crop=ToDto(source.Crop), referenceUvToGround=ToDto(source.ReferenceUvToGround),
                translationMeters=ToDto(source.TranslationMeters), scaleMeters=ToDto(source.ScaleMeters),
                rotationDegrees=source.RotationDegrees, mirrorHorizontal=source.MirrorHorizontal, landmarks=landmarks
            };
        }

        private static CompositionRegistration FromDto(RegistrationDto source)
        {
            var dtos = source.landmarks ?? new LandmarkDto[0];
            var landmarks = new RegistrationLandmark[dtos.Length];
            for (var i = 0; i < landmarks.Length; i++)
                landmarks[i] = new RegistrationLandmark(dtos[i].label, FromDto(dtos[i].referenceUv), FromDto(dtos[i].groundPoint));
            return new CompositionRegistration(FromDto(source.crop), FromDto(source.referenceUvToGround),
                FromDto(source.translationMeters), FromDto(source.scaleMeters), source.rotationDegrees,
                source.mirrorHorizontal, landmarks);
        }

        private static LayerDto ToDto(OpticalLayerState source)
        {
            return new LayerDto
            {
                layerId=source.LayerId, mode=(int)source.Mode, enabled=source.Enabled, opacity=source.Opacity,
                order=source.Order, locked=source.Locked,
                lucida=source.Lucida == null ? new LucidaDto() : new LucidaDto { restrainedContours=source.Lucida.RestrainedContours },
                obscura=source.Obscura == null ? new ObscuraDto() : new ObscuraDto { gridColumns=source.Obscura.GridColumns, gridRows=source.Obscura.GridRows, horizon=source.Obscura.Horizon, centerAxis=source.Obscura.CenterAxis, vanishingGuides=source.Obscura.VanishingGuides },
                claude=source.Claude == null ? new ClaudeDto { valueSteps=5 } : new ClaudeDto { valueSteps=source.Claude.ValueSteps, monochrome=source.Claude.Monochrome, mirror=source.Claude.Mirror, detailReduction=source.Claude.DetailReduction, tonalCompression=source.Claude.TonalCompression, temperatureModeration=source.Claude.TemperatureModeration }
            };
        }

        private static OpticalLayerState FromDto(LayerDto source)
        {
            var mode = EnumValue<OpticalMode>(source.mode, "optical mode");
            LucidaSettings lucida = null;
            ObscuraSettings obscura = null;
            ClaudeGlassSettings claude = null;
            switch (mode)
            {
                case OpticalMode.CameraLucida:
                    var lucidaDto = source.lucida ?? new LucidaDto();
                    lucida = new LucidaSettings(lucidaDto.restrainedContours);
                    break;
                case OpticalMode.CameraObscura:
                    var obscuraDto = source.obscura ?? new ObscuraDto();
                    obscura = new ObscuraSettings(
                        obscuraDto.gridColumns,
                        obscuraDto.gridRows,
                        obscuraDto.horizon,
                        obscuraDto.centerAxis,
                        obscuraDto.vanishingGuides);
                    break;
                case OpticalMode.ClaudeGlass:
                    var claudeDto = source.claude ?? new ClaudeDto();
                    claude = new ClaudeGlassSettings(
                        claudeDto.valueSteps,
                        claudeDto.monochrome,
                        claudeDto.mirror,
                        claudeDto.detailReduction,
                        claudeDto.tonalCompression,
                        claudeDto.temperatureModeration);
                    break;
            }

            return new OpticalLayerState(
                source.layerId, mode, source.enabled,
                source.opacity, source.order, source.locked,
                lucida, obscura, claude);
        }

        private static VeilDto ToDto(VeilPreferences source)
        {
            return new VeilDto { nominatedOpacity=source.NominatedOpacity, fadeDurationSeconds=source.FadeDurationSeconds, pulseDurationSeconds=source.PulseDurationSeconds, revealOpacity=source.RevealOpacity };
        }
        private static VeilPreferences FromDto(VeilDto source)
        {
            return new VeilPreferences(source.nominatedOpacity, source.fadeDurationSeconds, source.pulseDurationSeconds, source.revealOpacity);
        }

        private static MuralDto ToDto(MuralPlan source)
        {
            var marks = new Vec2Dto[source.RegisterMarks.Count];
            for (var i = 0; i < marks.Length; i++) marks[i] = ToDto(source.RegisterMarks[i]);
            return new MuralDto { cartoonAssetId=source.CartoonAssetId, widthMeters=source.WidthMeters, heightMeters=source.HeightMeters, columns=source.Columns, rows=source.Rows, registerMarks=marks };
        }
        private static MuralPlan FromDto(MuralDto source)
        {
            var dtos = source.registerMarks ?? new Vec2Dto[0];
            var marks = new Vec2[dtos.Length];
            for (var i = 0; i < marks.Length; i++) marks[i] = FromDto(dtos[i]);
            return new MuralPlan(source.cartoonAssetId, source.widthMeters, source.heightMeters, source.columns, source.rows, marks);
        }

        private static NoteDto ToDto(StudyNote source) { return new NoteDto { id=source.Id, text=source.Text, createdUtc=Time(source.CreatedUtc) }; }
        private static StudyNote FromDto(NoteDto source) { return new StudyNote(source.id, source.text, ParseTime(source.createdUtc)); }
        private static GuideDto ToDto(GuideObservation source) { return new GuideDto { id=source.Id, promptSummary=source.PromptSummary, observation=source.Observation, localFallback=source.LocalFallback, createdUtc=Time(source.CreatedUtc) }; }
        private static GuideObservation FromDto(GuideDto source) { return new GuideObservation(source.id, source.promptSummary, source.observation, source.localFallback, ParseTime(source.createdUtc)); }

        private static NormalizedRectDto ToDto(NormalizedRect value) { return new NormalizedRectDto { x=value.X, y=value.Y, width=value.Width, height=value.Height }; }
        private static NormalizedRect FromDto(NormalizedRectDto value) { return new NormalizedRect(value.x, value.y, value.width, value.height); }
        private static Vec2Dto ToDto(Vec2 value) { return new Vec2Dto { x=value.X, y=value.Y }; }
        private static Vec2 FromDto(Vec2Dto value) { return new Vec2(value.x, value.y); }
        private static Vec3Dto ToDto(Vec3 value) { return new Vec3Dto { x=value.X, y=value.Y, z=value.Z }; }
        private static Vec3 FromDto(Vec3Dto value) { return new Vec3(value.x, value.y, value.z); }
        private static QuatDto ToDto(Quat value) { return new QuatDto { x=value.X, y=value.Y, z=value.Z, w=value.W }; }
        private static Quat FromDto(QuatDto value) { return new Quat(value.x, value.y, value.z, value.w); }
        private static PoseDto ToDto(Pose3 value) { return new PoseDto { position=ToDto(value.Position), rotation=ToDto(value.Rotation) }; }
        private static Pose3 FromDto(PoseDto value) { return new Pose3(FromDto(value.position), FromDto(value.rotation)); }
        private static MatrixDto ToDto(Matrix3x3 m)
        {
            return new MatrixDto { m00=m.M00,m01=m.M01,m02=m.M02,m10=m.M10,m11=m.M11,m12=m.M12,m20=m.M20,m21=m.M21,m22=m.M22 };
        }
        private static Matrix3x3 FromDto(MatrixDto m)
        {
            return new Matrix3x3(m.m00,m.m01,m.m02,m.m10,m.m11,m.m12,m.m20,m.m21,m.m22);
        }

        private static string Time(DateTimeOffset value) { return value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture); }
        private static DateTimeOffset ParseTime(string value)
        {
            if (!DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed))
                throw new StudyPersistenceException("A persisted timestamp is invalid.");
            return parsed;
        }
        private static T EnumValue<T>(int value, string label) where T : struct
        {
            if (!Enum.IsDefined(typeof(T), value)) throw new StudyPersistenceException("An invalid " + label + " was persisted.");
            return (T)Enum.ToObject(typeof(T), value);
        }
    }

    [Serializable] internal sealed class StudyEnvelopeDto { public int schemaVersion; public string studyId; public long revision; public string createdUtc; public string updatedUtc; public StudyDto study; }
    [Serializable] internal sealed class StudyDto { public string title; public ReferenceDto reference; public GroundDto ground; public RegistrationDto registration; public LayerDto[] layers; public VeilDto veil; public MuralDto mural; public NoteDto[] notes; public GuideDto[] guideHistory; }
    [Serializable] internal sealed class ReferenceDto { public string assetId; public string contentHash; public int sourceKind; public int pixelWidth; public int pixelHeight; public NormalizedRectDto crop; public double horizonY; public double fieldOfViewDegrees; public bool rightsClearedForDemo; }
    [Serializable] internal sealed class GroundDto { public int kind; public string label; public double widthMeters; public double heightMeters; }
    [Serializable] internal sealed class RegistrationDto { public NormalizedRectDto crop; public MatrixDto referenceUvToGround; public Vec2Dto translationMeters; public Vec2Dto scaleMeters; public double rotationDegrees; public bool mirrorHorizontal; public LandmarkDto[] landmarks; }
    [Serializable] internal sealed class LandmarkDto { public string label; public Vec2Dto referenceUv; public Vec2Dto groundPoint; }
    [Serializable] internal sealed class LayerDto { public string layerId; public int mode; public bool enabled; public double opacity; public int order; public bool locked; public LucidaDto lucida; public ObscuraDto obscura; public ClaudeDto claude; }
    [Serializable] internal sealed class LucidaDto { public bool restrainedContours; }
    [Serializable] internal sealed class ObscuraDto { public int gridColumns; public int gridRows; public bool horizon; public bool centerAxis; public bool vanishingGuides; }
    [Serializable] internal sealed class ClaudeDto { public int valueSteps; public bool monochrome; public bool mirror; public double detailReduction; public double tonalCompression; public double temperatureModeration; }
    [Serializable] internal sealed class VeilDto { public double nominatedOpacity; public double fadeDurationSeconds; public double pulseDurationSeconds; public double revealOpacity; }
    [Serializable] internal sealed class MuralDto { public string cartoonAssetId; public double widthMeters; public double heightMeters; public int columns; public int rows; public Vec2Dto[] registerMarks; }
    [Serializable] internal sealed class NoteDto { public string id; public string text; public string createdUtc; }
    [Serializable] internal sealed class GuideDto { public string id; public string promptSummary; public string observation; public bool localFallback; public string createdUtc; }
    [Serializable] internal sealed class CalibrationDto { public int schemaVersion; public string studyId; public string instrumentId; public string trackingSpaceId; public PoseDto groundToTracking; public int state; public double confidence; public string lastVerifiedUtc; public Vec3Dto[] measuredCorners; }
    [Serializable] internal sealed class NormalizedRectDto { public double x; public double y; public double width; public double height; }
    [Serializable] internal sealed class Vec2Dto { public double x; public double y; }
    [Serializable] internal sealed class Vec3Dto { public double x; public double y; public double z; }
    [Serializable] internal sealed class QuatDto { public double x; public double y; public double z; public double w; }
    [Serializable] internal sealed class PoseDto { public Vec3Dto position; public QuatDto rotation; }
    [Serializable] internal sealed class MatrixDto { public double m00; public double m01; public double m02; public double m10; public double m11; public double m12; public double m20; public double m21; public double m22; }
}
