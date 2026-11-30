using System.Collections.Generic;
using System.Linq;
using ConvexHull.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConvexHull.Tests
{
    /// <summary>
    /// The 15-point sample cloud: its hull, the first vertex of each algorithm, the number of orientation tests.
    /// </summary>
    [TestClass]
    public class SampleCloudTests
    {
        public static IEnumerable<object[]> Algorithms => ConvexHullAlgorithms.All.Select(a => new object[] { a.Name });

        private static ConvexHullAlgorithm Get(string name) => ConvexHullAlgorithms.All.Single(a => a.Name == name);

        private static string Format(IEnumerable<Point2D> points) => string.Join(", ", points);

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void FindsTheEightVertices(string name)
        {
            List<Point2D> hull = Get(name).ComputeHull(PointClouds.SampleCloud());

            CollectionAssert.AreEqual(PointClouds.SampleCloudHull(), ConvexHullAlgorithms.Normalize(hull),
                $"{name}: {Format(hull)}");
        }

        [TestMethod]
        public void StartingVertices()
        {
            // Jarvis, Andrew and QuickHull start at the leftmost point, Graham at the lowest point: its final stack,
            // from bottom to top.
            Point2D[] expectedGraham =
            {
                new Point2D(4, 0), new Point2D(8, 1), new Point2D(10, 3), new Point2D(9, 6),
                new Point2D(6, 7), new Point2D(2, 6), new Point2D(0, 3), new Point2D(1, 1),
            };
            Point2D[] P = PointClouds.SampleCloud();

            CollectionAssert.AreEqual(PointClouds.SampleCloudHull(), new JarvisMarch().ComputeHull(P));
            CollectionAssert.AreEqual(expectedGraham, new GrahamScan().ComputeHull(P));
            CollectionAssert.AreEqual(PointClouds.SampleCloudHull(), new MonotoneChain().ComputeHull(P));
            CollectionAssert.AreEqual(PointClouds.SampleCloudHull(), new QuickHull().ComputeHull(P));
        }

        [TestMethod]
        public void JarvisMarchMakesHnOrientationTests()
        {
            // n tests per vertex: hn = 8 × 15 = 120 orientation tests.
            Geometry.ResetOrientationCount();
            new JarvisMarch().ComputeHull(PointClouds.SampleCloud());

            Assert.AreEqual(120, Geometry.OrientationCount);
        }

        [DataTestMethod]
        [DynamicData(nameof(Algorithms))]
        public void DoesNotModifyTheInput(string name)
        {
            Point2D[] P = PointClouds.SampleCloud().Reverse().ToArray();
            Point2D[] copy = (Point2D[])P.Clone();

            Get(name).ComputeHull(P);

            CollectionAssert.AreEqual(copy, P);
        }
    }
}
