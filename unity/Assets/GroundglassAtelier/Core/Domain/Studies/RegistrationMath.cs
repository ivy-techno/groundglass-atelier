using System;
using GroundglassAtelier.Core.Domain.Geometry;

namespace GroundglassAtelier.Core.Domain.Studies
{
    public sealed class GroundPlaneFitResult
    {
        public GroundPlaneFitResult(Pose3 groundToTracking, Vec3 xAxis, Vec3 yAxis, Vec3 normal, double measuredWidth, double measuredHeight, double maxPlanarityErrorMeters)
        {
            GroundToTracking = groundToTracking;
            XAxis = xAxis;
            YAxis = yAxis;
            Normal = normal;
            MeasuredWidth = measuredWidth;
            MeasuredHeight = measuredHeight;
            MaxPlanarityErrorMeters = maxPlanarityErrorMeters;
        }
        public Pose3 GroundToTracking { get; private set; }
        public Vec3 XAxis { get; private set; }
        public Vec3 YAxis { get; private set; }
        public Vec3 Normal { get; private set; }
        public double MeasuredWidth { get; private set; }
        public double MeasuredHeight { get; private set; }
        public double MaxPlanarityErrorMeters { get; private set; }
    }

    public static class RegistrationMath
    {
        public static Matrix3x3 CreateAffineReferenceToGround(
            NormalizedRect crop,
            Vec2 groundCenter,
            Vec2 sizeMeters,
            double rotationDegrees,
            bool mirrorHorizontal)
        {
            if (sizeMeters.X <= 0d || sizeMeters.Y <= 0d) throw new ArgumentOutOfRangeException("sizeMeters");
            var cropToUnit = new Matrix3x3(
                1d / crop.Width, 0d, -crop.X / crop.Width,
                0d, 1d / crop.Height, -crop.Y / crop.Height,
                0d, 0d, 1d);
            var centerUnit = new Matrix3x3(1d, 0d, -0.5d, 0d, 1d, -0.5d, 0d, 0d, 1d);
            var mirror = mirrorHorizontal ? new Matrix3x3(-1d, 0d, 0d, 0d, 1d, 0d, 0d, 0d, 1d) : Matrix3x3.Identity;
            var scale = new Matrix3x3(sizeMeters.X, 0d, 0d, 0d, sizeMeters.Y, 0d, 0d, 0d, 1d);
            var radians = rotationDegrees * Math.PI / 180d;
            var cosine = Math.Cos(radians);
            var sine = Math.Sin(radians);
            var rotation = new Matrix3x3(cosine, -sine, 0d, sine, cosine, 0d, 0d, 0d, 1d);
            var translate = new Matrix3x3(1d, 0d, groundCenter.X, 0d, 1d, groundCenter.Y, 0d, 0d, 1d);
            return translate * rotation * scale * mirror * centerUnit * cropToUnit;
        }

        public static bool TryCreateFourCornerWarp(Vec2[] source, Vec2[] destination, out Matrix3x3 transform)
        {
            if (source == null || destination == null || source.Length != 4 || destination.Length != 4)
                throw new ArgumentException("Exactly four source and destination points are required.");
            if (!HasPositiveConvexWinding(source) || !HasPositiveConvexWinding(destination))
            {
                transform = Matrix3x3.Identity;
                return false;
            }

            var augmented = new double[8, 9];
            for (var i = 0; i < 4; i++)
            {
                var x = source[i].X;
                var y = source[i].Y;
                var u = destination[i].X;
                var v = destination[i].Y;
                var r = i * 2;
                augmented[r,0] = x; augmented[r,1] = y; augmented[r,2] = 1d;
                augmented[r,3] = 0d; augmented[r,4] = 0d; augmented[r,5] = 0d;
                augmented[r,6] = -u*x; augmented[r,7] = -u*y; augmented[r,8] = u;
                augmented[r+1,0] = 0d; augmented[r+1,1] = 0d; augmented[r+1,2] = 0d;
                augmented[r+1,3] = x; augmented[r+1,4] = y; augmented[r+1,5] = 1d;
                augmented[r+1,6] = -v*x; augmented[r+1,7] = -v*y; augmented[r+1,8] = v;
            }

            if (!TrySolve(augmented, out var h))
            {
                transform = Matrix3x3.Identity;
                return false;
            }
            for (var i = 0; i < h.Length; i++)
            {
                if (!Numeric.IsFinite(h[i]))
                {
                    transform = Matrix3x3.Identity;
                    return false;
                }
            }
            transform = new Matrix3x3(h[0],h[1],h[2], h[3],h[4],h[5], h[6],h[7],1d);
            if (!transform.TryInverse(out _))
            {
                transform = Matrix3x3.Identity;
                return false;
            }
            return true;
        }

        public static Vec3 GroundPointToTracking(Vec2 groundPoint, Pose3 groundToTracking)
        {
            return groundToTracking.TransformPoint(new Vec3(groundPoint.X, groundPoint.Y, 0d));
        }

        public static bool TryFitFourCornerGround(
            Vec3[] corners,
            double maximumPlanarityErrorMeters,
            out GroundPlaneFitResult result,
            out string failureReason)
        {
            if (corners == null || corners.Length != 4) throw new ArgumentException("Exactly four ordered corners are required.", "corners");
            Numeric.RequireFinite(maximumPlanarityErrorMeters, "maximumPlanarityErrorMeters");
            if (maximumPlanarityErrorMeters < 0d) throw new ArgumentOutOfRangeException("maximumPlanarityErrorMeters");

            var bottom = corners[1] - corners[0];
            var top = corners[2] - corners[3];
            var left = corners[3] - corners[0];
            var right = corners[2] - corners[1];
            var width = (bottom.Magnitude + top.Magnitude) * 0.5d;
            var height = (left.Magnitude + right.Magnitude) * 0.5d;
            if (width < 0.02d || height < 0.02d)
                return Fail("Ground edges are too short or repeated.", out result, out failureReason);

            var xAxis = (bottom.Normalized + top.Normalized).Normalized;
            var yCandidate = (left.Normalized + right.Normalized).Normalized;
            var yAxis = (yCandidate - (xAxis * Vec3.Dot(yCandidate, xAxis))).Normalized;
            var normal = Vec3.Cross(xAxis, yAxis).Normalized;
            if (xAxis.Magnitude < Numeric.Epsilon || yAxis.Magnitude < Numeric.Epsilon || normal.Magnitude < Numeric.Epsilon)
                return Fail("Ground corners are collinear or folded.", out result, out failureReason);

            var projected = new Vec2[4];
            var maximumError = 0d;
            for (var i = 0; i < corners.Length; i++)
            {
                var offset = corners[i] - corners[0];
                projected[i] = new Vec2(Vec3.Dot(offset, xAxis), Vec3.Dot(offset, yAxis));
                maximumError = Math.Max(maximumError, Math.Abs(Vec3.Dot(offset, normal)));
            }
            if (maximumError > maximumPlanarityErrorMeters)
                return Fail("Ground corners are not planar enough for precise registration.", out result, out failureReason);
            if (!IsStrictlyConvex(projected))
                return Fail("Ground corners are reversed, crossed, or folded.", out result, out failureReason);

            var pose = new Pose3(corners[0], Quat.FromBasis(xAxis, yAxis, normal));
            result = new GroundPlaneFitResult(pose, xAxis, yAxis, normal, width, height, maximumError);
            failureReason = string.Empty;
            return true;
        }

        private static bool IsStrictlyConvex(Vec2[] polygon)
        {
            double sign = 0d;
            for (var i = 0; i < polygon.Length; i++)
            {
                var a = polygon[i];
                var b = polygon[(i + 1) % polygon.Length];
                var c = polygon[(i + 2) % polygon.Length];
                var cross = ((b.X - a.X) * (c.Y - b.Y)) - ((b.Y - a.Y) * (c.X - b.X));
                if (Math.Abs(cross) < Numeric.Epsilon) return false;
                if (Math.Abs(sign) < Numeric.Epsilon) sign = Math.Sign(cross);
                else if (Math.Sign(cross) != Math.Sign(sign)) return false;
            }
            return true;
        }

        private static bool HasPositiveConvexWinding(Vec2[] polygon)
        {
            if (!IsStrictlyConvex(polygon)) return false;
            double twiceArea = 0d;
            for (var i = 0; i < polygon.Length; i++)
            {
                var current = polygon[i];
                var next = polygon[(i + 1) % polygon.Length];
                twiceArea += (current.X * next.Y) - (next.X * current.Y);
            }
            return twiceArea > Numeric.Epsilon;
        }

        private static bool Fail(string reason, out GroundPlaneFitResult result, out string failureReason)
        {
            result = null;
            failureReason = reason;
            return false;
        }

        private static bool TrySolve(double[,] a, out double[] solution)
        {
            const int n = 8;
            for (var pivot = 0; pivot < n; pivot++)
            {
                var largest = pivot;
                for (var row = pivot + 1; row < n; row++)
                    if (Math.Abs(a[row,pivot]) > Math.Abs(a[largest,pivot])) largest = row;
                if (Math.Abs(a[largest,pivot]) < Numeric.Epsilon)
                {
                    solution = null;
                    return false;
                }
                if (largest != pivot)
                    for (var col = pivot; col <= n; col++)
                    {
                        var temp = a[pivot,col]; a[pivot,col] = a[largest,col]; a[largest,col] = temp;
                    }
                var divisor = a[pivot,pivot];
                for (var col = pivot; col <= n; col++) a[pivot,col] /= divisor;
                for (var row = 0; row < n; row++)
                {
                    if (row == pivot) continue;
                    var factor = a[row,pivot];
                    for (var col = pivot; col <= n; col++) a[row,col] -= factor * a[pivot,col];
                }
            }
            solution = new double[n];
            for (var i = 0; i < n; i++) solution[i] = a[i,n];
            return true;
        }
    }
}
