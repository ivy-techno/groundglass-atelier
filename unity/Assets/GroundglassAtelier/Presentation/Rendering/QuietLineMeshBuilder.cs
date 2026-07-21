using System.Collections.Generic;
using UnityEngine;

namespace GroundglassAtelier.Presentation.Rendering
{
    internal sealed class QuietLineMeshBuilder
    {
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<int> triangles = new List<int>();

        public void AddLine(Vector2 start, Vector2 end, float width, float depth)
        {
            var direction = end - start;
            if (direction.sqrMagnitude < 0.000001f) return;

            direction.Normalize();
            var offset = new Vector2(-direction.y, direction.x) * (width * 0.5f);
            var first = vertices.Count;
            vertices.Add(new Vector3(start.x + offset.x, start.y + offset.y, depth));
            vertices.Add(new Vector3(end.x + offset.x, end.y + offset.y, depth));
            vertices.Add(new Vector3(end.x - offset.x, end.y - offset.y, depth));
            vertices.Add(new Vector3(start.x - offset.x, start.y - offset.y, depth));
            triangles.Add(first);
            triangles.Add(first + 1);
            triangles.Add(first + 2);
            triangles.Add(first);
            triangles.Add(first + 2);
            triangles.Add(first + 3);
        }

        public void AddRectangle(Rect rectangle, float width, float depth)
        {
            var topLeft = new Vector2(rectangle.xMin, rectangle.yMax);
            var topRight = new Vector2(rectangle.xMax, rectangle.yMax);
            var bottomRight = new Vector2(rectangle.xMax, rectangle.yMin);
            var bottomLeft = new Vector2(rectangle.xMin, rectangle.yMin);
            AddLine(topLeft, topRight, width, depth);
            AddLine(topRight, bottomRight, width, depth);
            AddLine(bottomRight, bottomLeft, width, depth);
            AddLine(bottomLeft, topLeft, width, depth);
        }

        public void Apply(Mesh mesh)
        {
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
        }
    }
}

