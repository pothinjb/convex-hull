using System;
using System.Collections.Generic;
using System.Linq;
using ConvexHull.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConvexHull.Tests
{
    /// <summary>
    /// Small and degenerate inputs: no point, one or two points, collinear points, points on the edges, duplicates.
    /// </summary>
    [TestClass]
    public class DegenerateCasesTests
    {
        public static IEnumerable<object[]> Algorithms => ConvexHullAlgorithms.All.Select(a => new object[] { a.Name });

        private static ConvexHullAlgorithm Get(string name) => ConvexHullAlgorithms.All.Single(a => a.Name == name);

        private static Point2D[] Points(params long[] xy) =>
            Enumerable.Range(0, xy.Length / 2).Select(i => new Point2D(xy[2 * i], xy[2 * i + 1])).ToArray();

        private static void AssertHull(string name, Point2D[] input, Point2D[] expected)
        {
            List<Point2D> hull = Get(name).ComputeHull(input);
            CollectionAssert.AreEqual(ConvexHullAlgorithms.Normalize(expected), ConvexHullAlgorithms.Normalize(hull),
                $"{name}: {string.Join(", ", hull)}");
        }

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void NoPoint(string name) => AssertHull(name, Points(), Points());

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void OnePoint(string name) => AssertHull(name, Points(5, -7), Points(5, -7));

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void TwoPoints(string name) => AssertHull(name, Points(3, 1, -2, 4), Points(-2, 4, 3, 1));

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void DuplicatesAreIgnored(string name) =>
            AssertHull(name, Points(1, 1, 0, 0, 1, 1, 2, 0, 0, 0, 1, 1), Points(0, 0, 2, 0, 1, 1));

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void AllPointsEqual(string name) => AssertHull(name, Points(4, 4, 4, 4, 4, 4), Points(4, 4));

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void CollinearHorizontal(string name) =>
            AssertHull(name, Points(2, 5, 0, 5, 7, 5, 3, 5, 1, 5), Points(0, 5, 7, 5));

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void CollinearVertical(string name) =>
            AssertHull(name, Points(1, 3, 1, -2, 1, 8, 1, 0), Points(1, -2, 1, 8));

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void CollinearIncreasing(string name) =>
            AssertHull(name, Points(2, 2, 0, 0, 3, 3, 1, 1, 4, 4), Points(0, 0, 4, 4));

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void CollinearDecreasing(string name) =>
            AssertHull(name, Points(1, 3, 0, 4, 3, 1, 2, 2, 4, 0), Points(0, 4, 4, 0));

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void Triangle(string name) => AssertHull(name, Points(0, 0, 4, 1, 1, 3), Points(0, 0, 4, 1, 1, 3));

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void SquareWithPointsOnTheEdgesAndInside(string name)
        {
            var input = new List<Point2D>();
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 0; y <= 4; y++)
                {
                    input.Add(new Point2D(x, y));
                }
            }
            AssertHull(name, input.ToArray(), Points(0, 0, 4, 0, 4, 4, 0, 4));
        }

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void PointsCollinearWithTheStartingPoints(string name)
        {
            // Points collinear with the lowest point (Graham) and with the leftmost point (Jarvis, Andrew), on the
            // first and on the last edge of the hull, and ties of distance for QuickHull.
            Point2D[] input = Points(0, 0, 1, 0, 2, 0, 3, 0, 3, 1, 3, 2, 3, 3, 2, 2, 1, 1, 0, 3, 0, 2, 0, 1, 1, 2, 2, 1);
            AssertHull(name, input, Points(0, 0, 3, 0, 3, 3, 0, 3));
        }

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void TiesOnTheFarthestLineFromTheChord(string name)
        {
            // Three points at the largest distance from each side of the chord (0;0) → (10;0), the middle one first:
            // QuickHull must pick an extreme one (the first in the direction of the chord), not the middle one.
            Point2D[] input = Points(0, 0, 10, 0, 5, -2, 3, -2, 7, -2, 5, 3, 8, 3, 2, 3);
            AssertHull(name, input, Points(0, 0, 3, -2, 7, -2, 10, 0, 8, 3, 2, 3));
        }

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void LargestCoordinates(string name)
        {
            long M = Geometry.MaxCoordinate;
            Point2D[] input = Points(-M, -M, M, -M, M, M, -M, M, 0, 0, M - 1, M, -M, 1 - M);
            AssertHull(name, input, Points(-M, -M, M, -M, M, M, -M, M));
        }

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void CoordinatesOutOfRangeAreRejected(string name)
        {
            Point2D[] input = Points(0, 0, Geometry.MaxCoordinate + 1, 0, 0, 1);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Get(name).ComputeHull(input));
        }
    }
}
