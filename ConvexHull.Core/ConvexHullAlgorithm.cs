using System;
using System.Collections.Generic;
using System.Linq;

namespace ConvexHull.Core
{
    /// <summary>
    /// Base class of the convex hull algorithms. <see cref="ComputeHull"/> checks and prepares the input, then calls
    /// the algorithm itself.
    /// </summary>
    /// <remarks>
    /// Conventions: the vertices are returned counterclockwise, a point collinear with two consecutive vertices is not
    /// a vertex, and if all the points are collinear the hull is the segment joining the two extreme points, described
    /// by its two vertices. The first vertex depends on the algorithm; <see cref="ConvexHullAlgorithms.Normalize"/>
    /// makes two hulls comparable.
    /// </remarks>
    public abstract class ConvexHullAlgorithm
    {
        /// <summary>Name of the algorithm, for example <c>JarvisMarch</c>.</summary>
        public abstract string Name { get; }

        /// <summary>Time complexity of the algorithm (n points, h vertices).</summary>
        public abstract string Complexity { get; }

        /// <summary>
        /// Computes the vertices of the convex hull of <paramref name="points"/>, counterclockwise.
        /// </summary>
        /// <param name="points">The points. Duplicates are removed first, since the algorithms assume distinct points.
        /// The collection is not modified.</param>
        /// <returns>The h vertices of the hull: empty if there is no point, one vertex if all the points are equal,
        /// two vertices if they are all collinear.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="points"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate exceeds <see cref="Geometry.MaxCoordinate"/>
        /// in absolute value: the orientation tests could overflow.</exception>
        public List<Point2D> ComputeHull(IEnumerable<Point2D> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            var seen = new HashSet<Point2D>();
            var P = new List<Point2D>();
            foreach (Point2D p in points)
            {
                Geometry.CheckCoordinates(p, nameof(points));
                if (seen.Add(p))
                {
                    P.Add(p);
                }
            }

            return P.Count == 0 ? new List<Point2D>() : Compute(P.ToArray());
        }

        /// <summary>
        /// The algorithm itself.
        /// </summary>
        /// <param name="P">n ≥ 1 distinct points, with bounded coordinates. The array belongs to the algorithm, which
        /// may reorder it.</param>
        /// <returns>The vertices of the hull, counterclockwise.</returns>
        protected abstract List<Point2D> Compute(Point2D[] P);

        /// <summary>Returns <see cref="Name"/>, so that a list box can display the algorithm directly.</summary>
        public override string ToString() => Name;
    }

    /// <summary>
    /// The convex hull algorithms, and helpers to compare their results.
    /// </summary>
    public static class ConvexHullAlgorithms
    {
        /// <summary>
        /// The five algorithms for any cloud. <see cref="MelkmanHull"/>, which requires the vertices of a simple
        /// polygonal line, is not in this list.
        /// </summary>
        public static IReadOnlyList<ConvexHullAlgorithm> All { get; } = new ConvexHullAlgorithm[]
        {
            new SlowConvexHull(),
            new JarvisMarch(),
            new GrahamScan(),
            new MonotoneChain(),
            new QuickHull(),
        };

        /// <summary>
        /// Rotates a hull so that it starts at its first vertex in lexicographic order. Two algorithms that follow
        /// the conventions of <see cref="ConvexHullAlgorithm"/> return the same normalized list.
        /// </summary>
        public static List<Point2D> Normalize(IReadOnlyList<Point2D> hull)
        {
            var result = new List<Point2D>(hull.Count);
            if (hull.Count == 0)
            {
                return result;
            }

            int start = 0;
            for (int i = 1; i < hull.Count; i++)
            {
                if (hull[i].CompareTo(hull[start]) < 0)
                {
                    start = i;
                }
            }
            for (int i = 0; i < hull.Count; i++)
            {
                result.Add(hull[(start + i) % hull.Count]);
            }
            return result;
        }

        /// <summary>Tests whether two hulls have the same vertices in the same cyclic order.</summary>
        public static bool SameHull(IReadOnlyList<Point2D> a, IReadOnlyList<Point2D> b) =>
            Normalize(a).SequenceEqual(Normalize(b));
    }
}
