using System;
using System.Collections.Generic;
using UnityEngine;

namespace TableTop.Unity.Presentation.Geometry
{
    public static class HexMeshFactory
    {
        public static Mesh CreatePrism(
            float radius,
            float thickness,
            HexOrientation orientation)
        {
            if (radius <= 0f)
                throw new ArgumentOutOfRangeException(nameof(radius));

            if (thickness <= 0f)
                throw new ArgumentOutOfRangeException(nameof(thickness));

            var vertices = new List<Vector3>();
            var triangles = new List<int>();

            var top = new Vector3[6];
            var bottom = new Vector3[6];

            for (var i = 0; i < 6; i++)
            {
                top[i] = HexLayout.GetCorner(
                    i, radius, orientation);

                bottom[i] = top[i] - Vector3.up * thickness;
            }

            var topCenter = Vector3.zero;
            var bottomCenter = Vector3.down * thickness;

            for (var i = 0; i < 6; i++)
            {
                var next = (i + 1) % 6;

                // Top face.
                AddTriangle(
                    vertices, triangles,
                    topCenter, top[next], top[i]);

                // Bottom face.
                AddTriangle(
                    vertices, triangles,
                    bottomCenter, bottom[i], bottom[next]);

                // Side face.
                AddQuad(
                    vertices, triangles,
                    top[i],
                    top[next],
                    bottom[next],
                    bottom[i]);
            }

            var mesh = new Mesh
            {
                name = "Hexagonal Prism"
            };

            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

        private static void AddTriangle(
            List<Vector3> vertices,
            List<int> triangles,
            Vector3 a,
            Vector3 b,
            Vector3 c)
        {
            var start = vertices.Count;

            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);

            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
        }

        private static void AddQuad(
            List<Vector3> vertices,
            List<int> triangles,
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector3 d)
        {
            var start = vertices.Count;

            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);

            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);

            triangles.Add(start);
            triangles.Add(start + 2);
            triangles.Add(start + 3);
        }
    }
}