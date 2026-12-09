using NUnit.Framework;
using TableTop.Unity.Presentation.Geometry;
using UnityEngine;

namespace TableTop.Unity.Tests.Geometry
{
    public sealed class HexGeometryTests
    {
        [TestCase(HexOrientation.PointyTop)]
        [TestCase(HexOrientation.FlatTop)]
        public void Origin_MapsToZero(
            HexOrientation orientation)
        {
            var position = HexLayout.ToLocalPosition(
                0, 0, 1f, orientation);

            Assert.That(position, Is.EqualTo(Vector3.zero));
        }

        [TestCase(HexOrientation.PointyTop)]
        [TestCase(HexOrientation.FlatTop)]
        public void AdjacentCells_HaveEqualCenterDistances(
            HexOrientation orientation)
        {
            var neighbours = new[,]
            {
                { 1, 0 },
                { 1, -1 },
                { 0, -1 },
                { -1, 0 },
                { -1, 1 },
                { 0, 1 }
            };

            for (var i = 0; i < 6; i++)
            {
                var position = HexLayout.ToLocalPosition(
                    neighbours[i, 0],
                    neighbours[i, 1],
                    1f,
                    orientation);

                Assert.That(
                    position.magnitude,
                    Is.EqualTo(Mathf.Sqrt(3f))
                        .Within(0.0001f));
            }
        }

        [TestCase(HexOrientation.PointyTop)]
        [TestCase(HexOrientation.FlatTop)]
        public void Corners_HaveCorrectRadius(
            HexOrientation orientation)
        {
            for (var i = 0; i < 6; i++)
            {
                var corner = HexLayout.GetCorner(
                    i, 2f, orientation);

                Assert.That(
                    corner.magnitude,
                    Is.EqualTo(2f).Within(0.0001f));

                Assert.That(corner.y, Is.Zero);
            }
        }

        [TestCase(HexOrientation.PointyTop)]
        [TestCase(HexOrientation.FlatTop)]
        public void Prism_HasCorrectGeometry(
            HexOrientation orientation)
        {
            var mesh = HexMeshFactory.CreatePrism(
                1f,
                0.2f,
                orientation);

            try
            {
                Assert.That(mesh.vertexCount, Is.EqualTo(60));

                Assert.That(
                    mesh.triangles.Length / 3,
                    Is.EqualTo(24));

                Assert.That(
                    mesh.bounds.max.y,
                    Is.EqualTo(0f).Within(0.0001f));

                Assert.That(
                    mesh.bounds.min.y,
                    Is.EqualTo(-0.2f).Within(0.0001f));

                Assert.That(
                    Vector3.Dot(mesh.normals[0], Vector3.up),
                    Is.EqualTo(1f).Within(0.0001f));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }
    }
}