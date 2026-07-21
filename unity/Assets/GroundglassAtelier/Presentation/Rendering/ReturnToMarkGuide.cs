using UnityEngine;

namespace GroundglassAtelier.Presentation.Rendering
{
    public sealed class ReturnToMarkGuide
    {
        private Vector3 markedPositionInGround;
        private Vector3 markedForwardInGround;
        private bool hasMark;

        public bool HasMark => hasMark;

        public void SetMark(Transform ground, Transform head)
        {
            markedPositionInGround = ground.InverseTransformPoint(head.position);
            markedForwardInGround = ground.InverseTransformDirection(head.forward).normalized;
            hasMark = true;
        }

        public void ClearMark()
        {
            hasMark = false;
        }

        public string Evaluate(
            Transform ground,
            Transform head,
            float positionToleranceMetres = 0.04f,
            float angleToleranceDegrees = 3f)
        {
            if (!hasMark) return "No viewpoint mark has been set.";

            var markedWorldPosition = ground.TransformPoint(markedPositionInGround);
            var markedWorldForward = ground.TransformDirection(markedForwardInGround).normalized;
            var horizontalForward = Vector3.ProjectOnPlane(markedWorldForward, Vector3.up);
            if (horizontalForward.sqrMagnitude < 0.0001f)
                horizontalForward = Vector3.ProjectOnPlane(ground.forward, Vector3.up);
            if (horizontalForward.sqrMagnitude < 0.0001f)
                horizontalForward = Vector3.forward;
            horizontalForward.Normalize();
            var horizontalRight = Vector3.Cross(Vector3.up, horizontalForward).normalized;

            var deltaWorld = head.position - markedWorldPosition;
            var rightOffset = Vector3.Dot(deltaWorld, horizontalRight);
            var forwardOffset = Vector3.Dot(deltaWorld, horizontalForward);
            var verticalOffset = Vector3.Dot(deltaWorld, Vector3.up);
            if (Mathf.Abs(rightOffset) > positionToleranceMetres)
                return rightOffset > 0f ? "Move left." : "Move right.";
            if (Mathf.Abs(forwardOffset) > positionToleranceMetres)
                return forwardOffset > 0f ? "Step back." : "Step forward.";
            if (Mathf.Abs(verticalOffset) > positionToleranceMetres)
                return verticalOffset > 0f ? "Lower the view." : "Raise the view.";

            var currentForward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (currentForward.sqrMagnitude < 0.0001f)
                currentForward = horizontalForward;
            currentForward.Normalize();
            var angle = Vector3.SignedAngle(
                horizontalForward,
                currentForward,
                Vector3.up);
            if (Mathf.Abs(angle) > angleToleranceDegrees)
                return angle > 0f ? "Rotate slightly left." : "Rotate slightly right.";

            return "Viewpoint restored.";
        }
    }
}
