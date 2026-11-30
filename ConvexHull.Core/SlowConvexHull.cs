using System.Collections.Generic;
using System.Linq;

namespace ConvexHull.Core
{
    /// <summary>
    /// Naive algorithm: a pair (p, q) is an edge of the hull, traversed counterclockwise, iff no point is to the right
    /// of p → q and the points collinear with p and q belong to [pq]. The edges are then chained through the map
    /// <c>succ</c>.
    /// </summary>
    /// <remarks>
    /// Time O(n³). The scan of the points r stops at the first one that invalidates the pair: on random points, most
    /// pairs are rejected after a few tests. Too slow in practice, it serves as a reference for the other algorithms
    /// on small clouds.
    /// </remarks>
    public sealed class SlowConvexHull : ConvexHullAlgorithm
    {
        /// <inheritdoc/>
        public override string Name => "SlowConvexHull";

        /// <inheritdoc/>
        public override string Complexity => "O(n³)";

        /// <inheritdoc/>
        protected override List<Point2D> Compute(Point2D[] P)
        {
            if (P.Length == 1)
            {
                return new List<Point2D> { P[0] }; // a single point is its own hull
            }

            var succ = new Dictionary<Point2D, Point2D>();
            foreach (Point2D p in P)
            {
                foreach (Point2D q in P)
                {
                    if (p == q)
                    {
                        continue;
                    }

                    bool valid = true;
                    foreach (Point2D r in P)
                    {
                        if (r == p || r == q)
                        {
                            continue;
                        }

                        int theta = Geometry.Orientation(p, q, r);
                        if (theta < 0 || (theta == 0 && !Geometry.OnSegment(r, p, q)))
                        {
                            valid = false;                          // r to the right, or collinear outside [pq]
                            break;
                        }
                    }

                    if (valid)
                    {
                        succ[p] = q;                                // edge p → q of the hull
                    }
                }
            }

            Point2D s = succ.Keys.First();
            var H = new List<Point2D> { s };
            Point2D current = succ[s];
            while (current != s)                                    // chaining of the edges
            {
                H.Add(current);
                current = succ[current];
            }
            return H;
        }
    }
}
