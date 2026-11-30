using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// QuickHull: the chord between the first and the last point in lexicographic order splits the points in two
    /// groups. In the group to the right of a chord p → q, the point c farthest from the line (pq) is a vertex; the
    /// points of the triangle pcq are discarded, and the two chords p → c and c → q are processed recursively.
    /// </summary>
    /// <remarks>
    /// Time O(n log n) on average, O(n²) in the worst case, like quicksort. The recursion depth can reach h, the
    /// number of vertices, when the splits are unbalanced.
    /// </remarks>
    public sealed class QuickHull : ConvexHullAlgorithm
    {
        /// <inheritdoc/>
        public override string Name => "QuickHull";

        /// <inheritdoc/>
        public override string Complexity => "O(n log n) on average, O(n²) worst case";

        /// <inheritdoc/>
        protected override List<Point2D> Compute(Point2D[] P)
        {
            Point2D a = P[0];                                       // first and last points
            Point2D b = P[0];                                       // in lexicographic order
            foreach (Point2D p in P)
            {
                if (p.CompareTo(a) < 0)
                {
                    a = p;
                }
                if (p.CompareTo(b) > 0)
                {
                    b = p;
                }
            }

            var H = new List<Point2D> { a };
            if (a == b)
            {
                return H;                                           // a single point
            }

            HullSide(P, a, b, H);                                   // (a) ⁀ HullSide(P, a, b) ⁀ (b) ⁀ HullSide(P, b, a)
            H.Add(b);
            HullSide(P, b, a, H);
            return H;
        }

        /// <summary>
        /// Appends to <paramref name="H"/> the vertices of the hull that are strictly to the right of p → q, from p
        /// to q, by appending to a single list instead of concatenating lists.
        /// </summary>
        private static void HullSide(IReadOnlyList<Point2D> S, Point2D p, Point2D q, List<Point2D> H)
        {
            var S1 = new List<Point2D>();                           // S' = points strictly to the right
            foreach (Point2D r in S)
            {
                if (Geometry.Orientation(p, q, r) < 0)
                {
                    S1.Add(r);
                }
            }
            if (S1.Count == 0)
            {
                return;
            }

            // c maximizes (r − p) ⊙ (q − p), proportional to the distance to (pq); on ties, the first one in
            // the direction p → q, i.e. the one with the smallest projection on q − p.
            Point2D pq = q - p;
            Point2D c = S1[0];
            long cDistance = Geometry.Cross(c - p, pq);
            long cProjection = Geometry.Dot(c - p, pq);
            for (int i = 1; i < S1.Count; i++)
            {
                Point2D r = S1[i];
                long distance = Geometry.Cross(r - p, pq);
                long projection = Geometry.Dot(r - p, pq);
                if (distance > cDistance || (distance == cDistance && projection < cProjection))
                {
                    c = r;
                    cDistance = distance;
                    cProjection = projection;
                }
            }

            HullSide(S1, p, c, H);
            H.Add(c);
            HullSide(S1, c, q, H);
        }
    }
}
