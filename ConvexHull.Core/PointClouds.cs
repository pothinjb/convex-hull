using System;
using System.Collections.Generic;

namespace ConvexHull.Core
{
    /// <summary>
    /// Point clouds used by the tests and the viewer. Every generator returns distinct points with integer
    /// coordinates.
    /// </summary>
    public static class PointClouds
    {
        /// <summary>
        /// A small sample cloud: 15 points, in lexicographic order. Its hull has 8 vertices; the point (9;2) lies on
        /// the edge from (8;1) to (10;3).
        /// </summary>
        public static Point2D[] SampleCloud() => new[]
        {
            new Point2D(0, 3), new Point2D(1, 1), new Point2D(2, 4), new Point2D(2, 6), new Point2D(3, 2),
            new Point2D(4, 0), new Point2D(4, 5), new Point2D(5, 3), new Point2D(6, 2), new Point2D(6, 7),
            new Point2D(7, 4), new Point2D(8, 1), new Point2D(9, 2), new Point2D(9, 6), new Point2D(10, 3),
        };

        /// <summary>
        /// Hull of <see cref="SampleCloud"/>, counterclockwise from the leftmost point.
        /// </summary>
        public static Point2D[] SampleCloudHull() => new[]
        {
            new Point2D(0, 3), new Point2D(1, 1), new Point2D(4, 0), new Point2D(8, 1),
            new Point2D(10, 3), new Point2D(9, 6), new Point2D(6, 7), new Point2D(2, 6),
        };

        /// <summary><paramref name="n"/> points drawn uniformly in the square [−R, R]².</summary>
        public static List<Point2D> Square(int n, long R, Random random) =>
            Generate(n, () => new Point2D(Uniform(random, R), Uniform(random, R)));

        /// <summary><paramref name="n"/> points drawn uniformly in the disk of radius <paramref name="R"/>.</summary>
        public static List<Point2D> Disk(int n, long R, Random random) =>
            Generate(n, () =>
            {
                while (true)
                {
                    long x = Uniform(random, R), y = Uniform(random, R);
                    if (x * x + y * y <= R * R)
                    {
                        return new Point2D(x, y);
                    }
                }
            });

        /// <summary>
        /// <paramref name="n"/> points drawn uniformly on the circle of radius <paramref name="R"/>, rounded to the
        /// nearest integers: when R is large compared with n, almost all of them are extreme, which is the worst case
        /// of the Jarvis march.
        /// </summary>
        public static List<Point2D> Circle(int n, long R, Random random) =>
            Generate(n, () =>
            {
                double angle = 2 * Math.PI * random.NextDouble();
                return new Point2D((long)Math.Round(R * Math.Cos(angle)), (long)Math.Round(R * Math.Sin(angle)));
            });

        /// <summary>
        /// <paramref name="n"/> points of a normal distribution centered at the origin, of standard deviation R/3,
        /// restricted to the square [−R, R]².
        /// </summary>
        public static List<Point2D> Gaussian(int n, long R, Random random) =>
            Generate(n, () =>
            {
                while (true)
                {
                    // Box-Muller transform
                    double u = 1.0 - random.NextDouble(), v = random.NextDouble();
                    double radius = Math.Sqrt(-2.0 * Math.Log(u)) * R / 3.0;
                    long x = (long)Math.Round(radius * Math.Cos(2 * Math.PI * v));
                    long y = (long)Math.Round(radius * Math.Sin(2 * Math.PI * v));
                    if (Math.Abs(x) <= R && Math.Abs(y) <= R)
                    {
                        return new Point2D(x, y);
                    }
                }
            });

        /// <summary>
        /// <paramref name="n"/> distinct nodes of the integer grid [0, side]², drawn uniformly: many points are
        /// collinear, on the edges of the hull and elsewhere. At most (side + 1)² points.
        /// </summary>
        public static List<Point2D> Grid(int n, int side, Random random)
        {
            long nodes = (long)(side + 1) * (side + 1);
            if (n > nodes)
            {
                throw new ArgumentOutOfRangeException(nameof(n), $"The grid has only {nodes} nodes.");
            }
            return Generate(n, () => new Point2D(random.Next(side + 1), random.Next(side + 1)));
        }

        /// <summary>Side of a grid in which <paramref name="n"/> random nodes occupy about half of the nodes.</summary>
        public static int GridSide(int n) => Math.Max(4, (int)Math.Ceiling(Math.Sqrt(2.0 * n)));

        /// <summary>
        /// A short simple polygonal line, to follow Melkman's algorithm step by step: (1;0), (5;0), (3;3), (3;1), (0;2),
        /// (4;4).
        /// </summary>
        public static Point2D[] MelkmanExample() => new[]
        {
            new Point2D(1, 0), new Point2D(5, 0), new Point2D(3, 3), new Point2D(3, 1), new Point2D(0, 2), new Point2D(4, 4),
        };

        /// <summary>
        /// Hull of <see cref="MelkmanExample"/> as returned by Melkman's algorithm, from the last vertex added: the final
        /// queue (P[5], P[4], P[0], P[1], P[5]) gives (4;4), (0;2), (1;0), (5;0).
        /// </summary>
        public static Point2D[] MelkmanExampleHull() => new[]
        {
            new Point2D(4, 4), new Point2D(0, 2), new Point2D(1, 0), new Point2D(5, 0),
        };

        /// <summary>
        /// Contour of a hand, counterclockwise from the left end of the wrist: n = 44 vertices of a simple polygon, with
        /// integer coordinates.
        /// </summary>
        public static Point2D[] HandContour() => new[]
        {
            new Point2D(22, 0), new Point2D(46, 0), new Point2D(52, 16), new Point2D(57, 34), new Point2D(58, 36), new Point2D(67, 52),
            new Point2D(67, 55), new Point2D(65, 58), new Point2D(62, 58), new Point2D(60, 56), new Point2D(51, 40), new Point2D(50, 38),
            new Point2D(50, 43), new Point2D(54, 68), new Point2D(53, 71), new Point2D(50, 73), new Point2D(47, 72), new Point2D(45, 70),
            new Point2D(41, 44), new Point2D(40, 41), new Point2D(40, 45), new Point2D(38, 73), new Point2D(37, 76), new Point2D(34, 77),
            new Point2D(30, 76), new Point2D(29, 73), new Point2D(31, 45), new Point2D(30, 41), new Point2D(29, 44), new Point2D(22, 67),
            new Point2D(20, 70), new Point2D(16, 70), new Point2D(14, 68), new Point2D(13, 65), new Point2D(21, 41), new Point2D(20, 34),
            new Point2D(19, 24), new Point2D(5, 36), new Point2D(1, 37), new Point2D(-2, 36), new Point2D(-3, 32), new Point2D(-2, 29),
            new Point2D(13, 17), new Point2D(17, 10),
        };

        /// <summary>
        /// Hull of <see cref="HandContour"/>, counterclockwise: h = 14 vertices.
        /// </summary>
        public static Point2D[] HandContourHull() => new[]
        {
            new Point2D(-2, 29), new Point2D(22, 0), new Point2D(46, 0), new Point2D(67, 52), new Point2D(67, 55), new Point2D(65, 58),
            new Point2D(53, 71), new Point2D(50, 73), new Point2D(34, 77), new Point2D(30, 76), new Point2D(16, 70), new Point2D(14, 68),
            new Point2D(-2, 36), new Point2D(-3, 32),
        };

        /// <summary>
        /// Vertices of a random star-shaped polygon, in order: a simple polygonal line of <paramref name="n"/> points,
        /// drawn at random angles around the origin and at distances between R/5 and R, then sorted by angle (by
        /// distance on a common ray). The line starts after the largest angular gap, so that each segment spans less
        /// than half a turn: segments lying in distinct angular sectors cannot meet.
        /// </summary>
        public static List<Point2D> StarShapedPolygon(int n, long R, Random random)
        {
            List<Point2D> points = Generate(n, () =>
            {
                double angle = 2 * Math.PI * random.NextDouble();
                double radius = R * (0.2 + 0.8 * random.NextDouble());
                return new Point2D((long)Math.Round(radius * Math.Cos(angle)), (long)Math.Round(radius * Math.Sin(angle)));
            });
            points.Sort(CompareAroundOrigin);

            int start = 0;
            double largestGap = -1;
            for (int i = 0; i < points.Count; i++)
            {
                Point2D p = points[(i + points.Count - 1) % points.Count], q = points[i];
                double gap = Math.Atan2(q.Y, q.X) - Math.Atan2(p.Y, p.X);
                if (gap <= 0)
                {
                    gap += 2 * Math.PI;
                }
                if (gap > largestGap)
                {
                    largestGap = gap;
                    start = i;
                }
            }

            var line = new List<Point2D>(points.Count);
            for (int i = 0; i < points.Count; i++)
            {
                line.Add(points[(start + i) % points.Count]);
            }
            return line;
        }

        /// <summary>
        /// <paramref name="n"/> points of an Archimedean spiral winding outwards from the origin to the radius
        /// <paramref name="R"/>, with a random phase: a simple polygonal line. Each point is farther from the origin
        /// than all the previous ones, hence outside their hull: Melkman's algorithm updates the hull at every step.
        /// </summary>
        public static List<Point2D> Spiral(int n, long R, Random random)
        {
            if (n < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n));
            }

            int turns = Math.Max(1, Math.Min(10, n / 40)); // at least 40 points per turn: the chords stay between the turns
            double phase = 2 * Math.PI * random.NextDouble();
            var seen = new HashSet<Point2D>();
            var points = new List<Point2D>(n);
            for (int i = 1; i <= n; i++)
            {
                double s = (double)i / n;
                double angle = phase + 2 * Math.PI * turns * s;
                var p = new Point2D((long)Math.Round(R * s * Math.Cos(angle)), (long)Math.Round(R * s * Math.Sin(angle)));
                if (seen.Add(p))
                {
                    points.Add(p);
                }
            }
            return points;
        }

        /// <summary>
        /// Order by angle around the origin, in [0, 2π), then by distance to the origin: exact on integers.
        /// </summary>
        private static int CompareAroundOrigin(Point2D a, Point2D b)
        {
            int ha = a.Y > 0 || (a.Y == 0 && a.X > 0) ? 0 : 1, hb = b.Y > 0 || (b.Y == 0 && b.X > 0) ? 0 : 1;
            if (ha != hb)
            {
                return ha.CompareTo(hb);
            }
            long cross = Geometry.Cross(a, b);
            if (cross != 0)
            {
                return cross > 0 ? -1 : 1;
            }
            return Geometry.SquaredNorm(a).CompareTo(Geometry.SquaredNorm(b));
        }

        private static long Uniform(Random random, long R) => (long)Math.Round((2 * random.NextDouble() - 1) * R);

        private static List<Point2D> Generate(int n, Func<Point2D> draw)
        {
            if (n < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n));
            }

            var seen = new HashSet<Point2D>();
            var points = new List<Point2D>(n);
            int failures = 0;
            while (points.Count < n)
            {
                Point2D p = draw();
                if (seen.Add(p))
                {
                    points.Add(p);
                }
                else if (++failures > 100 * n + 1000)
                {
                    break; // too few distinct positions (small circle): return the distinct points found
                }
            }
            return points;
        }
    }
}
