using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// Melkman's algorithm: hull of the vertices of a simple polygonal line, taken in the order of the line, in linear
    /// time and without sorting.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The hull of the vertices already seen is kept in a double-ended queue D[b:t], cut at the last vertex added:
    /// D[b] = D[t]. Since the line does not cross itself, it can only leave the hull through one of the two edges that
    /// touch D[b]: two orientation tests decide whether a new vertex is ignored, and if it is not, it is added at both
    /// ends after removing, as in Graham's scan, the vertices that no longer make a strict left turn with it. Each
    /// vertex is added and removed at most once at each end: time Θ(n). The vertices after the current one are never
    /// used, so a line can be processed while it is drawn.
    /// </para>
    /// <para>
    /// The points must be the vertices of a simple polygonal line (<see cref="Polyline.IsSimple"/>), in their order
    /// along the line: two non-consecutive segments have no common point, and two consecutive segments share only
    /// their common endpoint. On any other input, the algorithm may ignore a point outside the hull and return a wrong
    /// result; this is why it is not part of <see cref="ConvexHullAlgorithms.All"/>. The returned polygon is always
    /// convex, counterclockwise, with vertices taken from the input.
    /// </para>
    /// </remarks>
    public sealed class MelkmanHull : ConvexHullAlgorithm
    {
        /// <inheritdoc/>
        public override string Name => "MelkmanHull";

        /// <inheritdoc/>
        public override string Complexity => "Θ(n), simple polygonal line only";

        /// <inheritdoc/>
        protected override List<Point2D> Compute(Point2D[] P)
        {
            int n = P.Length;
            if (n == 1)
            {
                return new List<Point2D> { P[0] };                  // a single point is its own hull
            }

            int k = 2;
            while (k < n && Geometry.Orientation(P[0], P[k - 1], P[k]) == 0)
            {
                k++;                                                // collinear start
            }
            if (k == n)
            {
                return new List<Point2D> { P[0], P[n - 1] };        // all the vertices collinear
            }

            var D = new Point2D[2 * n + 1];
            int b = n;
            int t = n + 3;
            if (Geometry.Orientation(P[0], P[k - 1], P[k]) > 0)
            {
                D[b] = P[k];                                        // triangle cut at P[k]
                D[b + 1] = P[0];
                D[b + 2] = P[k - 1];
                D[b + 3] = P[k];
            }
            else
            {
                D[b] = P[k];
                D[b + 1] = P[k - 1];
                D[b + 2] = P[0];
                D[b + 3] = P[k];
            }

            for (int i = k + 1; i < n; i++)
            {
                int thetaT = Geometry.Orientation(D[t - 1], D[t], P[i]);    // arriving edge
                int thetaB = Geometry.Orientation(D[b], D[b + 1], P[i]);    // departing edge
                if (thetaT < 0 || thetaB < 0)                       // P[i] outside the hull
                {
                    while (Geometry.Orientation(D[t - 1], D[t], P[i]) <= 0)
                    {
                        t--;                                        // removal at the top
                    }
                    t++;
                    D[t] = P[i];
                    while (Geometry.Orientation(D[b], D[b + 1], P[i]) <= 0)
                    {
                        b++;                                        // removal at the base
                    }
                    b--;
                    D[b] = P[i];
                }
            }

            var hull = new List<Point2D>(t - b);                    // D[b:t-1], since D[t] = D[b]
            for (int i = b; i < t; i++)
            {
                hull.Add(D[i]);
            }
            return hull;
        }
    }
}
