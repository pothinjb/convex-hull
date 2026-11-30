using System;
using System.Collections.Generic;
using System.Linq;
using ConvexHull.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConvexHull.Tests
{
    /// <summary>
    /// Polygon filling by scanline: a heptagon with real vertices, comparison with a direct even-odd test of every
    /// pixel on random polygons, half-open convention, polygons sharing edges, degenerate polygons.
    /// </summary>
    [TestClass]
    public class ScanlineFillTests
    {
        /// <summary>A non-convex heptagon with real vertices.</summary>
        private static readonly (double X, double Y)[] Heptagon =
        {
            (1, 1), (6, 2), (10, 1), (9.5, 6), (6.5, 4), (5, 8), (2, 5),
        };

        private static Point2D[] Points(params long[] xy) =>
            Enumerable.Range(0, xy.Length / 2).Select(i => new Point2D(xy[2 * i], xy[2 * i + 1])).ToArray();

        /// <summary>Pixels colored by <see cref="ScanlineFill.Fill"/>, in the order of the calls.</summary>
        private static List<Point2D> Fill(IReadOnlyList<(double X, double Y)> P, out ScanlineFillResult result)
        {
            var pixels = new List<Point2D>();
            result = ScanlineFill.Fill(P, (x, y) => pixels.Add(new Point2D(x, y)));
            Assert.AreEqual(result.Pixels, pixels.Count);
            return pixels;
        }

        private static List<Point2D> Fill(IReadOnlyList<(double X, double Y)> P) => Fill(P, out _);

        /// <summary>Pixels colored by <see cref="ScanlineFill.FillExact"/>, in the order of the calls.</summary>
        private static List<Point2D> FillExact(IReadOnlyList<Point2D> P, long s, out ScanlineFillResult result)
        {
            var pixels = new List<Point2D>();
            result = ScanlineFill.FillExact(P, (x, y) => pixels.Add(new Point2D(x, y)), s);
            Assert.AreEqual(result.Pixels, pixels.Count);
            return pixels;
        }

        private static List<Point2D> FillExact(IReadOnlyList<Point2D> P, long s = 1) => FillExact(P, s, out _);

        private static (double X, double Y)[] ToReal(IEnumerable<Point2D> P) => P.Select(p => ((double)p.X, (double)p.Y)).ToArray();

        /// <summary>Checks that each pixel is colored once, line by line, by increasing y.</summary>
        private static void AssertOrder(List<Point2D> pixels, string message)
        {
            Assert.AreEqual(pixels.Count, pixels.Distinct().Count(), $"{message}: a pixel is colored twice.");
            for (int i = 1; i < pixels.Count; i++)
            {
                Assert.IsTrue(pixels[i - 1].Y <= pixels[i].Y, $"{message}: lines not in increasing order.");
            }
        }

        private static void AssertSamePixels(IEnumerable<Point2D> expected, IEnumerable<Point2D> actual, string message)
        {
            var e = new HashSet<Point2D>(expected);
            var a = new HashSet<Point2D>(actual);
            if (!e.SetEquals(a))
            {
                Assert.Fail($"{message}: missing {string.Join(" ", e.Except(a).Take(10))}, "
                    + $"extra {string.Join(" ", a.Except(e).Take(10))}");
            }
        }

        /// <summary>
        /// Direct even-odd test of every pixel near a polygon with real coordinates: the center (x; y) is inside if
        /// the number of edges AB, y_A ≤ y &lt; y_B, cut at an abscissa at most x is odd.
        /// </summary>
        private static HashSet<Point2D> EvenOdd(IReadOnlyList<(double X, double Y)> P)
        {
            var inside = new HashSet<Point2D>();
            if (P.Count == 0)
            {
                return inside;
            }
            long xMin = (long)Math.Floor(P.Min(p => p.X)) - 1, xMax = (long)Math.Ceiling(P.Max(p => p.X)) + 1;
            long yMin = (long)Math.Floor(P.Min(p => p.Y)) - 1, yMax = (long)Math.Ceiling(P.Max(p => p.Y)) + 1;
            for (long y = yMin; y <= yMax; y++)
            {
                for (long x = xMin; x <= xMax; x++)
                {
                    int count = 0;
                    for (int i = 0; i < P.Count; i++)
                    {
                        (double X, double Y) A = P[i], B = P[(i + 1) % P.Count];
                        if (A.Y > B.Y)
                        {
                            (A, B) = (B, A);
                        }
                        if (A.Y <= y && y < B.Y && A.X + (y - A.Y) * (B.X - A.X) / (B.Y - A.Y) <= x)
                        {
                            count++;
                        }
                    }
                    if (count % 2 == 1)
                    {
                        inside.Add(new Point2D(x, y));
                    }
                }
            }
            return inside;
        }

        /// <summary>
        /// Exact even-odd test of every pixel of side s near a polygon with integer vertices: the center (s x; s y) is
        /// inside if the number of edges AB, y_A ≤ s y &lt; y_B, cut at an abscissa at most s x is odd.
        /// </summary>
        private static HashSet<Point2D> EvenOddExact(IReadOnlyList<Point2D> P, long s)
        {
            var inside = new HashSet<Point2D>();
            if (P.Count == 0)
            {
                return inside;
            }
            long xMin = P.Min(p => p.X) / s - 2, xMax = P.Max(p => p.X) / s + 2;
            long yMin = P.Min(p => p.Y) / s - 2, yMax = P.Max(p => p.Y) / s + 2;
            for (long y = yMin; y <= yMax; y++)
            {
                for (long x = xMin; x <= xMax; x++)
                {
                    long cx = s * x, cy = s * y;
                    int count = 0;
                    for (int i = 0; i < P.Count; i++)
                    {
                        Point2D A = P[i], B = P[(i + 1) % P.Count];
                        if (A.Y > B.Y)
                        {
                            (A, B) = (B, A);
                        }
                        // x_A + (cy − y_A) Δx/Δy ≤ cx, multiplied by Δy > 0.
                        if (A.Y <= cy && cy < B.Y && checked((A.X - cx) * (B.Y - A.Y) + (cy - A.Y) * (B.X - A.X)) <= 0)
                        {
                            count++;
                        }
                    }
                    if (count % 2 == 1)
                    {
                        inside.Add(new Point2D(x, y));
                    }
                }
            }
            return inside;
        }

        [TestMethod]
        public void HeptagonPixels()
        {
            // Lines 2 to 4: [x_0; x_1[ with x_0 on edge p6p0 and x_1 on edge p2p3; line 5: x_0 = 2, x_1 = 6.125,
            // x_2 = 8, x_3 = 9.6; line 1 cuts the contour at x = 1, 1, 10, 10, two empty intervals.
            var expected = new List<Point2D>();
            for (long y = 2; y <= 4; y++)
            {
                for (long x = 2; x <= 9; x++)
                {
                    expected.Add(new Point2D(x, y));
                }
            }
            expected.AddRange(Points(2, 5, 3, 5, 4, 5, 5, 5, 6, 5, 8, 5, 9, 5, 3, 6, 4, 6, 5, 6, 4, 7, 5, 7));

            List<Point2D> pixels = Fill(Heptagon, out ScanlineFillResult result);
            CollectionAssert.AreEqual(expected, pixels);
            Assert.AreEqual(7, result.Edges);
            Assert.AreEqual(7, result.Lines, "lines 1 to 7");
            Assert.AreEqual(4, result.MaxActiveEdges, "lines 1 and 5");
            Assert.AreEqual(36, result.Pixels);

            // The same polygon, doubled to have integer vertices, with pixels of side 2: the same pixels.
            Point2D[] doubled = Heptagon.Select(p => new Point2D((long)(2 * p.X), (long)(2 * p.Y))).ToArray();
            CollectionAssert.AreEqual(expected, FillExact(doubled, 2, out ScanlineFillResult exact));
            Assert.AreEqual(result.Edges, exact.Edges);
            Assert.AreEqual(result.Lines, exact.Lines);
            Assert.AreEqual(result.MaxActiveEdges, exact.MaxActiveEdges);
        }

        [TestMethod]
        public void HalfOpenConvention()
        {
            // Rectangle [0; 4] × [0; 3]: the left and bottom sides are colored, the right and top sides are not, and
            // the number of pixels is the area.
            Point2D[] rectangle = Points(0, 0, 4, 0, 4, 3, 0, 3);
            var expected = new List<Point2D>();
            for (long y = 0; y < 3; y++)
            {
                for (long x = 0; x < 4; x++)
                {
                    expected.Add(new Point2D(x, y));
                }
            }
            CollectionAssert.AreEqual(expected, FillExact(rectangle, 1, out ScanlineFillResult result));
            CollectionAssert.AreEqual(expected, Fill(ToReal(rectangle)));
            Assert.AreEqual(2, result.Edges, "the horizontal sides vanish");
            Assert.AreEqual(3, result.Lines);
            Assert.AreEqual(2, result.MaxActiveEdges);

            // The clockwise rectangle, starting elsewhere: the same pixels.
            CollectionAssert.AreEqual(expected, FillExact(Points(4, 3, 4, 0, 0, 0, 0, 3)));
        }

        [TestMethod]
        public void VerticesOnTheLines()
        {
            // Diamond whose four vertices lie on pixel centers. The bottom vertex, a local minimum, gives two equal
            // cuts, hence an empty interval; the top one, a local maximum, cuts no line. The left vertex, where the
            // contour crosses the line, is a left boundary and is colored; the right one is not.
            Point2D[] diamond = Points(0, -3, 3, 0, 0, 3, -3, 0);
            HashSet<Point2D> pixels = new HashSet<Point2D>(FillExact(diamond));
            Assert.IsFalse(pixels.Contains(new Point2D(0, -3)));
            Assert.IsFalse(pixels.Contains(new Point2D(0, 3)));
            Assert.IsTrue(pixels.Contains(new Point2D(-3, 0)));
            Assert.IsFalse(pixels.Contains(new Point2D(3, 0)));
            Assert.AreEqual(18, pixels.Count, "the area of the diamond");
            AssertSamePixels(pixels, Fill(ToReal(diamond)), "floating point");
        }

        [TestMethod]
        public void RandomRealPolygonsFollowTheEvenOddRule()
        {
            // Random polygons, most of them non-simple; with real coordinates, no pixel center lies on an edge.
            var random = new Random(1);
            for (int t = 0; t < 400; t++)
            {
                int n = random.Next(3, 20);
                var P = new (double X, double Y)[n];
                for (int i = 0; i < n; i++)
                {
                    P[i] = (30 * random.NextDouble() - 15, 30 * random.NextDouble() - 15);
                }
                List<Point2D> pixels = Fill(P);
                AssertOrder(pixels, $"polygon {t}");
                AssertSamePixels(EvenOdd(P), pixels, $"polygon {t}");
            }
        }

        [TestMethod]
        public void RandomIntegerPolygonsFollowTheEvenOddRuleExactly()
        {
            // Small grids: many pixel centers lie on edges and many vertices on lines, for every side of the pixels.
            var random = new Random(2);
            foreach (long s in new long[] { 1, 2, 3, 7 })
            {
                for (int t = 0; t < 300; t++)
                {
                    int n = random.Next(3, 13);
                    int side = random.Next(2, 40);
                    var P = new Point2D[n];
                    for (int i = 0; i < n; i++)
                    {
                        P[i] = new Point2D(random.Next(-side, side + 1), random.Next(-side, side + 1));
                    }
                    List<Point2D> pixels = FillExact(P, s);
                    AssertOrder(pixels, $"s = {s}, polygon {t}");
                    AssertSamePixels(EvenOddExact(P, s), pixels, $"s = {s}, polygon {t}: {string.Join(" ", P)}");
                }
            }
        }

        [TestMethod]
        public void LargeCoordinatesAreExact()
        {
            // A triangle with coordinates near the bound, and pixels of side 2^20: the numerators of the exact version
            // reach 2^61, and the comparisons of the active edges exceed 64 bits.
            long M = Geometry.MaxCoordinate, s = 1L << 20;
            Point2D[] P = { new Point2D(-M, -M), new Point2D(M, -M + 3 * s), new Point2D(M - 7, M) };
            AssertSamePixels(EvenOddExact(P, s), FillExact(P, s), "large triangle");
        }

        [TestMethod]
        public void SamplePolygons()
        {
            foreach (long s in new long[] { 1, 2, 5 })
            {
                AssertSamePixels(EvenOddExact(PointClouds.HandContour(), s), FillExact(PointClouds.HandContour(), s), $"hand, s = {s}");
                AssertSamePixels(EvenOddExact(PointClouds.SampleCloudHull(), s), FillExact(PointClouds.SampleCloudHull(), s),
                    $"hull, s = {s}");
            }

            // Hull of the sample cloud: 49 pixels for an area of 49.5.
            Assert.AreEqual(49, FillExact(PointClouds.SampleCloudHull()).Count);
        }

        [TestMethod]
        public void FloatingPointErrorsOnTheHandContour()
        {
            // The rounding errors of the floating-point version: on the contour of the hand, edges of slopes such as
            // Δx/Δy = −1/3 pass through pixel centers, which the repeated additions of k move to one side or the other.
            // Every pixel that differs from the exact version has its center on an edge.
            Point2D[] hand = PointClouds.HandContour();
            var exact = new HashSet<Point2D>(FillExact(hand));
            var approximate = new HashSet<Point2D>(Fill(ToReal(hand)));
            approximate.SymmetricExceptWith(exact);
            Assert.AreNotEqual(0, approximate.Count);
            foreach (Point2D p in approximate)
            {
                bool onEdge = false;
                for (int i = 0; i < hand.Length; i++)
                {
                    Point2D a = hand[i], b = hand[(i + 1) % hand.Length];
                    onEdge |= Geometry.Cross(b - a, p - a) == 0 && Geometry.OnSegment(p, a, b);
                }
                Assert.IsTrue(onEdge, $"pixel {p}");
            }
        }

        [TestMethod]
        public void AdjacentPolygonsShareTheirPixels()
        {
            // A square cut into two polygons by a broken line, and a fan of triangles around a center: every pixel of
            // the square is colored by exactly one polygon, with both versions, since a shared edge is processed in
            // the same direction by its two polygons.
            Point2D[] square = Points(0, 0, 12, 0, 12, 12, 0, 12);
            Point2D[][] pieces =
            {
                Points(0, 0, 3, 9, 12, 12, 0, 12),
                Points(0, 0, 12, 0, 12, 12, 3, 9),
            };
            Point2D c = new Point2D(5, 7);
            Point2D[] rim = Points(0, 0, 4, 0, 12, 0, 12, 5, 12, 12, 7, 12, 0, 12, 0, 3);
            Point2D[][] fan = Enumerable.Range(0, rim.Length).Select(i => new[] { c, rim[i], rim[(i + 1) % rim.Length] }).ToArray();

            foreach (Point2D[][] partition in new[] { pieces, fan })
            {
                var exact = partition.SelectMany(P => FillExact(P)).ToList();
                var approximate = partition.SelectMany(P => Fill(ToReal(P))).ToList();
                Assert.AreEqual(144, exact.Count, "no overlap");
                Assert.AreEqual(144, approximate.Count, "no overlap");
                AssertSamePixels(FillExact(square), exact, "no gap");
                AssertSamePixels(FillExact(square), approximate, "no gap");
            }
        }

        [TestMethod]
        public void Pentagram()
        {
            // Non-simple polygon: the contour turns twice around the center, which is outside by the even-odd rule.
            Point2D[] star = Points(0, 10, 6, -8, -10, 3, 10, 3, -6, -8);
            var pixels = new HashSet<Point2D>(FillExact(star));
            Assert.IsFalse(pixels.Contains(new Point2D(0, 0)));
            Assert.IsTrue(pixels.Contains(new Point2D(0, 7)));
            Assert.IsTrue(pixels.Contains(new Point2D(-6, 2)));
            AssertSamePixels(EvenOddExact(star, 1), pixels, "pentagram");
        }

        [TestMethod]
        public void DegenerateCases()
        {
            ScanlineFillResult result;
            Assert.AreEqual(0, FillExact(Points(), 1, out result).Count);
            Assert.AreEqual(0, result.Lines);
            Assert.AreEqual(0, FillExact(Points(3, 4)).Count);
            Assert.AreEqual(0, FillExact(Points(0, 0, 5, 7)).Count, "segment: twice the same edge");
            Assert.AreEqual(0, FillExact(Points(0, 2, 5, 2, 9, 2), 1, out result).Count, "flat polygon");
            Assert.AreEqual(0, result.Edges);
            Assert.AreEqual(0, FillExact(Points(0, 0, 4, 4, 8, 8)).Count, "collinear vertices");
            Assert.AreEqual(0, Fill(new[] { (0.0, 0.2), (5.0, 0.3), (2.0, 0.9) }, out result).Count, "between two lines");
            Assert.AreEqual(0, result.Edges);
            Assert.AreEqual(0, Fill(Array.Empty<(double, double)>()).Count);

            // Triangle smaller than a pixel, around a center: one pixel.
            CollectionAssert.AreEqual(Points(1, 1), Fill(new[] { (0.9, 0.9), (1.2, 0.9), (1.0, 1.1) }));
        }

        [TestMethod]
        public void InvalidArguments()
        {
            Action<long, long> ignore = (x, y) => { };
            Assert.ThrowsException<ArgumentNullException>(() => ScanlineFill.Fill(null, ignore));
            Assert.ThrowsException<ArgumentNullException>(() => ScanlineFill.Fill(Heptagon, null));
            Assert.ThrowsException<ArgumentException>(() => ScanlineFill.Fill(new[] { (0.0, 0.0), (double.NaN, 1.0), (1.0, 1.0) }, ignore));
            Assert.ThrowsException<ArgumentNullException>(() => ScanlineFill.FillExact(null, ignore));
            Assert.ThrowsException<ArgumentNullException>(() => ScanlineFill.FillExact(Points(0, 0), null));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => ScanlineFill.FillExact(Points(0, 0, 1, 1, 0, 1), ignore, 0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => ScanlineFill.FillExact(Points(0, 0, Geometry.MaxCoordinate + 1, 0, 0, 1), ignore));
        }
    }
}
