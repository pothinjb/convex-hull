using System;

namespace ConvexHull.Core
{
    /// <summary>
    /// Geometric primitives shared by the convex hull algorithms. Every algorithm reduces to the orientation
    /// predicate, whose calls are counted per thread.
    /// </summary>
    public static class Geometry
    {
        /// <summary>
        /// Largest absolute value allowed for a coordinate. Below 2^30, the differences of coordinates are below
        /// 2^31, their products below 2^62, and a cross product, difference of two such products, below 2^63:
        /// every computation is exact on <see cref="long"/>.
        /// </summary>
        public const long MaxCoordinate = (1L << 30) - 1;

        [ThreadStatic]
        private static long orientationCount;

        /// <summary>Number of calls to <see cref="Orientation"/> made by the current thread since the last reset.</summary>
        public static long OrientationCount => orientationCount;

        /// <summary>Resets <see cref="OrientationCount"/> to zero for the current thread.</summary>
        public static void ResetOrientationCount() => orientationCount = 0;

        /// <summary>
        /// Throws <see cref="ArgumentOutOfRangeException"/> if a coordinate of <paramref name="p"/> exceeds
        /// <see cref="MaxCoordinate"/> in absolute value.
        /// </summary>
        internal static void CheckCoordinates(Point2D p, string paramName)
        {
            if (Math.Abs(p.X) > MaxCoordinate || Math.Abs(p.Y) > MaxCoordinate)
            {
                throw new ArgumentOutOfRangeException(paramName,
                    $"Point {p}: coordinates must not exceed {MaxCoordinate} in absolute value.");
            }
        }

        /// <summary>2D cross product u ⊙ v = u_x v_y − u_y v_x.</summary>
        public static long Cross(Point2D u, Point2D v) => u.X * v.Y - u.Y * v.X;

        /// <summary>Dot product ⟨u, v⟩.</summary>
        public static long Dot(Point2D u, Point2D v) => u.X * v.X + u.Y * v.Y;

        /// <summary>Squared Euclidean norm ‖u‖².</summary>
        public static long SquaredNorm(Point2D u) => Dot(u, u);

        /// <summary>
        /// Orientation of three points.
        /// </summary>
        /// <returns>
        /// +1 if <paramref name="p"/> is to the left of the directed line <paramref name="a"/> → <paramref name="b"/>
        /// (counterclockwise), −1 if it is to the right (clockwise), 0 if the three points are collinear.
        /// </returns>
        public static int Orientation(Point2D a, Point2D b, Point2D p)
        {
            orientationCount++;
            long theta = (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X);
            if (theta > 0)
            {
                return +1; // p to the left: counterclockwise
            }
            else if (theta < 0)
            {
                return -1; // p to the right: clockwise
            }
            else
            {
                return 0; // p on the line: collinear points
            }
        }

        /// <summary>
        /// Tests whether <paramref name="r"/>, assumed collinear with <paramref name="p"/> and <paramref name="q"/>,
        /// belongs to the segment [pq]: 0 ≤ ⟨r − p, q − p⟩ ≤ ‖q − p‖².
        /// </summary>
        public static bool OnSegment(Point2D r, Point2D p, Point2D q)
        {
            long d = Dot(r - p, q - p);
            return 0 <= d && d <= SquaredNorm(q - p);
        }
    }
}
