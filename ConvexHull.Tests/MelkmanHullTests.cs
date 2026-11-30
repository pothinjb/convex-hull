using System;
using System.Collections.Generic;
using System.Linq;
using ConvexHull.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConvexHull.Tests
{
    /// <summary>
    /// Melkman's algorithm on simple polygonal lines: step-by-step example, contour of the hand, random lines, every
    /// short line of a small grid; and the simplicity test it relies on.
    /// </summary>
    [TestClass]
    public class MelkmanHullTests
    {
        private const long R = 1_000_000;

        private static readonly MelkmanHull Melkman = new MelkmanHull();

        private static Point2D[] Points(params long[] xy) =>
            Enumerable.Range(0, xy.Length / 2).Select(i => new Point2D(xy[2 * i], xy[2 * i + 1])).ToArray();

        /// <summary>Checks that the line is simple and that Melkman's hull is the hull of its vertices.</summary>
        private static void AssertHullOfSimpleLine(IReadOnlyList<Point2D> line, string message)
        {
            Assert.IsTrue(Polyline.IsSimple(line), $"{message}: the line is not simple.");
            List<Point2D> hull = Melkman.ComputeHull(line);
            HullAssert.IsConvexHullOf(hull, line, message);
            Assert.IsTrue(ConvexHullAlgorithms.SameHull(new MonotoneChain().ComputeHull(line), hull), message);
        }

        [TestMethod]
        public void MelkmanExample()
        {
            // Final queue (P[5], P[4], P[0], P[1], P[5]): the hull starts at the last vertex added.
            CollectionAssert.AreEqual(PointClouds.MelkmanExampleHull(), Melkman.ComputeHull(PointClouds.MelkmanExample()));
        }

        [TestMethod]
        public void HandContour()
        {
            // n = 44 vertices, h = 14.
            Point2D[] contour = PointClouds.HandContour();
            Assert.AreEqual(44, contour.Length);
            AssertHullOfSimpleLine(contour, "hand");
            List<Point2D> hull = Melkman.ComputeHull(contour);
            Assert.AreEqual(14, hull.Count);
            Assert.IsTrue(ConvexHullAlgorithms.SameHull(PointClouds.HandContourHull(), hull), string.Join(", ", hull));
        }

        [TestMethod]
        public void SmallCases()
        {
            Assert.AreEqual(0, Melkman.ComputeHull(Points()).Count);
            CollectionAssert.AreEqual(Points(5, -7), Melkman.ComputeHull(Points(5, -7)));
            CollectionAssert.AreEqual(Points(3, 1, -2, 4), Melkman.ComputeHull(Points(3, 1, -2, 4)));
            // Three vertices: the triangle, cut at P[2], counterclockwise whatever the turn of the line.
            CollectionAssert.AreEqual(Points(4, 0, 1, 2, 0, 0), Melkman.ComputeHull(Points(0, 0, 1, 2, 4, 0)));
            CollectionAssert.AreEqual(Points(4, 0, 1, 2, 0, 0), Melkman.ComputeHull(Points(1, 2, 0, 0, 4, 0)));
        }

        [TestMethod]
        public void CollinearLines()
        {
            // A simple line on a straight line is monotone: its ends are the two vertices of the hull.
            CollectionAssert.AreEqual(Points(0, 0, 4, 4), Melkman.ComputeHull(Points(0, 0, 1, 1, 2, 2, 3, 3, 4, 4)));
            CollectionAssert.AreEqual(Points(7, 5, 0, 5), Melkman.ComputeHull(Points(7, 5, 3, 5, 2, 5, 0, 5)));
        }

        [TestMethod]
        public void CollinearStart()
        {
            // P[1] and P[2] lie on [P[0] P[3]]: the first triangle is P[0], P[3], P[4], cut at P[4].
            Point2D[] line = Points(0, 0, 1, 0, 2, 0, 3, 0, 3, 2, 0, 2);
            CollectionAssert.AreEqual(Points(3, 2, 0, 0, 3, 0), Melkman.ComputeHull(line.Take(5).ToArray()));
            AssertHullOfSimpleLine(line, "collinear start");
        }

        [TestMethod]
        public void PointsOnTheEdgesAreNotVertices()
        {
            // The line goes around a square, through the middles of its sides, then inside.
            AssertHullOfSimpleLine(Points(0, 0, 2, 0, 4, 0, 4, 2, 4, 4, 2, 4, 0, 4, 0, 2, 1, 1, 2, 2), "square");
        }

        [TestMethod]
        public void SelfCrossingLineMissesAVertex()
        {
            // The segment (0;3) → (3;0) crosses (0;0) → (1;3): the line leaves the triangle through a side that
            // Melkman's algorithm does not test, and (3;0), a vertex of the hull, is ignored.
            Point2D[] line = Points(0, 0, 1, 3, 0, 3, 3, 0);
            Assert.IsFalse(Polyline.IsSimple(line));
            CollectionAssert.AreEqual(Points(0, 3, 0, 0, 1, 3), Melkman.ComputeHull(line));
            Assert.AreEqual(4, new MonotoneChain().ComputeHull(line).Count);
        }

        public static IEnumerable<object[]> RandomLines()
        {
            foreach (string kind in new[] { "Star", "Spiral", "Sorted", "SortedBackwards" })
            {
                foreach (int n in new[] { 3, 4, 5, 8, 20, 100, 400 })
                {
                    for (int seed = 0; seed < 5; seed++)
                    {
                        yield return new object[] { kind, n, seed };
                    }
                }
            }
        }

        private static List<Point2D> Line(string kind, int n, int seed)
        {
            var random = new Random(seed);
            switch (kind)
            {
                case "Star":
                    return PointClouds.StarShapedPolygon(n, R, random);
                case "Spiral":
                    return PointClouds.Spiral(n, R, random);
                case "Sorted":
                    // Distinct points in lexicographic order form an x-monotone, hence simple, line; the grid adds
                    // collinear vertices.
                    return PointClouds.Grid(n, PointClouds.GridSide(n), random).OrderBy(p => p).ToList();
                case "SortedBackwards":
                    return PointClouds.Square(n, R, random).OrderByDescending(p => p).ToList();
                default:
                    throw new ArgumentException(kind);
            }
        }

        [DataTestMethod]
        [DynamicData(nameof(RandomLines), DynamicDataSourceType.Method)]
        public void RandomSimpleLines(string kind, int n, int seed) =>
            AssertHullOfSimpleLine(Line(kind, n, seed), $"{kind}, n = {n}, seed = {seed}");

        [TestMethod]
        public void EveryShortLineOfASmallGrid()
        {
            // Every simple line of at most 6 distinct nodes of the 3 × 3 grid: collinear vertices everywhere.
            var nodes = new List<Point2D>();
            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    nodes.Add(new Point2D(x, y));
                }
            }

            int simple = 0;
            var line = new List<Point2D>();
            var used = new bool[nodes.Count];
            void Extend()
            {
                if (line.Count >= 1)
                {
                    if (!Polyline.IsSimple(line))
                    {
                        return; // a longer line would not be simple either
                    }
                    simple++;
                    AssertHullOfSimpleLine(line, string.Join(" → ", line));
                }
                if (line.Count == 6)
                {
                    return;
                }
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (!used[i])
                    {
                        used[i] = true;
                        line.Add(nodes[i]);
                        Extend();
                        line.RemoveAt(line.Count - 1);
                        used[i] = false;
                    }
                }
            }
            Extend();
            Assert.IsTrue(simple > 10_000, $"{simple} simple lines");
        }

        [TestMethod]
        public void LinearNumberOfOrientationTests()
        {
            // Each vertex is added and removed at most once at each end: the outward spiral, where every vertex is
            // outside the previous hull, stays linear.
            foreach (List<Point2D> line in new[] { PointClouds.Spiral(20_000, R, new Random(1)),
                                                   PointClouds.StarShapedPolygon(20_000, R, new Random(1)) })
            {
                Geometry.ResetOrientationCount();
                Melkman.ComputeHull(line);
                Assert.IsTrue(Geometry.OrientationCount <= 7L * line.Count,
                    $"{Geometry.OrientationCount} orientation tests for n = {line.Count}");
            }
        }

        [TestMethod]
        public void AnyInputGivesAConvexPolygon()
        {
            // On a cloud that is not a simple line the hull may be wrong, but the queue stays a convex polygon.
            foreach (string distribution in new[] { "Square", "Disk", "Circle", "Gaussian", "Grid" })
            {
                for (int seed = 0; seed < 20; seed++)
                {
                    List<Point2D> points = CrossCheckTests.Draw(distribution, 200, seed);
                    List<Point2D> hull = Melkman.ComputeHull(points);
                    var input = new HashSet<Point2D>(points);
                    Assert.IsTrue(hull.Count >= 3 && hull.All(input.Contains), $"{distribution}, seed {seed}");
                    for (int i = 0; i < hull.Count; i++)
                    {
                        Assert.AreEqual(1, Geometry.Orientation(hull[i], hull[(i + 1) % hull.Count], hull[(i + 2) % hull.Count]),
                            $"{distribution}, seed {seed}: no strict left turn at {hull[(i + 1) % hull.Count]}");
                    }
                }
            }
        }

        [TestMethod]
        public void GeneratedLinesAreSimple()
        {
            foreach (int n in new[] { 3, 10, 50, 1000, 3000 })
            {
                Assert.IsTrue(Polyline.IsSimple(PointClouds.StarShapedPolygon(n, R, new Random(n))), $"star, n = {n}");
                Assert.IsTrue(Polyline.IsSimple(PointClouds.Spiral(n, R, new Random(n))), $"spiral, n = {n}");
            }
        }

        [TestMethod]
        public void IsSimple()
        {
            Assert.IsTrue(Polyline.IsSimple(Points()));
            Assert.IsTrue(Polyline.IsSimple(Points(1, 1)));
            Assert.IsTrue(Polyline.IsSimple(Points(0, 0, 2, 0, 2, 2, 0, 2)));               // open square
            Assert.IsTrue(Polyline.IsSimple(Points(0, 0, 1, 0, 2, 0)));                     // straight on
            Assert.IsFalse(Polyline.IsSimple(Points(0, 0, 2, 0, 1, 0)));                    // turns back on itself
            Assert.IsFalse(Polyline.IsSimple(Points(0, 0, 2, 2, 0, 2, 2, 0)));              // crossing
            Assert.IsFalse(Polyline.IsSimple(Points(0, 0, 2, 0, 2, 2, 1, 0)));              // touches a segment
            Assert.IsFalse(Polyline.IsSimple(Points(0, 0, 2, 0, 2, 2, 0, 2, 0, 0)));        // closed: touches its start
            Assert.IsFalse(Polyline.IsSimple(Points(0, 0, 1, 1, 1, 1, 2, 0)));              // repeated vertex
            Assert.IsFalse(Polyline.IsSimple(Points(0, 0, 3, 0, 3, 1, 1, 1, 1, 0)));        // ends on a segment
            Assert.IsFalse(Polyline.IsSimple(Points(0, 0, 4, 0, 4, 1, 3, 0, 1, 0)));        // overlaps a segment
        }
    }
}
