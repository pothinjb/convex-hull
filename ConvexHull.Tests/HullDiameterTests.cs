using System;
using System.Collections.Generic;
using System.Linq;
using ConvexHull.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConvexHull.Tests
{
    /// <summary>
    /// Diameter by the rotating calipers: sample cloud, hulls of every algorithm, comparison with the n(n − 1)/2 pairs
    /// on random clouds, parallel edges, small hulls, cost Θ(h).
    /// </summary>
    [TestClass]
    public class HullDiameterTests
    {
        private const long R = 1_000_000;

        private static Point2D[] Points(params long[] xy) =>
            Enumerable.Range(0, xy.Length / 2).Select(i => new Point2D(xy[2 * i], xy[2 * i + 1])).ToArray();

        /// <summary>The largest squared distance between two points, over every pair: Θ(n²).</summary>
        private static long BruteForce(IReadOnlyList<Point2D> points)
        {
            long d = 0;
            for (int i = 0; i < points.Count; i++)
            {
                for (int k = i + 1; k < points.Count; k++)
                {
                    d = Math.Max(d, Geometry.SquaredNorm(points[i] - points[k]));
                }
            }
            return d;
        }

        /// <summary>The result is the diameter, reached by two vertices of the hull, in Θ(h) tests.</summary>
        private static void AssertDiameter(IReadOnlyList<Point2D> points, List<Point2D> hull, DiameterResult result,
            string message)
        {
            Assert.AreEqual(BruteForce(points), result.SquaredDiameter, message);
            Assert.AreEqual(result.SquaredDiameter, Geometry.SquaredNorm(result.P - result.Q), message);
            Assert.IsTrue(hull.Contains(result.P) && hull.Contains(result.Q), $"{message}: the pair is not on the hull");
            Assert.AreEqual(hull.Count, result.HullSize, message);
            Assert.IsTrue(result.Comparisons >= hull.Count && result.Comparisons < 3 * hull.Count,
                $"{message}: {result.Comparisons} tests for h = {hull.Count}");
        }

        [TestMethod]
        public void SampleCloud()
        {
            // Sample cloud: the diameter is 10, from (0;3) to (10;3).
            DiameterResult result = HullDiameter.Compute(PointClouds.SampleCloudHull());
            Assert.AreEqual(100, result.SquaredDiameter);
            Assert.AreEqual(10.0, result.Diameter);
            CollectionAssert.AreEquivalent(Points(0, 3, 10, 3), new[] { result.P, result.Q });
            Assert.AreEqual(100, HullDiameter.OfPoints(PointClouds.SampleCloud()).SquaredDiameter);
            AssertDiameter(PointClouds.SampleCloud(), PointClouds.SampleCloudHull().ToList(), result, "sample cloud");
        }

        [TestMethod]
        public void HullOfEveryAlgorithm()
        {
            // The five algorithms return the same hull from different first vertices: the diameter does not depend on it.
            Point2D[] cloud = PointClouds.SampleCloud();
            foreach (ConvexHullAlgorithm algorithm in ConvexHullAlgorithms.All)
            {
                List<Point2D> hull = algorithm.ComputeHull(cloud);
                AssertDiameter(cloud, hull, HullDiameter.Compute(hull), algorithm.Name);
            }
            Point2D[] hand = PointClouds.HandContour();
            List<Point2D> melkman = new MelkmanHull().ComputeHull(hand);
            AssertDiameter(hand, melkman, HullDiameter.Compute(melkman), "hand, Melkman");
        }

        [TestMethod]
        public void RandomCloudsAgainstEveryPair()
        {
            var random = new Random(17);
            var algorithm = new MonotoneChain();
            for (int trial = 0; trial < 40; trial++)
            {
                int n = random.Next(1, 400);
                List<Point2D> cloud = (trial % 5) switch
                {
                    0 => PointClouds.Square(n, R, random),
                    1 => PointClouds.Disk(n, R, random),
                    2 => PointClouds.Circle(n, R, random),
                    3 => PointClouds.Gaussian(n, R, random),
                    _ => PointClouds.Grid(n, PointClouds.GridSide(n), random),
                };
                List<Point2D> hull = algorithm.ComputeHull(cloud);
                AssertDiameter(cloud, hull, HullDiameter.Compute(hull), $"trial {trial}, n = {n}");
            }
        }

        [TestMethod]
        public void SmallGridsExhaustively()
        {
            // Every hull of a few points of a 4 × 3 grid: many parallel edges, ties between the areas A_i(j).
            Point2D[] grid = Enumerable.Range(0, 12).Select(c => new Point2D(c % 4, c / 4)).ToArray();
            var algorithm = new MonotoneChain();
            var random = new Random(3);
            for (int trial = 0; trial < 2000; trial++)
            {
                Point2D[] cloud = grid.Where(_ => random.Next(3) == 0).ToArray();
                if (cloud.Length == 0)
                {
                    continue;
                }
                List<Point2D> hull = algorithm.ComputeHull(cloud);
                AssertDiameter(cloud, hull, HullDiameter.Compute(hull), string.Join(" ", cloud));
            }
        }

        [TestMethod]
        public void ParallelEdges()
        {
            // Rectangle, parallelogram and trapezoid: the diameter is a diagonal; the strict test A_i(j + 1) > A_i(j)
            // stops at the first of two equal areas, and the other diagonal is examined with the next edge.
            Assert.AreEqual(20, HullDiameter.Compute(Points(0, 0, 4, 0, 4, 2, 0, 2)).SquaredDiameter);
            Assert.AreEqual(145, HullDiameter.Compute(Points(0, 0, 10, 0, 12, 1, 2, 1)).SquaredDiameter);
            Assert.AreEqual(145, HullDiameter.Compute(Points(10, 0, 12, 1, 2, 1, 0, 0)).SquaredDiameter, "rotated");
            Assert.AreEqual(10001, HullDiameter.Compute(Points(0, 0, 1, 0, 100, 1, 99, 1)).SquaredDiameter);

            // Regular octagon with integer vertices: four pairs of parallel edges.
            Point2D[] octagon = Points(1, 0, 2, 0, 3, 1, 3, 2, 2, 3, 1, 3, 0, 2, 0, 1);
            Assert.AreEqual(BruteForce(octagon), HullDiameter.Compute(octagon).SquaredDiameter);
        }

        [TestMethod]
        public void SmallHulls()
        {
            // h = 1 and h = 2 are not polygons, but the result is still right.
            DiameterResult one = HullDiameter.Compute(Points(5, -7));
            Assert.AreEqual(0, one.SquaredDiameter);
            Assert.AreEqual(new Point2D(5, -7), one.P);
            Assert.AreEqual(25, HullDiameter.Compute(Points(3, 1, 0, 5)).SquaredDiameter);
            Assert.AreEqual(25, HullDiameter.OfPoints(Points(0, 5, 1, 3, 2, 1, 3, 1, 3, 1)).SquaredDiameter,
                "collinear points: the hull has two vertices");
            Assert.AreEqual(32, HullDiameter.Compute(Points(0, 0, 5, 0, 1, 4)).SquaredDiameter, "triangle: (5;0)-(1;4)");
        }

        [TestMethod]
        public void CircleCostsThetaH()
        {
            // Every point is a vertex: h = n, and the brute force over the hull costs h(h − 1)/2 pairs.
            List<Point2D> cloud = PointClouds.Circle(3000, R, new Random(8));
            List<Point2D> hull = new MonotoneChain().ComputeHull(cloud);
            Assert.IsTrue(hull.Count > 2500, $"h = {hull.Count}");
            AssertDiameter(cloud, hull, HullDiameter.Compute(hull), "circle");
        }

        [TestMethod]
        public void LargestCoordinates()
        {
            // Opposite corners of the square [−M, M]²: d = 2 (2M)², just below 2^63.
            long M = Geometry.MaxCoordinate;
            DiameterResult result = HullDiameter.Compute(Points(-M, -M, M, -M, M, M, -M, M));
            Assert.AreEqual(2 * (2 * M) * (2 * M), result.SquaredDiameter);
            Assert.IsTrue(result.SquaredDiameter > 0, "no overflow");
        }

        [TestMethod]
        public void InvalidArguments()
        {
            Assert.ThrowsException<ArgumentNullException>(() => HullDiameter.Compute(null));
            Assert.ThrowsException<ArgumentException>(() => HullDiameter.Compute(new Point2D[0]));
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => HullDiameter.Compute(Points(0, 0, Geometry.MaxCoordinate + 1, 0)));
        }
    }
}
