using GroundglassAtelier.Core.Domain.Geometry;
using UnityEngine;

namespace GroundglassAtelier.Adapters.Quest
{
    internal static class UnityGeometryConversions
    {
        public static Vec3 ToDomain(Vector3 value)
        {
            return new Vec3(value.x, value.y, value.z);
        }

        public static Quat ToDomain(Quaternion value)
        {
            return new Quat(value.x, value.y, value.z, value.w);
        }

        public static Pose3 ToDomain(Pose value)
        {
            return new Pose3(ToDomain(value.position), ToDomain(value.rotation));
        }

        public static Vector3 ToUnity(Vec3 value)
        {
            return new Vector3((float)value.X, (float)value.Y, (float)value.Z);
        }

        public static Quaternion ToUnity(Quat value)
        {
            return new Quaternion((float)value.X, (float)value.Y, (float)value.Z, (float)value.W);
        }
    }
}
