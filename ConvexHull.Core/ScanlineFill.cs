using System;
using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// Polygon filling by scanline: colors the pixels whose center is inside a polygon, by the even-odd rule, one line
    /// of the image at a time.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The pixel (x; y) has integer coordinates, those of its center. Each edge AB, oriented so that y_A &lt; y_B, is
    /// half-open: the line of ordinate y cuts it if and only if y_A ≤ y &lt; y_B. A
    /// vertex where the contour crosses the line is then counted once, a local minimum twice and a local maximum never,
    /// and horizontal edges vanish. On each line, the abscissas of the cuts, sorted, x_0 ≤ x_1 ≤ ⋯, delimit the
    /// intervals [x_0; x_1[, [x_2; x_3[, etc., whose pixels are colored: a pixel exactly on a left boundary is colored,
    /// a pixel exactly on a right boundary is not, so that two polygons sharing an edge share its pixels without
    /// overlap.
    /// </para>
    /// <para>
    /// The edges, sorted by first line, enter and leave a list of active edges, and the abscissa of the cut of an edge
    /// grows by k = Δx/Δy from one line to the next, as in the DDA algorithm. The active list is re-sorted by insertion
    /// at each line: the edges of a simple polygon do not cross, so the list changes order only where edges enter or
    /// leave it, and the sort takes linear time. Time O(n log n + H n_a + N), for H lines swept, at most n_a active
    /// edges per line and N pixels colored (<see cref="ScanlineFillResult"/>). The polygon may be non-simple: the
    /// result is still the even-odd rule, only the sort of the active list may take longer.
    /// </para>
    /// <para>
    /// <see cref="Fill"/> works with real coordinates. Its repeated additions of k accumulate rounding errors: a pixel
    /// whose center lies exactly on an edge may be colored or not depending on the sign of the error.
    /// <see cref="FillExact"/> is the exact variant for integer vertices, x = q + r/Δy, without any floating-point
    /// computation.
    /// </para>
    /// </remarks>
    public static class ScanlineFill
    {
        /// <summary>Name of the algorithm, for display.</summary>
        public const string Name = "ScanlineFill";

        /// <summary>Time of the algorithm.</summary>
        public const string Complexity = "O(n log n + H n_a + N)";

        /// <summary>
        /// Fills a polygon with real coordinates: calls <paramref name="setColor"/>(x, y) for each pixel (x; y) whose
        /// center is inside the polygon by the even-odd rule.
        /// </summary>
        /// <param name="P">The vertices p_0, …, p_{n−1} of the polygon, in order; the last one is joined to the first.
        /// The polygon may be non-simple; with fewer than three vertices, it has no interior.</param>
        /// <param name="setColor">Colors the pixel (x; y); the image and the color are those of the caller. Each pixel
        /// is colored once, line by line, by increasing y.</param>
        /// <returns>The sizes on which the time of the algorithm depends.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="P"/> or <paramref name="setColor"/> is null.</exception>
        /// <exception cref="ArgumentException">A coordinate is not finite.</exception>
        public static ScanlineFillResult Fill(IReadOnlyList<(double X, double Y)> P, Action<long, long> setColor)
        {
            if (P == null)
            {
                throw new ArgumentNullException(nameof(P));
            }
            if (setColor == null)
            {
                throw new ArgumentNullException(nameof(setColor));
            }
            foreach ((double x, double y) in P)
            {
                if (!double.IsFinite(x) || !double.IsFinite(y))
                {
                    throw new ArgumentException($"Vertex ({x}; {y}): the coordinates must be finite.", nameof(P));
                }
            }

            int n = P.Count;
            var E = new List<Edge>();                                       // table of the edges
            for (int i = 0; i < n; i++)
            {
                (double X, double Y) A = P[i], B = P[(i + 1) % n];
                if (A.Y > B.Y)
                {
                    (A, B) = (B, A);                                        // edge oriented upwards
                }
                if (Math.Ceiling(A.Y) < Math.Ceiling(B.Y))                  // cut by at least one line
                {
                    double k = (B.X - A.X) / (B.Y - A.Y);
                    double ys = Math.Ceiling(A.Y);
                    E.Add(new RealEdge((long)ys, (long)Math.Ceiling(B.Y), A.X + (ys - A.Y) * k, k));
                }
            }
            return Sweep(E, setColor);
        }

        /// <summary>
        /// Fills a polygon with integer vertices, exactly: calls <paramref name="setColor"/>(x, y) for each pixel
        /// (x; y) whose center, the point (s x; s y) with s = <paramref name="pixelSide"/>, is inside the polygon by the
        /// even-odd rule.
        /// </summary>
        /// <remarks>
        /// The abscissa of the cut of an edge is kept as x = q + r/Δy, with a remainder 0 ≤ r &lt; Δy: each line adds
        /// to q and r the quotient and the (non-negative) remainder of the Euclidean division of Δx by Δy, then carries
        /// one unit to q when r ≥ Δy, and ⌈x⌉ = q if r = 0, q + 1 otherwise. With a pixel side s, the abscissa in
        /// pixels is x = q + r/(s Δy), and the increment s Δx/(s Δy); for s = 1, x = q + r/Δy. With
        /// coordinates and s bounded by <see cref="Geometry.MaxCoordinate"/>, every intermediate value fits in a
        /// <see cref="long"/>, and the active edges are compared exactly on 128 bits.
        /// </remarks>
        /// <param name="P">The vertices p_0, …, p_{n−1} of the polygon, in order; the last one is joined to the first.
        /// The polygon may be non-simple; with fewer than three vertices, it has no interior.</param>
        /// <param name="setColor">Colors the pixel (x; y); the image and the color are those of the caller. Each pixel
        /// is colored once, line by line, by increasing y.</param>
        /// <param name="pixelSide">Side s of a pixel, in units of the coordinates; 1 by default.</param>
        /// <returns>The sizes on which the time of the algorithm depends.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="P"/> or <paramref name="setColor"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate, or the side of a pixel, exceeds
        /// <see cref="Geometry.MaxCoordinate"/> in absolute value, or the side of a pixel is not positive.</exception>
        public static ScanlineFillResult FillExact(IReadOnlyList<Point2D> P, Action<long, long> setColor, long pixelSide = 1)
        {
            if (P == null)
            {
                throw new ArgumentNullException(nameof(P));
            }
            if (setColor == null)
            {
                throw new ArgumentNullException(nameof(setColor));
            }
            if (pixelSide < 1 || pixelSide > Geometry.MaxCoordinate)
            {
                throw new ArgumentOutOfRangeException(nameof(pixelSide),
                    $"The side of a pixel must lie between 1 and {Geometry.MaxCoordinate}.");
            }
            foreach (Point2D p in P)
            {
                Geometry.CheckCoordinates(p, nameof(P));
            }

            long s = pixelSide;
            int n = P.Count;
            var E = new List<Edge>();                                       // table of the edges
            for (int i = 0; i < n; i++)
            {
                Point2D A = P[i], B = P[(i + 1) % n];
                if (A.Y > B.Y)
                {
                    (A, B) = (B, A);                                        // edge oriented upwards
                }
                long ys = CeilingDiv(A.Y, s), ye = CeilingDiv(B.Y, s);      // ⌈y_A⌉, ⌈y_B⌉ in pixels
                if (ys < ye)                                                // cut by at least one line
                {
                    E.Add(new ExactEdge(A, B, ys, ye, s));
                }
            }
            return Sweep(E, setColor);
        }

        /// <summary>The sweep, common to both versions.</summary>
        private static ScanlineFillResult Sweep(List<Edge> E, Action<long, long> setColor)
        {
            if (E.Count == 0)
            {
                return new ScanlineFillResult(0, 0, 0, 0);                  // the main loop does not run
            }

            E.Sort((a, b) => a.Ys.CompareTo(b.Ys));
            var L = new List<Edge>();                                       // list of the active edges
            int j = 0;
            long yMin = E[0].Ys, yMax = long.MinValue;
            foreach (Edge e in E)
            {
                yMax = Math.Max(yMax, e.Ye);
            }

            int maxActive = 0;
            long pixels = 0;
            for (long y = yMin; y < yMax; y++)
            {
                while (j < E.Count && E[j].Ys == y)
                {
                    L.Add(E[j]);
                    j++;
                }
                L.RemoveAll(e => e.Ye == y);
                InsertionSort(L);
                maxActive = Math.Max(maxActive, L.Count);

                for (int m = 0; m + 1 < L.Count; m += 2)                    // intervals [x_m; x_{m+1}[
                {
                    long xEnd = L[m + 1].CeilingX;
                    for (long x = L[m].CeilingX; x < xEnd; x++)
                    {
                        setColor(x, y);
                        pixels++;
                    }
                }
                foreach (Edge e in L)
                {
                    e.Advance();                                            // abscissa on the next line
                }
            }
            return new ScanlineFillResult(E.Count, yMax - yMin, maxActive, pixels);
        }

        /// <summary>
        /// Sorts the active edges by increasing abscissa. From one line to the next, the order changes only where
        /// edges cross or enter the list: linear time for a simple polygon.
        /// </summary>
        private static void InsertionSort(List<Edge> L)
        {
            for (int i = 1; i < L.Count; i++)
            {
                Edge e = L[i];
                int j = i - 1;
                while (j >= 0 && L[j].CompareX(e) > 0)
                {
                    L[j + 1] = L[j];
                    j--;
                }
                L[j + 1] = e;
            }
        }

        /// <summary>⌊a/b⌋ for b &gt; 0.</summary>
        private static long FloorDiv(long a, long b)
        {
            long q = a / b;
            return a % b < 0 ? q - 1 : q;
        }

        /// <summary>⌈a/b⌉ for b &gt; 0.</summary>
        private static long CeilingDiv(long a, long b) => -FloorDiv(-a, b);

        /// <summary>
        /// Edge of the table E: the quadruple (y_s, y_e, x, k): first line cut, exit line (excluded),
        /// abscissa of the cut on the current line and increment.
        /// </summary>
        private abstract class Edge
        {
            protected Edge(long ys, long ye)
            {
                Ys = ys;
                Ye = ye;
            }

            /// <summary>y_s, first line cut.</summary>
            public long Ys { get; }

            /// <summary>y_e, exit line, excluded.</summary>
            public long Ye { get; }

            /// <summary>⌈x⌉.</summary>
            public abstract long CeilingX { get; }

            /// <summary>x ← x + k: abscissa of the cut on the next line.</summary>
            public abstract void Advance();

            /// <summary>Compares the abscissas of two edges of the same kind.</summary>
            public abstract int CompareX(Edge other);
        }

        /// <summary>Edge of <see cref="Fill"/>: x and k in floating point.</summary>
        private sealed class RealEdge : Edge
        {
            private double x;
            private readonly double k;

            public RealEdge(long ys, long ye, double x, double k) : base(ys, ye)
            {
                this.x = x;
                this.k = k;
            }

            public override long CeilingX => (long)Math.Ceiling(x);

            public override void Advance() => x += k;

            public override int CompareX(Edge other) => x.CompareTo(((RealEdge)other).x);
        }

        /// <summary>
        /// Edge of <see cref="FillExact"/>: x = q + r/d in pixels, with 0 ≤ r &lt; d = s Δy, and the increment
        /// k = dq + dr/d.
        /// </summary>
        private sealed class ExactEdge : Edge
        {
            private long q, r;
            private readonly long d, dq, dr;

            /// <summary>The edge AB, with y_A &lt; y_B, cut by the lines ys to ye − 1, for pixels of side s.</summary>
            public ExactEdge(Point2D A, Point2D B, long ys, long ye, long s) : base(ys, ye)
            {
                long dx = B.X - A.X, dy = B.Y - A.Y;
                d = s * dy;
                // On line ys, of ordinate s ys: x = x_A + (s ys − y_A) Δx/Δy, that is, in pixels,
                // (x_A Δy + (s ys − y_A) Δx) / (s Δy). |x_A Δy| < 2^61 and 0 ≤ s ys − y_A < s ≤ 2^30.
                long numerator = A.X * dy + (s * ys - A.Y) * dx;
                q = FloorDiv(numerator, d);
                r = numerator - q * d;
                // Increment s Δx / (s Δy): Euclidean division of Δx by Δy, remainder scaled by s.
                dq = FloorDiv(dx, dy);
                dr = s * (dx - dq * dy);
            }

            public override long CeilingX => r == 0 ? q : q + 1;

            public override void Advance()
            {
                q += dq;
                r += dr;
                if (r >= d)
                {
                    r -= d;                                                 // carry one unit to q
                    q++;
                }
            }

            public override int CompareX(Edge other)
            {
                var o = (ExactEdge)other;
                if (q != o.q)
                {
                    return q.CompareTo(o.q);
                }
                // r/d against o.r/o.d: products below 2^122, compared on 128 bits.
                ulong high1 = Math.BigMul((ulong)r, (ulong)o.d, out ulong low1);
                ulong high2 = Math.BigMul((ulong)o.r, (ulong)d, out ulong low2);
                return high1 != high2 ? high1.CompareTo(high2) : low1.CompareTo(low2);
            }
        }
    }

    /// <summary>
    /// Sizes of a run of <see cref="ScanlineFill"/>, on which its time O(n log n + H n_a + N) depends.
    /// </summary>
    public sealed class ScanlineFillResult
    {
        internal ScanlineFillResult(int edges, long lines, int maxActiveEdges, long pixels)
        {
            Edges = edges;
            Lines = lines;
            MaxActiveEdges = maxActiveEdges;
            Pixels = pixels;
        }

        /// <summary>
        /// Size of the table E: the edges cut by at least one line. Horizontal edges, and edges lying between two
        /// consecutive lines, are left out.
        /// </summary>
        public int Edges { get; }

        /// <summary>H, number of lines swept, from the first line of the lowest edge to the last line cut.</summary>
        public long Lines { get; }

        /// <summary>n_a, largest number of active edges on a line.</summary>
        public int MaxActiveEdges { get; }

        /// <summary>N, number of pixels colored.</summary>
        public long Pixels { get; }
    }
}
