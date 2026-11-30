using System;
using System.Collections.Generic;
using System.Linq;
using ConvexHull.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConvexHull.Tests
{
    /// <summary>
    /// Random clouds of every distribution: each hull is checked against the definition, and all the algorithms
    /// must return the same vertices in the same cyclic order.
    /// </summary>
    [TestClass]
    public class CrossCheckTests
    {
        private const long R = 1_000_000;

        public static IEnumerable<object[]> Clouds()
        {
            foreach (string distribution in new[] { "Square", "Disk", "Circle", "Gaussian", "Grid" })
            {
                foreach (int n in new[] { 3, 4, 5, 8, 20, 100, 400 })
                {
                    for (int seed = 0; seed < 5; seed++)
                    {
                        yield return new object[] { distribution, n, seed };
                    }
                }
            }
        }

        internal static List<Point2D> Draw(string distribution, int n, int seed)
        {
            var random = new Random(seed);
            switch (distribution)
            {
                case "Square": return PointClouds.Square(n, R, random);
                case "Disk": return PointClouds.Disk(n, R, random);
                case "Circle": return PointClouds.Circle(n, R, random);
                case "Gaussian": return PointClouds.Gaussian(n, R, random);
                case "Grid": return PointClouds.Grid(n, PointClouds.GridSide(n), random);
                default: throw new ArgumentException(distribution);
            }
        }

        [DataTestMethod]
        [DynamicData(nameof(Clouds), DynamicDataSourceType.Method)]
        public void AllAlgorithmsAgree(string distribution, int n, int seed)
        {
            List<Point2D> points = Draw(distribution, n, seed);
            List<Point2D> reference = null;

            foreach (ConvexHullAlgorithm algorithm in ConvexHullAlgorithms.All)
            {
                List<Point2D> hull = algorithm.ComputeHull(points);
                string message = $"{algorithm.Name}, {distribution}, n = {n}, seed = {seed}";
                HullAssert.IsConvexHullOf(hull, points, message);

                if (reference == null)
                {
                    reference = hull;
                }
                else
                {
                    Assert.IsTrue(ConvexHullAlgorithms.SameHull(reference, hull), message);
                }
            }
        }

        [TestMethod]
        public void SmallGridsExhaustively()
        {
            // Every subset of the 3 × 3 grid: 512 clouds full of collinear points.
            var nodes = new List<Point2D>();
            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    nodes.Add(new Point2D(x, y));
                }
            }

            for (int mask = 1; mask < 1 << nodes.Count; mask++)
            {
                List<Point2D> points = nodes.Where((p, i) => (mask >> i & 1) != 0).ToList();
                List<Point2D> reference = new MonotoneChain().ComputeHull(points);
                foreach (ConvexHullAlgorithm algorithm in ConvexHullAlgorithms.All)
                {
                    List<Point2D> hull = algorithm.ComputeHull(points);
                    string message = $"{algorithm.Name}, subset {mask}";
                    HullAssert.IsConvexHullOf(hull, points, message);
                    Assert.IsTrue(ConvexHullAlgorithms.SameHull(reference, hull), message);
                }
            }
        }
    }
}
