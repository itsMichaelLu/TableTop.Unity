using System;
using UnityEngine;

namespace TableTop.Unity.Presentation.Geometry
{
    public static class HexLayout
    {
        public static Vector3 ToLocalPosition(
            int q,
            int r,
            float radius,
            HexOrientation orientation)
        {
            if (radius <= 0f)
                throw new ArgumentOutOfRangeException(nameof(radius));

            var sqrt3 = Mathf.Sqrt(3f);

            switch (orientation)
            {
                case HexOrientation.PointyTop:
                    return new Vector3(
                        radius * sqrt3 * (q + r * 0.5f),
                        0f,
                        radius * 1.5f * r);

                case HexOrientation.FlatTop:
                    return new Vector3(
                        radius * 1.5f * q,
                        0f,
                        radius * sqrt3 * (r + q * 0.5f));

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(orientation));
            }
        }

        public static Vector3 GetCorner(
            int index,
            float radius,
            HexOrientation orientation)
        {
            if (index < 0 || index >= 6)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (radius <= 0f)
                throw new ArgumentOutOfRangeException(nameof(radius));

            var offset = orientation switch
            {
                HexOrientation.PointyTop => 30f,
                HexOrientation.FlatTop => 0f,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(orientation))
            };

            var angle = (offset + index * 60f) * Mathf.Deg2Rad;

            return new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius);
        }
    }
}