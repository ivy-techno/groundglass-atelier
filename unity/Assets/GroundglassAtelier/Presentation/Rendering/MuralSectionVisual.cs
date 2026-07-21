using UnityEngine;

namespace GroundglassAtelier.Presentation.Rendering
{
    [DisallowMultipleComponent]
    public sealed class MuralSectionVisual : MonoBehaviour
    {
        private static readonly int ColourId = Shader.PropertyToID("_Color");

        private Mesh gridMesh;
        private Mesh activeMesh;
        private MeshRenderer gridRenderer;
        private MeshRenderer activeRenderer;
        private Material gridMaterial;
        private Material activeMaterial;
        private MaterialPropertyBlock gridProperties;
        private MaterialPropertyBlock activeProperties;
        private Vector2 dimensions = new Vector2(1.8f, 1.2f);
        private int columns = 3;
        private int rows = 2;
        private int activeSection = -1;
        private float opacity;

        public int Columns => columns;
        public int Rows => rows;

        public static Vector2Int CalculateBalancedGrid(Vector2 sizeMetres)
        {
            var width = Mathf.Max(0.001f, sizeMetres.x);
            var height = Mathf.Max(0.001f, sizeMetres.y);
            var landscapeScore = Mathf.Abs(Mathf.Log((width / 3f) / (height / 2f)));
            var portraitScore = Mathf.Abs(Mathf.Log((width / 2f) / (height / 3f)));
            return landscapeScore <= portraitScore
                ? new Vector2Int(3, 2)
                : new Vector2Int(2, 3);
        }

        private void Awake()
        {
            CreateLayer("Mural Grid", out gridMesh, out gridRenderer, out gridMaterial);
            CreateLayer("Active Mural Section", out activeMesh, out activeRenderer, out activeMaterial);
            gridProperties = new MaterialPropertyBlock();
            activeProperties = new MaterialPropertyBlock();
            Rebuild();
            ApplyColour();
        }

        public void Configure(Vector2 sizeMetres, int sectionColumns, int sectionRows)
        {
            dimensions = new Vector2(Mathf.Max(0.1f, sizeMetres.x), Mathf.Max(0.1f, sizeMetres.y));
            columns = Mathf.Max(1, sectionColumns);
            rows = Mathf.Max(1, sectionRows);
            activeSection = Mathf.Clamp(activeSection, -1, columns * rows - 1);
            Rebuild();
        }

        public void SetActiveSection(int sectionIndex)
        {
            activeSection = Mathf.Clamp(sectionIndex, -1, columns * rows - 1);
            RebuildActiveSection();
        }

        public void SetOpacity(float value)
        {
            opacity = Mathf.Clamp01(value);
            ApplyColour();
        }

        private void Rebuild()
        {
            if (gridMesh == null || activeMesh == null) return;

            var builder = new QuietLineMeshBuilder();
            var bounds = new Rect(-dimensions.x * 0.5f, -dimensions.y * 0.5f, dimensions.x, dimensions.y);
            builder.AddRectangle(bounds, 0.004f, -0.004f);

            for (var column = 1; column < columns; column++)
            {
                var x = Mathf.Lerp(bounds.xMin, bounds.xMax, column / (float)columns);
                builder.AddLine(new Vector2(x, bounds.yMin), new Vector2(x, bounds.yMax), 0.002f, -0.004f);
            }

            for (var row = 1; row < rows; row++)
            {
                var y = Mathf.Lerp(bounds.yMin, bounds.yMax, row / (float)rows);
                builder.AddLine(new Vector2(bounds.xMin, y), new Vector2(bounds.xMax, y), 0.002f, -0.004f);
            }

            builder.Apply(gridMesh);
            RebuildActiveSection();
        }

        private void RebuildActiveSection()
        {
            if (activeMesh == null) return;

            var builder = new QuietLineMeshBuilder();
            if (activeSection >= 0)
            {
                var column = activeSection % columns;
                var row = activeSection / columns;
                var sectionWidth = dimensions.x / columns;
                var sectionHeight = dimensions.y / rows;
                var xMin = -dimensions.x * 0.5f + column * sectionWidth;
                var yMax = dimensions.y * 0.5f - row * sectionHeight;
                builder.AddRectangle(
                    new Rect(xMin, yMax - sectionHeight, sectionWidth, sectionHeight),
                    0.008f,
                    -0.006f);
            }

            builder.Apply(activeMesh);
        }

        private void CreateLayer(
            string layerName,
            out Mesh mesh,
            out MeshRenderer renderer,
            out Material material)
        {
            var layer = new GameObject(layerName);
            layer.transform.SetParent(transform, false);
            var filter = layer.AddComponent<MeshFilter>();
            renderer = layer.AddComponent<MeshRenderer>();
            mesh = new Mesh { name = layerName };
            mesh.MarkDynamic();
            filter.sharedMesh = mesh;

            var shader = Shader.Find("Groundglass Atelier/Quiet Line");
            material = shader != null ? new Material(shader) : null;
            if (material != null)
            {
                material.name = $"{layerName} (Runtime)";
                renderer.sharedMaterial = material;
            }
        }

        private void ApplyColour()
        {
            if (gridRenderer != null)
            {
                var graphite = GroundglassTheme.Graphite;
                graphite.a = opacity * 0.45f;
                gridRenderer.GetPropertyBlock(gridProperties);
                gridProperties.SetColor(ColourId, graphite);
                gridRenderer.SetPropertyBlock(gridProperties);
            }

            if (activeRenderer != null)
            {
                var chalk = GroundglassTheme.RedChalk;
                chalk.a = opacity * 0.9f;
                activeRenderer.GetPropertyBlock(activeProperties);
                activeProperties.SetColor(ColourId, chalk);
                activeRenderer.SetPropertyBlock(activeProperties);
            }
        }

        private void OnDestroy()
        {
            if (gridMesh != null) Destroy(gridMesh);
            if (activeMesh != null) Destroy(activeMesh);
            if (gridMaterial != null) Destroy(gridMaterial);
            if (activeMaterial != null) Destroy(activeMaterial);
        }
    }
}
