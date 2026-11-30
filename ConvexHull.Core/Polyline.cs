using System;
using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// Polygonal lines: the points of a list joined in their order, P[0] → P[1] → ⋯ → P[n−1].
    /// </summary>
    public static class Polyline
    {
        /// <summary>
        /// Tests whether the polygonal line is simple: it neither crosses nor touches itself, that is, two
        /// non-consecutive segments have no common point, and two consecutive segments share only their common
        /// endpoint. The input of <see cref="MelkmanHull"/> must be simple.
        /// </summary>
        /// <remarks>
        /// Exact on integer coordinates bounded by <see cref="Geometry.MaxCoordinate"/>. Time O(n²): every pair of
        /// segments is tested. The tests are not counted in <see cref="Geometry.OrientationCount"/>.
        /// </remarks>
        /// <param name="points">The vertices of the line, in order. A line of zero or one point is simple.</param>
        /// <exception cref="ArgumentNullException"><paramref name="points"/> is null.</exception>
        public static bool IsSimple(IReadOnlyList<Point2D> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            int n = points.Count;
            for (int i = 0; i + 1 < n; i++)
            {
                if (points[i] == points[i + 1])
                {
                    return false; // empty segment: the line touches itself
                }
            }

            // Consecutive segments: they overlap if the line turns back on itself.
            for (int i = 0; i + 2 < n; i++)
            {
                Point2D u = points[i + 1] - points[i], v = points[i + 2] - points[i + 1];
                if (Geometry.Cross(u, v) == 0 && Geometry.Dot(u, v) < 0)
                {
                    return false;
                }
            }

            // Non-consecutive segments: no common point at all.
            for (int i = 0; i + 1 < n; i++)
            {
                Point2D a = points[i], b = points[i + 1];
                long minX = Math.Min(a.X, b.X), maxX = Math.Max(a.X, b.X);
                long minY = Math.Min(a.Y, b.Y), maxY = Math.Max(a.Y, b.Y);
                for (int j = i + 2; j + 1 < n; j++)
                {
                    Point2D c = points[j], d = points[j + 1];
                    if (Math.Max(c.X, d.X) < minX || Math.Min(c.X, d.X) > maxX
                        || Math.Max(c.Y, d.Y) < minY || Math.Min(c.Y, d.Y) > maxY)
                    {
                        continue; // disjoint bounding boxes
                    }
                    if (SegmentsIntersect(a, b, c, d))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>Tests whether the closed segments [ab] and [cd] have a common point.</summary>
        private static bool SegmentsIntersect(Point2D a, Point2D b, Point2D c, Point2D d)
        {
            int d1 = Math.Sign(Geometry.Cross(d - c, a - c));
            int d2 = Math.Sign(Geometry.Cross(d - c, b - c));
            int d3 = Math.Sign(Geometry.Cross(b - a, c - a));
            int d4 = Math.Sign(Geometry.Cross(b - a, d - a));
            if (d1 * d2 < 0 && d3 * d4 < 0)
            {
                return true; // proper crossing
            }
            return (d1 == 0 && Geometry.OnSegment(a, c, d)) || (d2 == 0 && Geometry.OnSegment(b, c, d))
                || (d3 == 0 && Geometry.OnSegment(c, a, b)) || (d4 == 0 && Geometry.OnSegment(d, a, b));
        }
    }
}
