using UnityEngine;

namespace GroundglassAtelier.Presentation.Rendering
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class RegisteredGroundVisual : MonoBehaviour
    {
        private static readonly int ReferenceTextureId = Shader.PropertyToID("_ReferenceTex");
        private static readonly int GlobalOpacityId = Shader.PropertyToID("_GlobalOpacity");
        private static readonly int LucidaOpacityId = Shader.PropertyToID("_LucidaOpacity");
        private static readonly int ClaudeOpacityId = Shader.PropertyToID("_ClaudeOpacity");
        private static readonly int ContourStrengthId = Shader.PropertyToID("_ContourStrength");
        private static readonly int ValueStepsId = Shader.PropertyToID("_ValueSteps");
        private static readonly int SaturationId = Shader.PropertyToID("_Saturation");
        private static readonly int ToneCompressionId = Shader.PropertyToID("_ToneCompression");
        private static readonly int TemperatureId = Shader.PropertyToID("_Temperature");
        private static readonly int MirrorXId = Shader.PropertyToID("_MirrorX");
        private static readonly int UvScaleOffsetId = Shader.PropertyToID("_UvScaleOffset");
        private static readonly int QuarterTurnsId = Shader.PropertyToID("_QuarterTurns");
        private static readonly int PlacementEnabledId = Shader.PropertyToID("_PlacementEnabled");
        private static readonly int PlacementCentreSizeId = Shader.PropertyToID("_PlacementCentreSize");
        private static readonly int PlacementRotationId = Shader.PropertyToID("_PlacementRotation");

        [SerializeField] private Material opticalMaterial;
        [SerializeField] private Vector2 dimensionsMetres = new Vector2(0.84f, 0.594f);
        [SerializeField, Range(0f, 1f)] private float lucidaOpacity = 0.28f;
        [SerializeField, Range(0f, 1f)] private float claudeOpacity;
        [SerializeField, Range(0f, 1f)] private float contourStrength;
        [SerializeField, Range(3f, 7f)] private float valueSteps = 5f;
        [SerializeField, Range(0f, 1f)] private float saturation = 0.45f;
        [SerializeField, Range(0f, 1f)] private float toneCompression = 0.25f;
        [SerializeField, Range(-1f, 1f)] private float temperature;
        [SerializeField] private bool mirrorX;
        [SerializeField] private Vector2 referenceCropCentre = new Vector2(0.5f, 0.5f);
        [SerializeField, Min(1f)] private float referenceCropZoom = 1f;

        private Mesh groundMesh;
        private MeshRenderer meshRenderer;
        private Material runtimeMaterial;
        private MaterialPropertyBlock properties;
        private Texture referenceTexture;
        private int referenceQuarterTurnsClockwise;
        private float globalOpacity = 1f;
        private Vector4 uvScaleOffset = new Vector4(1f, 1f, 0f, 0f);
        private bool studyPlacementActive;
        private Vector2 studyCentreMetres;
        private Vector2 studyDimensionsMetres;
        private float studyRotationDegrees;

        public Vector2 DimensionsMetres => dimensionsMetres;
        public float GlobalOpacity => globalOpacity;
        public Vector4 ReferenceUvScaleOffset => uvScaleOffset;
        public float LucidaOpacity => lucidaOpacity;
        public float ClaudeOpacity => claudeOpacity;
        public float ContourStrength => contourStrength;
        public int ReferenceQuarterTurnsClockwise => referenceQuarterTurnsClockwise;
        public bool IsStudyPlacementActive => studyPlacementActive;
        public Vector2 StudyCentreMetres => studyCentreMetres;
        public Vector2 StudyDimensionsMetres => studyPlacementActive ? studyDimensionsMetres : dimensionsMetres;
        public float StudyRotationDegrees => studyRotationDegrees;

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            properties = new MaterialPropertyBlock();
            BuildMesh();
            EnsureMaterial();
            ApplyProperties();
        }

        public void SetReference(Texture texture)
        {
            referenceTexture = texture;
            UpdateReferenceMapping();
            ApplyProperties();
        }

        public void SetReferenceOrientation(int quarterTurnsClockwise)
        {
            referenceQuarterTurnsClockwise = ((quarterTurnsClockwise % 4) + 4) % 4;
            UpdateReferenceMapping();
            ApplyProperties();
        }

        public void SetDimensions(Vector2 dimensions)
        {
            dimensionsMetres = new Vector2(
                Mathf.Max(0.01f, dimensions.x),
                Mathf.Max(0.01f, dimensions.y));
            BuildMesh();
            UpdateReferenceMapping();
            ApplyProperties();
        }

        public void SetStudyPlacement(Vector2 centreMetres, Vector2 sizeMetres, float rotationDegrees)
        {
            studyPlacementActive = true;
            studyCentreMetres = centreMetres;
            studyDimensionsMetres = new Vector2(
                Mathf.Max(0.001f, sizeMetres.x),
                Mathf.Max(0.001f, sizeMetres.y));
            studyRotationDegrees = Mathf.Repeat(rotationDegrees + 180f, 360f) - 180f;
            UpdateReferenceMapping();
            ApplyProperties();
        }

        public void ClearStudyPlacement()
        {
            studyPlacementActive = false;
            studyCentreMetres = dimensionsMetres * 0.5f;
            studyDimensionsMetres = dimensionsMetres;
            studyRotationDegrees = 0f;
            UpdateReferenceMapping();
            ApplyProperties();
        }

        public void SetWorldRegistration(Vector3 centre, Quaternion orientation)
        {
            transform.SetPositionAndRotation(centre, orientation);
        }

        public void SetGlobalOpacity(float opacity)
        {
            globalOpacity = Mathf.Clamp01(opacity);
            ApplyProperties();
        }

        public void SetLucida(float opacity, float contour)
        {
            lucidaOpacity = Mathf.Clamp01(opacity);
            contourStrength = Mathf.Clamp01(contour);
            ApplyProperties();
        }

        public void SetClaude(
            float opacity,
            int steps,
            float colourSaturation,
            float compression,
            float warmth)
        {
            claudeOpacity = Mathf.Clamp01(opacity);
            valueSteps = Mathf.Clamp(steps, 3, 7);
            saturation = Mathf.Clamp01(colourSaturation);
            toneCompression = Mathf.Clamp01(compression);
            temperature = Mathf.Clamp(warmth, -1f, 1f);
            ApplyProperties();
        }

        public void SetMirror(bool enabled)
        {
            mirrorX = enabled;
            ApplyProperties();
        }

        public void SetReferenceCrop(Vector2 sourceCentre, float zoom)
        {
            referenceCropCentre = new Vector2(
                Mathf.Clamp01(sourceCentre.x),
                Mathf.Clamp01(sourceCentre.y));
            referenceCropZoom = Mathf.Max(1f, zoom);
            UpdateReferenceMapping();
            ApplyProperties();
        }

        public static Vector4 CalculateAspectFillUv(
            Vector2 groundDimensions,
            int textureWidth,
            int textureHeight)
        {
            var groundAspect = Mathf.Max(0.0001f, groundDimensions.x) /
                               Mathf.Max(0.0001f, groundDimensions.y);
            var textureAspect = Mathf.Max(1, textureWidth) / (float)Mathf.Max(1, textureHeight);
            if (textureAspect > groundAspect)
            {
                var scaleX = groundAspect / textureAspect;
                return new Vector4(scaleX, 1f, (1f - scaleX) * 0.5f, 0f);
            }

            var scaleY = textureAspect / groundAspect;
            return new Vector4(1f, scaleY, 0f, (1f - scaleY) * 0.5f);
        }

        public static Vector4 CalculateOrientedAspectFillUv(
            Vector2 groundDimensions,
            int textureWidth,
            int textureHeight,
            int quarterTurnsClockwise)
        {
            var turns = ((quarterTurnsClockwise % 4) + 4) % 4;
            return turns % 2 == 0
                ? CalculateAspectFillUv(groundDimensions, textureWidth, textureHeight)
                : CalculateAspectFillUv(groundDimensions, textureHeight, textureWidth);
        }

        private void UpdateReferenceMapping()
        {
            if (referenceTexture == null)
            {
                uvScaleOffset = new Vector4(1f, 1f, 0f, 0f);
                return;
            }

            var fill = CalculateOrientedAspectFillUv(
                studyPlacementActive ? studyDimensionsMetres : dimensionsMetres,
                referenceTexture.width,
                referenceTexture.height,
                referenceQuarterTurnsClockwise);
            var scale = new Vector2(fill.x, fill.y) / Mathf.Max(1f, referenceCropZoom);
            var halfScale = scale * 0.5f;
            var centre = new Vector2(
                Mathf.Clamp(referenceCropCentre.x, halfScale.x, 1f - halfScale.x),
                Mathf.Clamp(referenceCropCentre.y, halfScale.y, 1f - halfScale.y));
            uvScaleOffset = new Vector4(
                scale.x,
                scale.y,
                centre.x - halfScale.x,
                centre.y - halfScale.y);
        }

        private void EnsureMaterial()
        {
            if (opticalMaterial != null)
            {
                meshRenderer.sharedMaterial = opticalMaterial;
                return;
            }

            var shader = Shader.Find("Groundglass Atelier/Optical Composite");
            if (shader == null)
            {
                Debug.LogError("Groundglass optical shader was not found.", this);
                return;
            }

            runtimeMaterial = new Material(shader)
            {
                name = "Groundglass Optical Composite (Runtime)"
            };
            meshRenderer.sharedMaterial = runtimeMaterial;
        }

        private void BuildMesh()
        {
            if (groundMesh == null)
            {
                groundMesh = new Mesh { name = "Registered Ground" };
                groundMesh.MarkDynamic();
                GetComponent<MeshFilter>().sharedMesh = groundMesh;
            }

            var halfWidth = dimensionsMetres.x * 0.5f;
            var halfHeight = dimensionsMetres.y * 0.5f;
            groundMesh.Clear();
            groundMesh.vertices = new[]
            {
                new Vector3(-halfWidth, halfHeight, 0f),
                new Vector3(halfWidth, halfHeight, 0f),
                new Vector3(halfWidth, -halfHeight, 0f),
                new Vector3(-halfWidth, -halfHeight, 0f)
            };
            groundMesh.uv = new[]
            {
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 0f),
                new Vector2(0f, 0f)
            };
            groundMesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            groundMesh.RecalculateBounds();
        }

        private void ApplyProperties()
        {
            if (meshRenderer == null || properties == null) return;

            meshRenderer.GetPropertyBlock(properties);
            properties.SetTexture(ReferenceTextureId, referenceTexture != null ? referenceTexture : Texture2D.whiteTexture);
            properties.SetFloat(GlobalOpacityId, globalOpacity);
            properties.SetFloat(LucidaOpacityId, lucidaOpacity);
            properties.SetFloat(ClaudeOpacityId, claudeOpacity);
            properties.SetFloat(ContourStrengthId, contourStrength);
            properties.SetFloat(ValueStepsId, valueSteps);
            properties.SetFloat(SaturationId, saturation);
            properties.SetFloat(ToneCompressionId, toneCompression);
            properties.SetFloat(TemperatureId, temperature);
            properties.SetFloat(MirrorXId, mirrorX ? 1f : 0f);
            properties.SetVector(UvScaleOffsetId, uvScaleOffset);
            properties.SetFloat(QuarterTurnsId, referenceQuarterTurnsClockwise);
            properties.SetFloat(PlacementEnabledId, studyPlacementActive ? 1f : 0f);
            var groundWidth = Mathf.Max(0.001f, dimensionsMetres.x);
            var groundHeight = Mathf.Max(0.001f, dimensionsMetres.y);
            properties.SetVector(PlacementCentreSizeId, new Vector4(
                studyCentreMetres.x / groundWidth,
                studyCentreMetres.y / groundHeight,
                studyDimensionsMetres.x / groundWidth,
                studyDimensionsMetres.y / groundHeight));
            var radians = studyRotationDegrees * Mathf.Deg2Rad;
            properties.SetVector(PlacementRotationId, new Vector4(
                Mathf.Sin(radians),
                Mathf.Cos(radians),
                0f,
                0f));
            meshRenderer.SetPropertyBlock(properties);
        }

        private void OnDestroy()
        {
            DestroyOwned(groundMesh);
            DestroyOwned(runtimeMaterial);
        }

        private static void DestroyOwned(Object value)
        {
            if (value == null) return;
            if (Application.isPlaying) Destroy(value);
            else DestroyImmediate(value);
        }
    }
}
