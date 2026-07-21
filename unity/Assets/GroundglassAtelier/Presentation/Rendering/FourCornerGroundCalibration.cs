using System.Collections.Generic;
using UnityEngine;

namespace GroundglassAtelier.Presentation.Rendering
{
    public readonly struct GroundCalibrationResult
    {
        public GroundCalibrationResult(
            Vector3 centre,
            Quaternion orientation,
            Vector3 planeNormalTowardArtist,
            Vector2 measuredDimensions,
            Vector2 appliedDimensions,
            float planarityErrorMetres)
        {
            Centre = centre;
            Orientation = orientation;
            PlaneNormalTowardArtist = planeNormalTowardArtist;
            MeasuredDimensions = measuredDimensions;
            AppliedDimensions = appliedDimensions;
            PlanarityErrorMetres = planarityErrorMetres;
        }

        public Vector3 Centre { get; }
        public Quaternion Orientation { get; }
        public Vector3 PlaneNormalTowardArtist { get; }
        public Vector2 MeasuredDimensions { get; }
        public Vector2 AppliedDimensions { get; }
        public float PlanarityErrorMetres { get; }
    }

    public static class FourCornerGroundCalibration
    {
        public const float DefaultPlanarityToleranceMetres = 0.008f;
        public const float MaximumRightAngleDot = 0.0872f;
        public const float MinimumOppositeEdgeDot = 0.9962f;
        public const float MaximumRelativeDimensionError = 0.03f;
        public const float MaximumAbsoluteDimensionErrorMetres = 0.015f;

        public static bool TrySolve(
            IReadOnlyList<Vector3> corners,
            Vector2 declaredDimensions,
            out GroundCalibrationResult result,
            out string failure,
            float planarityToleranceMetres = DefaultPlanarityToleranceMetres)
        {
            result = default;
            failure = string.Empty;

            if (corners == null || corners.Count != 4)
            {
                failure = "Set Ground requires four corners in top-left, top-right, bottom-right, bottom-left order.";
                return false;
            }

            if (!IsFinite(declaredDimensions.x) || !IsFinite(declaredDimensions.y) ||
                declaredDimensions.x < 0f || declaredDimensions.y < 0f ||
                !IsFinite(planarityToleranceMetres) || planarityToleranceMetres <= 0f)
            {
                failure = "Ground dimensions and tolerance must be finite, non-negative measurements.";
                return false;
            }

            for (var index = 0; index < corners.Count; index++)
            {
                if (!IsFinite(corners[index].x) || !IsFinite(corners[index].y) || !IsFinite(corners[index].z))
                {
                    failure = "A ground corner contains an invalid coordinate. Retake the four marks.";
                    return false;
                }
            }

            var top = corners[1] - corners[0];
            var rightSide = corners[2] - corners[1];
            var bottom = corners[2] - corners[3];
            var leftSide = corners[3] - corners[0];
            if (top.sqrMagnitude < 0.0001f || rightSide.sqrMagnitude < 0.0001f
                || bottom.sqrMagnitude < 0.0001f || leftSide.sqrMagnitude < 0.0001f)
            {
                failure = "Two ground corners are too close together. Retake the four marks.";
                return false;
            }

            var right = (top.normalized + bottom.normalized).normalized;
            var down = (rightSide.normalized + leftSide.normalized).normalized;
            var normal = Vector3.Cross(right, down);
            if (normal.sqrMagnitude < 0.25f)
            {
                failure = "The recorded corners do not form a stable rectangular ground.";
                return false;
            }

            normal.Normalize();
            down = Vector3.Cross(normal, right).normalized;
            if (!HasConsistentWinding(corners, normal))
            {
                failure = "Corner order is crossed or reversed. Retake the corners clockwise from top-left.";
                return false;
            }


            var topDirection = top.normalized;
            var rightDirection = rightSide.normalized;
            var bottomDirection = bottom.normalized;
            var leftDirection = leftSide.normalized;
            if (Mathf.Abs(Vector3.Dot(topDirection, rightDirection)) > MaximumRightAngleDot ||
                Mathf.Abs(Vector3.Dot(rightDirection, bottomDirection)) > MaximumRightAngleDot ||
                Mathf.Abs(Vector3.Dot(bottomDirection, leftDirection)) > MaximumRightAngleDot ||
                Mathf.Abs(Vector3.Dot(leftDirection, topDirection)) > MaximumRightAngleDot)
            {
                failure = "The four marks do not form sufficiently square corners. Retake the rectangular ground.";
                return false;
            }

            if (Vector3.Dot(topDirection, bottomDirection) < MinimumOppositeEdgeDot ||
                Vector3.Dot(rightDirection, leftDirection) < MinimumOppositeEdgeDot)
            {
                failure = "Opposite ground edges are not parallel enough for stable registration.";
                return false;
            }

            var centre = (corners[0] + corners[1] + corners[2] + corners[3]) * 0.25f;
            var maximumDistance = 0f;
            for (var index = 0; index < corners.Count; index++)
            {
                maximumDistance = Mathf.Max(
                    maximumDistance,
                    Mathf.Abs(Vector3.Dot(corners[index] - centre, normal)));
            }

            if (maximumDistance > Mathf.Max(0.001f, planarityToleranceMetres))
            {
                failure = $"The corner marks vary from a flat plane by {maximumDistance * 1000f:0} mm. Retake Set Ground.";
                return false;
            }

            var measured = new Vector2(
                (top.magnitude + bottom.magnitude) * 0.5f,
                (rightSide.magnitude + leftSide.magnitude) * 0.5f);

            if (RelativeDifference(top.magnitude, bottom.magnitude) > MaximumRelativeDimensionError ||
                RelativeDifference(rightSide.magnitude, leftSide.magnitude) > MaximumRelativeDimensionError)
            {
                failure = "Opposite ground edges disagree in length. Retake the rectangular ground.";
                return false;
            }

            if ((declaredDimensions.x > 0f && !DimensionWithinTolerance(measured.x, declaredDimensions.x)) ||
                (declaredDimensions.y > 0f && !DimensionWithinTolerance(measured.y, declaredDimensions.y)))
            {
                failure = "The measured ground exceeds the smaller of 15 mm or 3% dimension tolerance. Verify the marks and units.";
                return false;
            }

            var applied = new Vector2(
                declaredDimensions.x > 0f ? declaredDimensions.x : measured.x,
                declaredDimensions.y > 0f ? declaredDimensions.y : measured.y);

            var orientation = Quaternion.LookRotation(-normal, -down);
            result = new GroundCalibrationResult(
                centre,
                orientation,
                normal,
                measured,
                applied,
                maximumDistance);
            return true;
        }

        private static float RelativeDifference(float first, float second)
        {
            return Mathf.Abs(first - second) / Mathf.Max(0.0001f, Mathf.Max(Mathf.Abs(first), Mathf.Abs(second)));
        }

        private static bool DimensionWithinTolerance(float measured, float declared)
        {
            var allowed = Mathf.Min(
                MaximumAbsoluteDimensionErrorMetres,
                Mathf.Abs(declared) * MaximumRelativeDimensionError);
            return Mathf.Abs(measured - declared) <= Mathf.Max(0.001f, allowed);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static bool HasConsistentWinding(IReadOnlyList<Vector3> corners, Vector3 normal)
        {
            var sign = 0f;
            for (var index = 0; index < corners.Count; index++)
            {
                var current = corners[index];
                var next = corners[(index + 1) % corners.Count];
                var after = corners[(index + 2) % corners.Count];
                var winding = Vector3.Dot(Vector3.Cross(next - current, after - next), normal);
                if (Mathf.Abs(winding) < 0.000001f) return false;
                if (index == 0) sign = Mathf.Sign(winding);
                else if (Mathf.Sign(winding) != sign) return false;
            }
            return true;
        }
    }
}
