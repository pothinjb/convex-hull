using System;
using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// Graham scan: the points are sorted by angle around the lowest point p0, then scanned once with a stack, which
    /// keeps only the strict left turns.
    /// </summary>
    /// <remarks>
    /// Time O(n log n), dominated by the sort: each point is pushed once and popped at most once. The angular order
    /// needs no angle: a ≺ b iff Orientation(p0, a, b) &gt; 0, or the three points are collinear and a is closer to p0
    /// than b.
    /// </remarks>
    public sealed class GrahamScan : ConvexHullAlgorithm
    {
        /// <inheritdoc/>
        public override string Name => "GrahamScan";

        /// <inheritdoc/>
        public override string Complexity => "O(n log n)";

        /// <inheritdoc/>
        protected override List<Point2D> Compute(Point2D[] P)
        {
            int n = P.Length;

            int lowest = 0;                                         // lowest point, leftmost on ties
            for (int i = 1; i < n; i++)
            {
                if (P[i].Y < P[lowest].Y || (P[i].Y == P[lowest].Y && P[i].X < P[lowest].X))
                {
                    lowest = i;
                }
            }
            (P[0], P[lowest]) = (P[lowest], P[0]);

            Array.Sort(P, 1, n - 1, new AngularOrder(P[0]));

            var S = new List<Point2D>(n);                           // stack, top at the end
            S.Add(P[0]);
            for (int i = 1; i < n; i++)
            {
                while (S.Count >= 2                                 // next-to-top and top of the stack
                    && Geometry.Orientation(S[S.Count - 2], S[S.Count - 1], P[i]) <= 0)
                {
                    S.RemoveAt(S.Count - 1);                        // no left turn
                }
                S.Add(P[i]);
            }
            return S;                                               // bottom to top: counterclockwise from p0
        }

        /// <summary>Angular order ≺ around p0, ties broken by distance.</summary>
        private sealed class AngularOrder : IComparer<Point2D>
        {
            private readonly Point2D p0;

            public AngularOrder(Point2D p0) => this.p0 = p0;

            public int Compare(Point2D a, Point2D b)
            {
                int theta = Geometry.Orientation(p0, a, b);
                if (theta != 0)
                {
                    return -theta; // b to the left of p0 → a: a comes first
                }
                return Geometry.SquaredNorm(a - p0).CompareTo(Geometry.SquaredNorm(b - p0));
            }
        }
    }
}
