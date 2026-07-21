using GroundglassAtelier.Core.Domain.Studies;

namespace GroundglassAtelier.Ports.Persistence
{
    public interface IStudyJsonCodec
    {
        string Serialize(StudyEnvelope study);
        StudyEnvelope Deserialize(string json);
    }

    public interface IStudyRepository
    {
        void Save(StudyEnvelope study);
        StudyEnvelope Load(string studyId);
        bool Exists(string studyId);
        bool Delete(string studyId);
    }

    public interface ICalibrationJsonCodec
    {
        string Serialize(DeviceCalibration calibration);
        DeviceCalibration Deserialize(string json);
    }

    public interface ICalibrationRepository
    {
        void Save(DeviceCalibration calibration);
        DeviceCalibration Load(string studyId, string instrumentId);
        bool Delete(string studyId, string instrumentId);
    }
}
