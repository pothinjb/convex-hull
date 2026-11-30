using System.Collections.Generic;
using System.Linq;
using ConvexHull.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConvexHull.Tests
{
    /// <summary>
    /// Checks the conventions of <see cref="ConvexHullAlgorithm"/> on a computed hull, independently of any algorithm.
    /// </summary>
    internal static class HullAssert
    {
        /// <summary>
        /// Asserts that <paramref name="hull"/> is the convex hull of <paramref name="points"/> (distinct): its
        /// vertices are input points, every turn is a strict left turn (counterclockwise, no collinear vertex), and no
        /// point is to the right of an edge or collinear with it outside the segment.
        /// </summary>
        public static void IsConvexHullOf(IReadOnlyList<Point2D> hull, IReadOnlyList<Point2D> points, string message)
        {
            var set = new HashSet<Point2D>(points);
            Assert.IsTrue(hull.All(set.Contains), $"{message}: a vertex is not an input point.");
            Assert.AreEqual(hull.Count, hull.Distinct().Count(), $"{message}: a vertex is repeated.");

            int h = hull.Count;
            if (h == 0)
            {
                Assert.AreEqual(0, points.Count, $"{message}: empty hull.");
                return;
            }
            if (h <= 2)
            {
                // A single point, or a segment: all the points lie on [h0 h1].
                Assert.AreEqual(points.Count == 1 ? 1 : 2, h, $"{message}: wrong number of vertices.");
                foreach (Point2D r in points)
                {
                    Assert.IsTrue(Geometry.Orientation(hull[0], hull[h - 1], r) == 0
                        && Geometry.OnSegment(r, hull[0], hull[h - 1]), $"{message}: {r} outside the segment.");
                }
                return;
            }

            for (int i = 0; i < h; i++)
            {
                Point2D p = hull[i], q = hull[(i + 1) % h], s = hull[(i + 2) % h];
                Assert.AreEqual(1, Geometry.Orientation(p, q, s), $"{message}: no strict left turn at {q}.");
                foreach (Point2D r in points)
                {
                    int theta = Geometry.Orientation(p, q, r);
                    Assert.IsTrue(theta > 0 || (theta == 0 && Geometry.OnSegment(r, p, q)),
                        $"{message}: {r} is outside the hull, beyond the edge {p} → {q}.");
                }
            }
        }
    }
}
