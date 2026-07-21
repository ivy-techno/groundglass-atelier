using System;

namespace GroundglassAtelier.Core.Domain.Geometry
{
    public static class Numeric
    {
        public const double Epsilon = 1e-9;

        public static bool IsFinite(double value) { return !double.IsNaN(value) && !double.IsInfinity(value); }

        public static double RequireFinite(double value, string parameterName)
        {
            if (!IsFinite(value)) throw new ArgumentOutOfRangeException(parameterName, "A finite number is required.");
            return value;
        }

        public static double Clamp01(double value)
        {
            RequireFinite(value, "value");
            if (value <= 0d) return 0d;
            if (value >= 1d) return 1d;
            return value;
        }

        public static bool Approximately(double a, double b, double epsilon = 1e-8)
        {
            return Math.Abs(a - b) <= epsilon;
        }
    }

    [Serializable]
    public struct Vec2 : IEquatable<Vec2>
    {
        public readonly double X;
        public readonly double Y;

        public Vec2(double x, double y)
        {
            X = Numeric.RequireFinite(x, "x");
            Y = Numeric.RequireFinite(y, "y");
        }

        public static Vec2 Zero { get { return new Vec2(0d, 0d); } }
        public double Magnitude { get { return Math.Sqrt((X * X) + (Y * Y)); } }
        public static Vec2 operator +(Vec2 a, Vec2 b) { return new Vec2(a.X + b.X, a.Y + b.Y); }
        public static Vec2 operator -(Vec2 a, Vec2 b) { return new Vec2(a.X - b.X, a.Y - b.Y); }
        public static Vec2 operator *(Vec2 value, double scalar) { return new Vec2(value.X * scalar, value.Y * scalar); }
        public static Vec2 operator /(Vec2 value, double scalar)
        {
            if (Math.Abs(scalar) < Numeric.Epsilon) throw new DivideByZeroException();
            return new Vec2(value.X / scalar, value.Y / scalar);
        }

        public static double Dot(Vec2 a, Vec2 b) { return (a.X * b.X) + (a.Y * b.Y); }
        public static Vec2 Lerp(Vec2 a, Vec2 b, double t) { return a + ((b - a) * Numeric.Clamp01(t)); }
        public bool Equals(Vec2 other) { return X.Equals(other.X) && Y.Equals(other.Y); }
        public override bool Equals(object obj) { return obj is Vec2 && Equals((Vec2)obj); }
        public override int GetHashCode() { unchecked { return (X.GetHashCode() * 397) ^ Y.GetHashCode(); } }
        public override string ToString() { return string.Format("({0:0.###}, {1:0.###})", X, Y); }
    }

    [Serializable]
    public struct Vec3 : IEquatable<Vec3>
    {
        public readonly double X;
        public readonly double Y;
        public readonly double Z;

        public Vec3(double x, double y, double z)
        {
            X = Numeric.RequireFinite(x, "x");
            Y = Numeric.RequireFinite(y, "y");
            Z = Numeric.RequireFinite(z, "z");
        }

        public static Vec3 Zero { get { return new Vec3(0d, 0d, 0d); } }
        public double Magnitude { get { return Math.Sqrt((X * X) + (Y * Y) + (Z * Z)); } }
        public Vec3 Normalized
        {
            get
            {
                var length = Magnitude;
                return length < Numeric.Epsilon ? Zero : this / length;
            }
        }

        public static Vec3 operator +(Vec3 a, Vec3 b) { return new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z); }
        public static Vec3 operator -(Vec3 a, Vec3 b) { return new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z); }
        public static Vec3 operator -(Vec3 value) { return new Vec3(-value.X, -value.Y, -value.Z); }
        public static Vec3 operator *(Vec3 value, double scalar) { return new Vec3(value.X * scalar, value.Y * scalar, value.Z * scalar); }
        public static Vec3 operator /(Vec3 value, double scalar)
        {
            if (Math.Abs(scalar) < Numeric.Epsilon) throw new DivideByZeroException();
            return new Vec3(value.X / scalar, value.Y / scalar, value.Z / scalar);
        }

        public static double Dot(Vec3 a, Vec3 b) { return (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z); }
        public static Vec3 Cross(Vec3 a, Vec3 b)
        {
            return new Vec3(
                (a.Y * b.Z) - (a.Z * b.Y),
                (a.Z * b.X) - (a.X * b.Z),
                (a.X * b.Y) - (a.Y * b.X));
        }

        public bool Equals(Vec3 other) { return X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z); }
        public override bool Equals(object obj) { return obj is Vec3 && Equals((Vec3)obj); }
        public override int GetHashCode()
        {
            unchecked { return (((X.GetHashCode() * 397) ^ Y.GetHashCode()) * 397) ^ Z.GetHashCode(); }
        }
        public override string ToString() { return string.Format("({0:0.###}, {1:0.###}, {2:0.###})", X, Y, Z); }
    }

    [Serializable]
    public struct Quat : IEquatable<Quat>
    {
        public readonly double X;
        public readonly double Y;
        public readonly double Z;
        public readonly double W;

        public Quat(double x, double y, double z, double w, bool normalize = true)
        {
            Numeric.RequireFinite(x, "x"); Numeric.RequireFinite(y, "y");
            Numeric.RequireFinite(z, "z"); Numeric.RequireFinite(w, "w");
            if (normalize)
            {
                var length = Math.Sqrt((x * x) + (y * y) + (z * z) + (w * w));
                if (length < Numeric.Epsilon) throw new ArgumentException("A quaternion cannot have zero length.");
                X = x / length;
                Y = y / length;
                Z = z / length;
                W = w / length;
            }
            else
            {
                X = x;
                Y = y;
                Z = z;
                W = w;
            }
        }

        public static Quat Identity { get { return new Quat(0d, 0d, 0d, 1d, false); } }
        public Quat Conjugate { get { return new Quat(-X, -Y, -Z, W, false); } }
        public double SqrMagnitude { get { return (X*X) + (Y*Y) + (Z*Z) + (W*W); } }
        public bool IsValidRotation { get { return Numeric.IsFinite(SqrMagnitude) && Math.Abs(SqrMagnitude - 1d) <= 1e-6; } }

        public static Quat FromAxisAngle(Vec3 axis, double radians)
        {
            var normalized = axis.Normalized;
            if (normalized.Magnitude < Numeric.Epsilon) return Identity;
            var half = radians * 0.5d;
            var sine = Math.Sin(half);
            return new Quat(normalized.X * sine, normalized.Y * sine, normalized.Z * sine, Math.Cos(half));
        }

        public static Quat FromBasis(Vec3 xAxis, Vec3 yAxis, Vec3 zAxis)
        {
            var x = xAxis.Normalized;
            var y = yAxis.Normalized;
            var z = zAxis.Normalized;
            if (x.Magnitude < Numeric.Epsilon || y.Magnitude < Numeric.Epsilon || z.Magnitude < Numeric.Epsilon)
                throw new ArgumentException("Basis axes cannot be zero.");

            var m00 = x.X; var m01 = y.X; var m02 = z.X;
            var m10 = x.Y; var m11 = y.Y; var m12 = z.Y;
            var m20 = x.Z; var m21 = y.Z; var m22 = z.Z;
            var trace = m00 + m11 + m22;
            double qx, qy, qz, qw;
            if (trace > 0d)
            {
                var s = Math.Sqrt(trace + 1d) * 2d;
                qw = 0.25d * s;
                qx = (m21 - m12) / s;
                qy = (m02 - m20) / s;
                qz = (m10 - m01) / s;
            }
            else if (m00 > m11 && m00 > m22)
            {
                var s = Math.Sqrt(1d + m00 - m11 - m22) * 2d;
                qw = (m21 - m12) / s;
                qx = 0.25d * s;
                qy = (m01 + m10) / s;
                qz = (m02 + m20) / s;
            }
            else if (m11 > m22)
            {
                var s = Math.Sqrt(1d + m11 - m00 - m22) * 2d;
                qw = (m02 - m20) / s;
                qx = (m01 + m10) / s;
                qy = 0.25d * s;
                qz = (m12 + m21) / s;
            }
            else
            {
                var s = Math.Sqrt(1d + m22 - m00 - m11) * 2d;
                qw = (m10 - m01) / s;
                qx = (m02 + m20) / s;
                qy = (m12 + m21) / s;
                qz = 0.25d * s;
            }
            return new Quat(qx, qy, qz, qw);
        }

        public static Quat operator *(Quat a, Quat b)
        {
            return new Quat(
                (a.W * b.X) + (a.X * b.W) + (a.Y * b.Z) - (a.Z * b.Y),
                (a.W * b.Y) - (a.X * b.Z) + (a.Y * b.W) + (a.Z * b.X),
                (a.W * b.Z) + (a.X * b.Y) - (a.Y * b.X) + (a.Z * b.W),
                (a.W * b.W) - (a.X * b.X) - (a.Y * b.Y) - (a.Z * b.Z),
                false);
        }

        public Vec3 Rotate(Vec3 point)
        {
            var vector = new Quat(point.X, point.Y, point.Z, 0d, false);
            var rotated = this * vector * Conjugate;
            return new Vec3(rotated.X, rotated.Y, rotated.Z);
        }

        public bool Equals(Quat other)
        {
            return X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z) && W.Equals(other.W);
        }
        public override bool Equals(object obj) { return obj is Quat && Equals((Quat)obj); }
        public override int GetHashCode()
        {
            unchecked { return (((((X.GetHashCode() * 397) ^ Y.GetHashCode()) * 397) ^ Z.GetHashCode()) * 397) ^ W.GetHashCode(); }
        }
    }

    [Serializable]
    public struct Pose3 : IEquatable<Pose3>
    {
        public readonly Vec3 Position;
        public readonly Quat Rotation;

        public Pose3(Vec3 position, Quat rotation)
        {
            Position = position;
            Rotation = rotation;
        }

        public static Pose3 Identity { get { return new Pose3(Vec3.Zero, Quat.Identity); } }
        public bool IsValid { get { return Rotation.IsValidRotation; } }
        public Vec3 TransformPoint(Vec3 point) { return Position + Rotation.Rotate(point); }
        public Vec3 InverseTransformPoint(Vec3 point) { return Rotation.Conjugate.Rotate(point - Position); }
        public Pose3 Inverse { get { return new Pose3(Rotation.Conjugate.Rotate(-Position), Rotation.Conjugate); } }

        public static Pose3 Compose(Pose3 parent, Pose3 child)
        {
            return new Pose3(parent.TransformPoint(child.Position), parent.Rotation * child.Rotation);
        }

        public bool Equals(Pose3 other) { return Position.Equals(other.Position) && Rotation.Equals(other.Rotation); }
        public override bool Equals(object obj) { return obj is Pose3 && Equals((Pose3)obj); }
        public override int GetHashCode() { unchecked { return (Position.GetHashCode() * 397) ^ Rotation.GetHashCode(); } }
    }

    [Serializable]
    public struct Rect2 : IEquatable<Rect2>
    {
        public readonly double X;
        public readonly double Y;
        public readonly double Width;
        public readonly double Height;

        public Rect2(double x, double y, double width, double height)
        {
            Numeric.RequireFinite(x, "x"); Numeric.RequireFinite(y, "y");
            Numeric.RequireFinite(width, "width"); Numeric.RequireFinite(height, "height");
            if (width < 0d || height < 0d) throw new ArgumentOutOfRangeException("Rectangle dimensions cannot be negative.");
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public Vec2 Min { get { return new Vec2(X, Y); } }
        public Vec2 Max { get { return new Vec2(X + Width, Y + Height); } }
        public Vec2 Center { get { return new Vec2(X + (Width * 0.5d), Y + (Height * 0.5d)); } }
        public bool Contains(Vec2 point)
        {
            return point.X >= X && point.X <= X + Width && point.Y >= Y && point.Y <= Y + Height;
        }
        public bool Equals(Rect2 other)
        {
            return X.Equals(other.X) && Y.Equals(other.Y) && Width.Equals(other.Width) && Height.Equals(other.Height);
        }
        public override bool Equals(object obj) { return obj is Rect2 && Equals((Rect2)obj); }
        public override int GetHashCode()
        {
            unchecked { return (((((X.GetHashCode() * 397) ^ Y.GetHashCode()) * 397) ^ Width.GetHashCode()) * 397) ^ Height.GetHashCode(); }
        }
    }

    [Serializable]
    public struct Matrix3x3 : IEquatable<Matrix3x3>
    {
        public readonly double M00; public readonly double M01; public readonly double M02;
        public readonly double M10; public readonly double M11; public readonly double M12;
        public readonly double M20; public readonly double M21; public readonly double M22;

        public Matrix3x3(
            double m00, double m01, double m02,
            double m10, double m11, double m12,
            double m20, double m21, double m22)
        {
            Numeric.RequireFinite(m00,"m00"); Numeric.RequireFinite(m01,"m01"); Numeric.RequireFinite(m02,"m02");
            Numeric.RequireFinite(m10,"m10"); Numeric.RequireFinite(m11,"m11"); Numeric.RequireFinite(m12,"m12");
            Numeric.RequireFinite(m20,"m20"); Numeric.RequireFinite(m21,"m21"); Numeric.RequireFinite(m22,"m22");
            M00 = m00; M01 = m01; M02 = m02;
            M10 = m10; M11 = m11; M12 = m12;
            M20 = m20; M21 = m21; M22 = m22;
        }

        public static Matrix3x3 Identity
        {
            get { return new Matrix3x3(1d, 0d, 0d, 0d, 1d, 0d, 0d, 0d, 1d); }
        }

        public Vec2 TransformPoint(Vec2 point)
        {
            var w = (M20 * point.X) + (M21 * point.Y) + M22;
            if (Math.Abs(w) < Numeric.Epsilon) throw new InvalidOperationException("The projective transform maps the point to infinity.");
            return new Vec2(
                ((M00 * point.X) + (M01 * point.Y) + M02) / w,
                ((M10 * point.X) + (M11 * point.Y) + M12) / w);
        }

        public static Matrix3x3 operator *(Matrix3x3 a, Matrix3x3 b)
        {
            return new Matrix3x3(
                (a.M00*b.M00)+(a.M01*b.M10)+(a.M02*b.M20), (a.M00*b.M01)+(a.M01*b.M11)+(a.M02*b.M21), (a.M00*b.M02)+(a.M01*b.M12)+(a.M02*b.M22),
                (a.M10*b.M00)+(a.M11*b.M10)+(a.M12*b.M20), (a.M10*b.M01)+(a.M11*b.M11)+(a.M12*b.M21), (a.M10*b.M02)+(a.M11*b.M12)+(a.M12*b.M22),
                (a.M20*b.M00)+(a.M21*b.M10)+(a.M22*b.M20), (a.M20*b.M01)+(a.M21*b.M11)+(a.M22*b.M21), (a.M20*b.M02)+(a.M21*b.M12)+(a.M22*b.M22));
        }

        public bool TryInverse(out Matrix3x3 inverse)
        {
            var c00 = (M11*M22) - (M12*M21);
            var c01 = -((M10*M22) - (M12*M20));
            var c02 = (M10*M21) - (M11*M20);
            var c10 = -((M01*M22) - (M02*M21));
            var c11 = (M00*M22) - (M02*M20);
            var c12 = -((M00*M21) - (M01*M20));
            var c20 = (M01*M12) - (M02*M11);
            var c21 = -((M00*M12) - (M02*M10));
            var c22 = (M00*M11) - (M01*M10);
            var determinant = (M00*c00) + (M01*c01) + (M02*c02);
            if (Math.Abs(determinant) < Numeric.Epsilon)
            {
                inverse = Identity;
                return false;
            }
            var inv = 1d / determinant;
            inverse = new Matrix3x3(
                c00*inv, c10*inv, c20*inv,
                c01*inv, c11*inv, c21*inv,
                c02*inv, c12*inv, c22*inv);
            return true;
        }

        public bool Equals(Matrix3x3 other)
        {
            return M00.Equals(other.M00) && M01.Equals(other.M01) && M02.Equals(other.M02) &&
                   M10.Equals(other.M10) && M11.Equals(other.M11) && M12.Equals(other.M12) &&
                   M20.Equals(other.M20) && M21.Equals(other.M21) && M22.Equals(other.M22);
        }
        public override bool Equals(object obj) { return obj is Matrix3x3 && Equals((Matrix3x3)obj); }
        public override int GetHashCode() { unchecked { return (M00.GetHashCode() * 397) ^ M11.GetHashCode() ^ M22.GetHashCode(); } }
    }
}
