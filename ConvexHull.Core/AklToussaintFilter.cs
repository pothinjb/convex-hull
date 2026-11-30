using System;
using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// Akl and Toussaint's filter: the points extreme in eight directions form a convex polygon inscribed in the hull,
    /// and every point strictly inside this polygon can be discarded before computing the hull.
    /// </summary>
    /// <remarks>
    /// Time Θ(n): one scan finds the extreme points, then each point costs at most eight orientation tests (counted by
    /// <see cref="Geometry.OrientationCount"/>). The filter keeps every vertex of the hull, so any hull algorithm
    /// returns the same hull on the kept points as on the whole cloud. When several points are extreme in the
    /// same direction, the first one met is kept: it may lie inside an edge of the hull, which does not change the
    /// result.
    /// </remarks>
    public static class AklToussaintFilter
    {
        /// <summary>Name of the filter, for display.</summary>
        public const string Name = "AklToussaintFilter";

        /// <summary>The eight directions, in an array: the inner loop does not go through an interface.</summary>
        private static readonly Point2D[] D =
        {
            new Point2D(0, -1), new Point2D(1, -1), new Point2D(1, 0), new Point2D(1, 1),
            new Point2D(0, 1), new Point2D(-1, 1), new Point2D(-1, 0), new Point2D(-1, -1),
        };

        /// <summary>
        /// The eight directions D[0:7], counterclockwise: minimize y, then maximize x − y, x, x + y and y, then
        /// minimize x − y, x and x + y.
        /// </summary>
        public static IReadOnlyList<Point2D> Directions { get; } = Array.AsReadOnly(D);

        /// <summary>
        /// Filters a cloud: returns the points that are not strictly inside the polygon of the extreme points.
        /// </summary>
        /// <param name="points">The points, in any order, duplicates allowed. The collection is not modified.</param>
        /// <returns>The polygon of the extreme points and the kept points, in the order of the input.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="points"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate exceeds <see cref="Geometry.MaxCoordinate"/>
        /// in absolute value: the orientation tests could overflow.</exception>
        public static AklToussaintResult Apply(IReadOnlyList<Point2D> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }
            foreach (Point2D p in points)
            {
                Geometry.CheckCoordinates(p, nameof(points));
            }

            int n = points.Count;
            if (n == 0)
            {
                return new AklToussaintResult(new List<Point2D>(), new List<Point2D>());
            }

            var extreme = new Point2D[D.Length];                    // extreme[k]: farthest point seen in direction D[k]
            for (int k = 0; k < D.Length; k++)
            {
                extreme[k] = points[0];
            }
            for (int i = 1; i < n; i++)
            {
                Point2D p = points[i];
                for (int k = 0; k < D.Length; k++)
                {
                    if (Geometry.Dot(D[k], p) > Geometry.Dot(D[k], extreme[k]))
                    {
                        extreme[k] = p;
                    }
                }
            }

            // Remove the repeated points. A point extreme in several directions is extreme in every direction
            // between them, so its copies are consecutive (cyclically) and the polygon stays counterclockwise.
            var Q = new List<Point2D>(D.Length);
            foreach (Point2D q in extreme)
            {
                if (!Q.Contains(q))
                {
                    Q.Add(q);
                }
            }
            int m = Q.Count;

            // Closed polygon: C[j] = Q[j] and C[m] = Q[0], so that the edge Q[j] → Q[j+1] is C[j] → C[j+1].
            var C = new Point2D[m + 1];
            Q.CopyTo(C);
            C[m] = Q[0];

            var R = new List<Point2D>();
            for (int i = 0; i < n; i++)
            {
                Point2D p = points[i];
                if (m < 3 || !StrictlyInside(C, m, p))
                {
                    R.Add(p);                                       // not strictly inside
                }
            }
            return new AklToussaintResult(Q, R);
        }

        /// <summary>
        /// Tests whether <paramref name="p"/> is strictly to the left of every edge C[j] → C[j+1] of the closed polygon
        /// <paramref name="C"/> with m vertices, and stops at the first edge where it is not.
        /// </summary>
        private static bool StrictlyInside(Point2D[] C, int m, Point2D p)
        {
            for (int j = 0; j < m; j++)
            {
                if (Geometry.Orientation(C[j], C[j + 1], p) <= 0)
                {
                    return false;
                }
            }
            return true;
        }
    }

    /// <summary>
    /// Result of <see cref="AklToussaintFilter.Apply"/>.
    /// </summary>
    public sealed class AklToussaintResult
    {
        internal AklToussaintResult(List<Point2D> polygon, List<Point2D> kept)
        {
            Polygon = polygon;
            Kept = kept;
        }

        /// <summary>
        /// The m ≤ 8 distinct extreme points Q, counterclockwise. Nothing is filtered when m &lt; 3.
        /// </summary>
        public IReadOnlyList<Point2D> Polygon { get; }

        /// <summary>The points that are not strictly inside the polygon (R), among them every vertex of the hull.</summary>
        public List<Point2D> Kept { get; }
    }
}
