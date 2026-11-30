using System;
using System.Collections.Generic;
using System.Linq;
using ConvexHull.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConvexHull.Tests
{
    /// <summary>
    /// Akl and Toussaint's filter: it keeps every vertex of the hull, discards only points strictly inside the
    /// polygon of the extreme points, and leaves the hull computed by every algorithm unchanged.
    /// </summary>
    [TestClass]
    public class AklToussaintFilterTests
    {
        private const long R = 1_000_000;

        private static Point2D[] Points(params long[] xy) =>
            Enumerable.Range(0, xy.Length / 2).Select(i => new Point2D(xy[2 * i], xy[2 * i + 1])).ToArray();

        /// <summary>
        /// Checks the filter on a cloud: polygon made of extreme input points, counterclockwise; discarded points
        /// strictly inside it; same hull, for every algorithm, with and without the filter.
        /// </summary>
        private static void AssertFilter(IReadOnlyList<Point2D> points, string message)
        {
            AklToussaintResult result = AklToussaintFilter.Apply(points);
            IReadOnlyList<Point2D> Q = result.Polygon;
            int m = Q.Count;

            var input = new HashSet<Point2D>(points);
            Assert.IsTrue(Q.All(input.Contains), $"{message}: a vertex of the polygon is not an input point.");
            Assert.AreEqual(m, Q.Distinct().Count(), $"{message}: repeated vertex in the polygon.");
            Assert.IsTrue(m <= 8, $"{message}: m = {m}.");
            foreach (Point2D d in AklToussaintFilter.Directions)
            {
                long best = points.Max(p => Geometry.Dot(d, p));
                Assert.IsTrue(Q.Any(q => Geometry.Dot(d, q) == best), $"{message}: no extreme point in direction {d}.");
            }
            for (int j = 0; j < m && m >= 3; j++)
            {
                Assert.IsTrue(Geometry.Orientation(Q[j], Q[(j + 1) % m], Q[(j + 2) % m]) >= 0,
                    $"{message}: the polygon is not counterclockwise at {Q[(j + 1) % m]}.");
            }

            // Kept points: a sub-list of the input, in the same order; discarded points: strictly inside.
            var kept = new HashSet<Point2D>(result.Kept);
            CollectionAssert.AreEqual(points.Where(kept.Contains).ToList(), result.Kept, $"{message}: order of the kept points.");
            foreach (Point2D p in points.Where(p => !kept.Contains(p)))
            {
                Assert.IsTrue(m >= 3, $"{message}: {p} discarded although m = {m}.");
                for (int j = 0; j < m; j++)
                {
                    Assert.AreEqual(1, Geometry.Orientation(Q[j], Q[(j + 1) % m], p),
                        $"{message}: {p} discarded but not strictly inside the polygon.");
                }
            }

            List<Point2D> reference = new MonotoneChain().ComputeHull(points);
            Assert.IsTrue(reference.All(kept.Contains), $"{message}: a vertex of the hull is discarded.");
            foreach (ConvexHullAlgorithm algorithm in ConvexHullAlgorithms.All)
            {
                List<Point2D> hull = algorithm.ComputeHull(result.Kept);
                Assert.IsTrue(ConvexHullAlgorithms.SameHull(reference, hull), $"{algorithm.Name} after the filter, {message}");
            }
        }

        [DataTestMethod]
        [DynamicData(nameof(CrossCheckTests.Clouds), typeof(CrossCheckTests), DynamicDataSourceType.Method)]
        public void RandomClouds(string distribution, int n, int seed) =>
            AssertFilter(CrossCheckTests.Draw(distribution, n, seed), $"{distribution}, n = {n}, seed = {seed}");

        [TestMethod]
        public void SmallGridsExhaustively()
        {
            // Every subset of the 4 × 3 grid: 4 095 clouds full of collinear points and of ties between extreme points.
            var nodes = new List<Point2D>();
            for (int x = 0; x < 4; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    nodes.Add(new Point2D(x, y));
                }
            }

            for (int mask = 1; mask < 1 << nodes.Count; mask++)
            {
                AssertFilter(nodes.Where((p, i) => (mask >> i & 1) != 0).ToList(), $"subset {mask}");
            }
        }

        [TestMethod]
        public void DirectionsAreCounterclockwise()
        {
            IReadOnlyList<Point2D> D = AklToussaintFilter.Directions;
            Assert.AreEqual(8, D.Count);
            for (int k = 0; k < D.Count; k++)
            {
                Assert.IsTrue(Geometry.Cross(D[k], D[(k + 1) % D.Count]) > 0, $"D[{k}] → D[{k + 1}]");
            }
        }

        [TestMethod]
        public void NoPoint()
        {
            AklToussaintResult result = AklToussaintFilter.Apply(Points());
            Assert.AreEqual(0, result.Polygon.Count);
            Assert.AreEqual(0, result.Kept.Count);
        }

        [TestMethod]
        public void FewPointsAreAllKept()
        {
            foreach (Point2D[] points in new[] { Points(5, -7), Points(3, 1, -2, 4), Points(4, 4, 4, 4, 4, 4) })
            {
                CollectionAssert.AreEqual(points, AklToussaintFilter.Apply(points).Kept);
            }
        }

        [TestMethod]
        public void CollinearPointsAreAllKept()
        {
            // The ties make the first point extreme downwards and upwards: the polygon (2;5), (7;5), (0;5) is flat.
            Point2D[] points = Points(2, 5, 0, 5, 7, 5, 3, 5, 1, 5);
            AklToussaintResult result = AklToussaintFilter.Apply(points);
            CollectionAssert.AreEqual(Points(2, 5, 7, 5, 0, 5), result.Polygon.ToArray());
            CollectionAssert.AreEqual(points, result.Kept);
        }

        [TestMethod]
        public void SampleCloud()
        {
            Point2D[] points = PointClouds.SampleCloud();
            AssertFilter(points, "sample cloud");
            AklToussaintResult result = AklToussaintFilter.Apply(points);
            Assert.IsTrue(result.Kept.Count < points.Length, $"{result.Kept.Count} points kept out of {points.Length}.");
        }

        [TestMethod]
        public void UniformSquareKeepsFewPoints()
        {
            // In a square, the vertices of the octagon are close to the corners.
            const int n = 20_000;
            List<Point2D> points = PointClouds.Square(n, R, new Random(1));
            Geometry.ResetOrientationCount();
            AklToussaintResult result = AklToussaintFilter.Apply(points);
            long tests = Geometry.OrientationCount;

            Assert.AreEqual(8, result.Polygon.Count);
            Assert.IsTrue(result.Kept.Count < n / 50, $"{result.Kept.Count} points kept out of {n}.");
            Assert.IsTrue(tests <= 8L * n, $"{tests} orientation tests for {n} points.");
        }

        [TestMethod]
        public void InputIsNotModified()
        {
            List<Point2D> points = PointClouds.Disk(500, R, new Random(3));
            var copy = new List<Point2D>(points);
            AklToussaintFilter.Apply(points);
            CollectionAssert.AreEqual(copy, points);
        }

        [TestMethod]
        public void RejectsTooLargeCoordinates()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => AklToussaintFilter.Apply(Points(0, 0, Geometry.MaxCoordinate + 1, 0)));
            Assert.ThrowsException<ArgumentNullException>(() => AklToussaintFilter.Apply(null));
        }
    }
}
