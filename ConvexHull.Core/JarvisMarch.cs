using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// Jarvis march, or gift wrapping: starting from the leftmost point, the next vertex is the point q such that no
    /// point is to the right of p → q. Among collinear candidates, the farthest from p is kept, which discards the
    /// points lying on an edge.
    /// </summary>
    /// <remarks>
    /// Time Θ(nh), exactly n orientation tests per vertex: the algorithm is output-sensitive, fast when the hull has
    /// few vertices, quadratic when all the points are extreme (on a circle, for example).
    /// </remarks>
    public sealed class JarvisMarch : ConvexHullAlgorithm
    {
        /// <inheritdoc/>
        public override string Name => "JarvisMarch";

        /// <inheritdoc/>
        public override string Complexity => "Θ(nh)";

        /// <inheritdoc/>
        protected override List<Point2D> Compute(Point2D[] P)
        {
            int n = P.Length;

            int l = 0;                                              // leftmost point, lowest on ties
            for (int i = 1; i < n; i++)
            {
                if (P[i].CompareTo(P[l]) < 0)
                {
                    l = i;
                }
            }

            var H = new List<Point2D>();
            int p = l;
            do
            {
                H.Add(P[p]);
                int q = (p + 1) % n;                                // any candidate
                for (int r = 0; r < n; r++)
                {
                    int theta = Geometry.Orientation(P[p], P[q], P[r]);
                    if (theta < 0 || (theta == 0
                        && Geometry.SquaredNorm(P[r] - P[p]) > Geometry.SquaredNorm(P[q] - P[p])))
                    {
                        q = r;                                      // P[r] to the right, or farther
                    }
                }
                p = q;
            } while (p != l);
            return H;
        }
    }
}
