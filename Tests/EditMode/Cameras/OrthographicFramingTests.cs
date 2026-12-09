using NUnit.Framework;
using TableTop.Unity.Presentation.Cameras;
using UnityEngine;

namespace TableTop.Unity.Tests.Cameras
{
    public sealed class OrthographicFramingTests
    {
        [TestCase(2f, 2f)]
        [TestCase(0.5f, 8f)]
        public void CalculateSize_AccountsForAspectRatio(
            float aspect,
            float expectedSize)
        {
            var bounds = new Bounds(
                Vector3.zero,
                new Vector3(8f, 4f, 2f));

            var size =
                OrthographicFraming.CalculateSize(
                    bounds,
                    Quaternion.identity,
                    aspect);

            Assert.That(
                size,
                Is.EqualTo(expectedSize)
                    .Within(0.0001f));
        }

        [TestCase(45f, 0f, 1.7778f)]
        [TestCase(45f, 90f, 1.7778f)]
        [TestCase(25f, 135f, 1f)]
        [TestCase(75f, 270f, 0.5625f)]
        public void CalculateSize_AllCornersFitInsideView(
            float pitch,
            float yaw,
            float aspect)
        {
            var bounds = new Bounds(
                new Vector3(2f, 0f, -3f),
                new Vector3(8f, 0.5f, 6f));

            var rotation = Quaternion.Euler(
                pitch, yaw, 0f);

            var size =
                OrthographicFraming.CalculateSize(
                    bounds,
                    rotation,
                    aspect,
                    1.2f);

            var inverse = Quaternion.Inverse(rotation);

            for (var x = -1; x <= 1; x += 2)
            {
                for (var y = -1; y <= 1; y += 2)
                {
                    for (var z = -1; z <= 1; z += 2)
                    {
                        var offset = Vector3.Scale(
                            bounds.extents,
                            new Vector3(x, y, z));

                        var projected = inverse * offset;

                        Assert.That(
                            Mathf.Abs(projected.x),
                            Is.LessThanOrEqualTo(
                                size * aspect + 0.0001f));

                        Assert.That(
                            Mathf.Abs(projected.y),
                            Is.LessThanOrEqualTo(
                                size + 0.0001f));
                    }
                }
            }
        }

        [Test]
        public void ToWorldBounds_AccountsForTransform()
        {
            var root = new GameObject("BoundsTest");

            try
            {
                root.transform.position =
                    new Vector3(10f, 2f, -5f);

                root.transform.rotation =
                    Quaternion.Euler(0f, 90f, 0f);

                var localBounds = new Bounds(
                    Vector3.zero,
                    new Vector3(4f, 1f, 2f));

                var worldBounds =
                    OrthographicFraming.ToWorldBounds(
                        localBounds,
                        root.transform);

                Assert.That(
                    worldBounds.center,
                    Is.EqualTo(root.transform.position));

                Assert.That(
                    worldBounds.size.x,
                    Is.EqualTo(2f).Within(0.0001f));

                Assert.That(
                    worldBounds.size.y,
                    Is.EqualTo(1f).Within(0.0001f));

                Assert.That(
                    worldBounds.size.z,
                    Is.EqualTo(4f).Within(0.0001f));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}