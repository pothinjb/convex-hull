using System;
using System.Globalization;

namespace ConvexHull.Core
{
    /// <summary>
    /// Point (or vector) of the plane with integer coordinates.
    /// </summary>
    /// <remarks>
    /// Integer coordinates make every orientation test exact: with 64-bit integers, coordinates of absolute value
    /// below 2^30 never overflow (see <see cref="Geometry.MaxCoordinate"/>). The natural order is the lexicographic
    /// order: by increasing x, then by increasing y.
    /// </remarks>
    public readonly struct Point2D : IEquatable<Point2D>, IComparable<Point2D>
    {
        /// <summary>Abscissa.</summary>
        public long X { get; }

        /// <summary>Ordinate.</summary>
        public long Y { get; }

        /// <summary>Creates the point (<paramref name="x"/>; <paramref name="y"/>).</summary>
        public Point2D(long x, long y)
        {
            X = x;
            Y = y;
        }

        /// <summary>Vector from <paramref name="b"/> to <paramref name="a"/>.</summary>
        public static Point2D operator -(Point2D a, Point2D b) => new Point2D(a.X - b.X, a.Y - b.Y);

        /// <summary>Equality of both coordinates.</summary>
        public static bool operator ==(Point2D a, Point2D b) => a.Equals(b);

        /// <summary>Inequality of at least one coordinate.</summary>
        public static bool operator !=(Point2D a, Point2D b) => !a.Equals(b);

        /// <inheritdoc/>
        public bool Equals(Point2D other) => X == other.X && Y == other.Y;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is Point2D other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(X, Y);

        /// <summary>Lexicographic order: by increasing x, then by increasing y.</summary>
        public int CompareTo(Point2D other)
        {
            int c = X.CompareTo(other.X);
            return c != 0 ? c : Y.CompareTo(other.Y);
        }

        /// <summary>Formats the point as <c>(x;y)</c>, for example <c>(0;3)</c>.</summary>
        public override string ToString() => string.Format(CultureInfo.InvariantCulture, "({0};{1})", X, Y);
    }
}
