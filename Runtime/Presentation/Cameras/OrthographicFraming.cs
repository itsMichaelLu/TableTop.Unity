using System;
using UnityEngine;

namespace TableTop.Unity.Presentation.Cameras
{
    public static class OrthographicFraming
    {
        public static float CalculateSize(
            Bounds bounds,
            Quaternion rotation,
            float aspect,
            float padding = 1f)
        {
            if (aspect <= 0f)
                throw new ArgumentOutOfRangeException(nameof(aspect));

            if (padding < 1f)
                throw new ArgumentOutOfRangeException(nameof(padding));

            var right = rotation * Vector3.right;
            var up = rotation * Vector3.up;

            var horizontal = ProjectExtents(
                bounds.extents, right);

            var vertical = ProjectExtents(
                bounds.extents, up);

            return Mathf.Max(
                0.01f,
                Mathf.Max(vertical, horizontal / aspect)
                    * padding);
        }

        private static float ProjectExtents(
            Vector3 extents,
            Vector3 axis)
        {
            return
                Mathf.Abs(axis.x) * extents.x +
                Mathf.Abs(axis.y) * extents.y +
                Mathf.Abs(axis.z) * extents.z;
        }

        public static Bounds ToWorldBounds(
            Bounds localBounds,
            Transform transform)
        {
            if (transform == null)
                throw new ArgumentNullException(nameof(transform));

            var min = localBounds.min;
            var max = localBounds.max;

            var worldBounds = new Bounds(
                transform.TransformPoint(min),
                Vector3.zero);

            for (var x = 0; x < 2; x++)
            {
                for (var y = 0; y < 2; y++)
                {
                    for (var z = 0; z < 2; z++)
                    {
                        var corner = new Vector3(
                            x == 0 ? min.x : max.x,
                            y == 0 ? min.y : max.y,
                            z == 0 ? min.z : max.z);

                        worldBounds.Encapsulate(
                            transform.TransformPoint(corner));
                    }
                }
            }

            return worldBounds;
        }
    }
}