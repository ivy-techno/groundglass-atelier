using System;
using System.IO;
using System.Text;
using GroundglassAtelier.Core.Domain.Studies;
using GroundglassAtelier.Ports.Persistence;

namespace GroundglassAtelier.Adapters.Persistence
{
    public sealed class AtomicStudyFileRepository : IStudyRepository
    {
        private readonly string _root;
        private readonly IStudyJsonCodec _codec;

        public AtomicStudyFileRepository(string rootDirectory, IStudyJsonCodec codec)
        {
            if (string.IsNullOrWhiteSpace(rootDirectory)) throw new ArgumentException("A storage directory is required.", "rootDirectory");
            _root = Path.GetFullPath(rootDirectory);
            _codec = codec ?? throw new ArgumentNullException("codec");
            Directory.CreateDirectory(_root);
        }

        public void Save(StudyEnvelope study)
        {
            if (study == null) throw new ArgumentNullException("study");
            if (study.SchemaVersion != StudyEnvelope.CurrentSchemaVersion)
                throw new InvalidOperationException("Only the current Study schema can be saved.");
            AtomicFile.WriteUtf8(PathFor(study.StudyId), _codec.Serialize(study));
        }

        public StudyEnvelope Load(string studyId)
        {
            var path = PathFor(studyId);
            if (!File.Exists(path)) return null;
            return _codec.Deserialize(File.ReadAllText(path, Encoding.UTF8));
        }

        public bool Exists(string studyId) { return File.Exists(PathFor(studyId)); }

        public bool Delete(string studyId)
        {
            var path = PathFor(studyId);
            if (!File.Exists(path)) return false;
            File.Delete(path);
            return true;
        }

        private string PathFor(string studyId)
        {
            return SafePath.Build(_root, studyId, ".study.json");
        }
    }

    public sealed class AtomicCalibrationFileRepository : ICalibrationRepository
    {
        private readonly string _root;
        private readonly ICalibrationJsonCodec _codec;

        public AtomicCalibrationFileRepository(string rootDirectory, ICalibrationJsonCodec codec)
        {
            if (string.IsNullOrWhiteSpace(rootDirectory)) throw new ArgumentException("A storage directory is required.", "rootDirectory");
            _root = Path.GetFullPath(rootDirectory);
            _codec = codec ?? throw new ArgumentNullException("codec");
            Directory.CreateDirectory(_root);
        }

        public void Save(DeviceCalibration calibration)
        {
            if (calibration == null) throw new ArgumentNullException("calibration");
            AtomicFile.WriteUtf8(PathFor(calibration.StudyId, calibration.InstrumentId), _codec.Serialize(calibration));
        }

        public DeviceCalibration Load(string studyId, string instrumentId)
        {
            var path = PathFor(studyId, instrumentId);
            return File.Exists(path) ? _codec.Deserialize(File.ReadAllText(path, Encoding.UTF8)) : null;
        }

        public bool Delete(string studyId, string instrumentId)
        {
            var path = PathFor(studyId, instrumentId);
            if (!File.Exists(path)) return false;
            File.Delete(path);
            return true;
        }

        private string PathFor(string studyId, string instrumentId)
        {
            return SafePath.Build(_root, studyId + "--" + instrumentId, ".calibration.json");
        }
    }

    internal static class SafePath
    {
        public static string Build(string root, string id, string suffix)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("A storage id is required.", "id");
            for (var i = 0; i < id.Length; i++)
            {
                var c = id[i];
                if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_'))
                    throw new ArgumentException("Storage ids may contain only letters, digits, '-' and '_'.", "id");
            }
            var path = Path.GetFullPath(Path.Combine(root, id + suffix));
            var prefix = root.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
                ? root
                : root + Path.DirectorySeparatorChar;
            if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The storage path escaped its configured root.");
            return path;
        }
    }

    internal static class AtomicFile
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        public static void WriteUtf8(string destination, string content)
        {
            var temporary = destination + ".tmp";
            var backup = destination + ".bak";
            try
            {
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, Utf8NoBom))
                {
                    writer.Write(content ?? string.Empty);
                    writer.Flush();
                    stream.Flush(true);
                }

                if (!File.Exists(destination))
                {
                    File.Move(temporary, destination);
                    return;
                }

                try
                {
                    File.Replace(temporary, destination, backup, true);
                    if (File.Exists(backup)) File.Delete(backup);
                }
                catch (PlatformNotSupportedException)
                {
                    PortableReplace(temporary, destination, backup);
                }
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
            }
        }

        private static void PortableReplace(string temporary, string destination, string backup)
        {
            if (File.Exists(backup)) File.Delete(backup);
            File.Move(destination, backup);
            try
            {
                File.Move(temporary, destination);
                File.Delete(backup);
            }
            catch
            {
                if (File.Exists(destination)) File.Delete(destination);
                if (File.Exists(backup)) File.Move(backup, destination);
                throw;
            }
        }
    }
}
