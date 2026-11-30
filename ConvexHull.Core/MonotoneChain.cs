using System;
using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// Andrew's monotone chain: after a lexicographic sort, the lower hull is built by a left-to-right scan and the
    /// upper hull by a right-to-left scan, both keeping only the strict left turns.
    /// </summary>
    /// <remarks>
    /// Time O(n log n), Θ(n) after the sort. The stack is the beginning of the array H, of height k. A good choice in
    /// practice: no angle, no particular starting point, an ordinary sort.
    /// </remarks>
    public sealed class MonotoneChain : ConvexHullAlgorithm
    {
        /// <inheritdoc/>
        public override string Name => "MonotoneChain";

        /// <inheritdoc/>
        public override string Complexity => "O(n log n)";

        /// <inheritdoc/>
        protected override List<Point2D> Compute(Point2D[] P)
        {
            int n = P.Length;
            Array.Sort(P);                                          // x increasing, then y increasing
            if (n <= 2)
            {
                return new List<Point2D>(P);
            }

            var H = new Point2D[2 * n];
            int k = 0;
            for (int i = 0; i < n; i++)                             // lower hull
            {
                while (k >= 2 && Geometry.Orientation(H[k - 2], H[k - 1], P[i]) <= 0)
                {
                    k--;
                }
                H[k] = P[i];
                k++;
            }

            int t = k + 1;
            for (int i = n - 2; i >= 0; i--)                        // upper hull
            {
                while (k >= t && Geometry.Orientation(H[k - 2], H[k - 1], P[i]) <= 0)
                {
                    k--;
                }
                H[k] = P[i];
                k++;
            }

            var hull = new List<Point2D>(k - 1);                    // H[0:k-2]: H[k-1] = P[0] is the first vertex
            for (int i = 0; i < k - 1; i++)
            {
                hull.Add(H[i]);
            }
            return hull;
        }
    }
}
