using System;
using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// Diameter of a point cloud by the rotating calipers: the largest distance between two points is reached by two
    /// antipodal vertices of the hull, which a single turn around the hull enumerates.
    /// </summary>
    /// <remarks>
    /// <para>
    /// For each edge h_i h_{i+1}, the vertex h_j farthest from the line of the edge is antipodal to both endpoints. When
    /// i increases, this vertex only moves forward counterclockwise: it is followed by a second index j, which makes at
    /// most one turn. The distance to the edge is compared, without division, through twice the area of a triangle,
    /// A_i(j) = (h_{i+1} − h_i) ⊙ (h_j − h_i), positive since the hull is counterclockwise. Time Θ(h) once the hull is
    /// known, O(n log n) with it, instead of Θ(n²) for the comparison of every pair.
    /// </para>
    /// <para>
    /// With two parallel edges, A_i(j) has two equal maxima, and the strict test A_i(j + 1) &gt; A_i(j) stops at the
    /// first one: the diagonal h_i h_j of the trapezoid is examined for the edge i, the other diagonal h_{i+1} h_{j+1}
    /// for the edge i + 1, and the diameter of four points on two parallel lines is always one of these diagonals.
    /// </para>
    /// <para>
    /// Every computation is exact on <see cref="long"/>: below <see cref="Geometry.MaxCoordinate"/>, the cross
    /// products stay below 2^63 (see <see cref="Geometry"/>), and so does a squared distance, at most 2 (2^31 − 2)².
    /// </para>
    /// </remarks>
    public static class HullDiameter
    {
        /// <summary>Name of the algorithm, for display.</summary>
        public const string Name = "Diameter";

        /// <summary>
        /// Squared diameter of a convex polygon, and two vertices that reach it.
        /// </summary>
        /// <param name="hull">
        /// The vertices h_0, …, h_{h−1} of a convex hull, counterclockwise, as returned by
        /// <see cref="ConvexHullAlgorithm.ComputeHull"/>. Usually h ≥ 3, but the result is also right for h = 1 (0)
        /// and h = 2.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="hull"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="hull"/> is empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate exceeds <see cref="Geometry.MaxCoordinate"/> in
        /// absolute value.</exception>
        public static DiameterResult Compute(IReadOnlyList<Point2D> hull)
        {
            if (hull == null)
            {
                throw new ArgumentNullException(nameof(hull));
            }
            int h = hull.Count;
            if (h == 0)
            {
                throw new ArgumentException("The diameter of an empty cloud is not defined.", nameof(hull));
            }
            foreach (Point2D p in hull)
            {
                Geometry.CheckCoordinates(p, nameof(hull));
            }

            long comparisons = 0;
            int j = 1;                                                  // indices modulo h
            long d = 0;
            Point2D a = hull[0], b = hull[0];
            for (int i = 0; i < h; i++)
            {
                Point2D hi = hull[i], next = hull[(i + 1) % h];
                Point2D edge = next - hi;
                while (true)                                            // while A_i(j + 1) > A_i(j)
                {
                    comparisons++;
                    long current = Geometry.Cross(edge, hull[j % h] - hi);
                    long following = Geometry.Cross(edge, hull[(j + 1) % h] - hi);
                    if (following <= current)
                    {
                        break;
                    }
                    j++;
                }

                Point2D hj = hull[j % h];
                long d1 = Geometry.SquaredNorm(hi - hj);
                long d2 = Geometry.SquaredNorm(next - hj);
                if (d1 > d)
                {
                    (d, a, b) = (d1, hi, hj);
                }
                if (d2 > d)
                {
                    (d, a, b) = (d2, next, hj);
                }
            }
            return new DiameterResult(d, a, b, h, comparisons);
        }

        /// <summary>
        /// Diameter of a point cloud: its hull by Andrew's algorithm (<see cref="MonotoneChain"/>), then
        /// <see cref="Compute"/>, in time O(n log n).
        /// </summary>
        /// <param name="points">The points, in any order, duplicates allowed; at least one point.</param>
        public static DiameterResult OfPoints(IReadOnlyList<Point2D> points) =>
            Compute(new MonotoneChain().ComputeHull(points));
    }

    /// <summary>Result of <see cref="HullDiameter.Compute"/>.</summary>
    public sealed class DiameterResult
    {
        internal DiameterResult(long squaredDiameter, Point2D p, Point2D q, int hullSize, long comparisons)
        {
            SquaredDiameter = squaredDiameter;
            P = p;
            Q = q;
            HullSize = hullSize;
            Comparisons = comparisons;
        }

        /// <summary>The squared diameter d, exact on integers.</summary>
        public long SquaredDiameter { get; }

        /// <summary>The diameter √d.</summary>
        public double Diameter => Math.Sqrt(SquaredDiameter);

        /// <summary>A vertex of the hull at the distance √d from <see cref="Q"/>.</summary>
        public Point2D P { get; }

        /// <summary>A vertex of the hull at the distance √d from <see cref="P"/>.</summary>
        public Point2D Q { get; }

        /// <summary>Number h of vertices of the hull.</summary>
        public int HullSize { get; }

        /// <summary>
        /// Number of tests A_i(j + 1) &gt; A_i(j): h failed tests, one per edge, plus the moves of j, fewer
        /// than 2h. Time Θ(h).
        /// </summary>
        public long Comparisons { get; }
    }
}
