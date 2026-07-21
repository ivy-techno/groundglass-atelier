using UnityEngine;

namespace GroundglassAtelier.Presentation.Rendering
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class ObscuraGuideVisual : MonoBehaviour
    {
        private static readonly int ColourId = Shader.PropertyToID("_Color");

        [SerializeField] private Vector2 dimensionsMetres = new Vector2(0.84f, 0.594f);
        [SerializeField, Range(0f, 1f)] private float horizon = 0.5f;
        [SerializeField, Range(1, 12)] private int columns = 3;
        [SerializeField, Range(1, 12)] private int rows = 3;
        [SerializeField] private bool showFrame = true;
        [SerializeField] private bool showHorizon = true;
        [SerializeField] private bool showCentreAxis;
        [SerializeField] private bool showGrid = true;
        [SerializeField] private float lineWidthMetres = 0.002f;
        [SerializeField, Range(0f, 1f)] private float opacity = 0.6f;

        private Mesh guideMesh;
        private MeshRenderer meshRenderer;
        private Material runtimeMaterial;
        private MaterialPropertyBlock properties;
        private float globalOpacity = 1f;

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            guideMesh = new Mesh { name = "Camera Obscura Guides" };
            guideMesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = guideMesh;
            properties = new MaterialPropertyBlock();
            EnsureMaterial();
            Rebuild();
            ApplyColour();
        }

        public void Configure(
            Vector2 dimensions,
            float horizonPosition,
            int gridColumns,
            int gridRows,
            bool frame,
            bool horizonGuide,
            bool centreAxis,
            bool grid)
        {
            dimensionsMetres = new Vector2(Mathf.Max(0.01f, dimensions.x), Mathf.Max(0.01f, dimensions.y));
            horizon = Mathf.Clamp01(horizonPosition);
            columns = Mathf.Max(1, gridColumns);
            rows = Mathf.Max(1, gridRows);
            showFrame = frame;
            showHorizon = horizonGuide;
            showCentreAxis = centreAxis;
            showGrid = grid;
            Rebuild();
        }

        public void SetOpacity(float layerOpacity, float veilOpacity)
        {
            opacity = Mathf.Clamp01(layerOpacity);
            globalOpacity = Mathf.Clamp01(veilOpacity);
            ApplyColour();
        }

        private void EnsureMaterial()
        {
            var shader = Shader.Find("Groundglass Atelier/Quiet Line");
            if (shader == null)
            {
                Debug.LogError("Groundglass quiet-line shader was not found.", this);
                return;
            }

            runtimeMaterial = new Material(shader) { name = "Obscura Guides (Runtime)" };
            meshRenderer.sharedMaterial = runtimeMaterial;
        }

        private void Rebuild()
        {
            if (guideMesh == null) return;

            var builder = new QuietLineMeshBuilder();
            var bounds = new Rect(
                -dimensionsMetres.x * 0.5f,
                -dimensionsMetres.y * 0.5f,
                dimensionsMetres.x,
                dimensionsMetres.y);

            if (showFrame) builder.AddRectangle(bounds, lineWidthMetres, -0.002f);
            if (showCentreAxis)
            {
                builder.AddLine(
                    new Vector2(0f, bounds.yMin),
                    new Vector2(0f, bounds.yMax),
                    lineWidthMetres,
                    -0.002f);
            }

            if (showHorizon)
            {
                var horizonY = Mathf.Lerp(bounds.yMin, bounds.yMax, horizon);
                builder.AddLine(
                    new Vector2(bounds.xMin, horizonY),
                    new Vector2(bounds.xMax, horizonY),
                    lineWidthMetres * 1.2f,
                    -0.002f);
            }

            if (showGrid)
            {
                for (var column = 1; column < columns; column++)
                {
                    var x = Mathf.Lerp(bounds.xMin, bounds.xMax, column / (float)columns);
                    builder.AddLine(
                        new Vector2(x, bounds.yMin),
                        new Vector2(x, bounds.yMax),
                        lineWidthMetres * 0.65f,
                        -0.002f);
                }

                for (var row = 1; row < rows; row++)
                {
                    var y = Mathf.Lerp(bounds.yMin, bounds.yMax, row / (float)rows);
                    builder.AddLine(
                        new Vector2(bounds.xMin, y),
                        new Vector2(bounds.xMax, y),
                        lineWidthMetres * 0.65f,
                        -0.002f);
                }
            }

            builder.Apply(guideMesh);
        }

        private void ApplyColour()
        {
            if (meshRenderer == null || properties == null) return;
            var colour = GroundglassTheme.Graphite;
            colour.a = opacity * globalOpacity;
            meshRenderer.GetPropertyBlock(properties);
            properties.SetColor(ColourId, colour);
            meshRenderer.SetPropertyBlock(properties);
        }

        private void OnDestroy()
        {
            if (guideMesh != null) Destroy(guideMesh);
            if (runtimeMaterial != null) Destroy(runtimeMaterial);
        }
    }
}
