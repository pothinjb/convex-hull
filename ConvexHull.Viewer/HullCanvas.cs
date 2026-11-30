using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using ConvexHull.Core;

namespace ConvexHull.Viewer
{
    /// <summary>
    /// Draws a point cloud and its convex hull, and optionally the result of Akl and Toussaint's filter (polygon of the
    /// extreme points in orange, discarded points in light gray) and the pixels colored by the scanline fill. The world
    /// coordinates (y upwards) are mapped to the control by a uniform scale that fits <see cref="ViewBox"/>, so that
    /// angles and orientations are preserved.
    /// </summary>
    public class HullCanvas : Control
    {
        private const int Border = 24;
        private static readonly Font LabelFont = new Font("Segoe UI", 8f);
        private static readonly Color FilterColor = Color.FromArgb(225, 120, 0);
        private static readonly Color PixelColor = Color.FromArgb(165, 195, 240);
        private static readonly Color PixelLabelColor = Color.FromArgb(40, 80, 160);
        private static readonly Color DiameterColor = Color.FromArgb(170, 25, 25);

        private IReadOnlyList<Point2D> points = Array.Empty<Point2D>();
        private IReadOnlyList<Point2D> hull = Array.Empty<Point2D>();
        private AklToussaintResult filter;
        private RectangleF viewBox = new RectangleF(-1, -1, 2, 2);
        private bool showVertexNumbers = true;
        private bool showPolyline;
        private IReadOnlyList<Point2D> fillPixels;
        private long fillPixelSide = 1;
        private DiameterResult diameter;

        /// <summary>Creates an empty canvas.</summary>
        public HullCanvas()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        /// <summary>The points of the cloud.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IReadOnlyList<Point2D> Points
        {
            get => points;
            set { points = value ?? Array.Empty<Point2D>(); Invalidate(); }
        }

        /// <summary>The vertices of the hull, in the order returned by the algorithm.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IReadOnlyList<Point2D> Hull
        {
            get => hull;
            set { hull = value ?? Array.Empty<Point2D>(); Invalidate(); }
        }

        /// <summary>Result of Akl and Toussaint's filter on <see cref="Points"/>, or null if the filter is not used.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AklToussaintResult Filter
        {
            get => filter;
            set { filter = value; Invalidate(); }
        }

        /// <summary>Region of the world shown by the canvas (x, y of the lower left corner, width, height).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public RectangleF ViewBox
        {
            get => viewBox;
            set { viewBox = value; Invalidate(); }
        }

        /// <summary>Writes the rank of each vertex in the list returned by the algorithm.</summary>
        [DefaultValue(true)]
        [Description("Writes the rank of each vertex in the list returned by the algorithm.")]
        public bool ShowVertexNumbers
        {
            get => showVertexNumbers;
            set { showVertexNumbers = value; Invalidate(); }
        }

        /// <summary>
        /// Joins the points in their order, as the polygonal line read by Melkman's algorithm; its first point is
        /// marked with a square.
        /// </summary>
        [DefaultValue(false)]
        [Description("Joins the points in their order, as the polygonal line read by Melkman's algorithm.")]
        public bool ShowPolyline
        {
            get => showPolyline;
            set { showPolyline = value; Invalidate(); }
        }

        /// <summary>
        /// Shows the pixels colored by the scanline fill, squares of side <paramref name="pixelSide"/> centered on the
        /// points (s x; s y), in place of the translucent fill of the hull; with <see cref="ShowPolyline"/>, the line is
        /// closed by a dashed edge, since the polygon filled is then the closed line.
        /// </summary>
        /// <param name="pixels">The pixels (x; y), or null to hide the fill.</param>
        /// <param name="pixelSide">Side s of the pixels, in world units.</param>
        public void SetScanlineFill(IReadOnlyList<Point2D> pixels, long pixelSide)
        {
            fillPixels = pixels;
            fillPixelSide = pixelSide;
            Invalidate();
        }

        /// <summary>
        /// Shows the diameter: the segment between the two
        /// vertices that reach it, and the two parallel support lines through them, perpendicular to it, between
        /// which the whole cloud lies.
        /// </summary>
        /// <param name="value">The diameter, or null to hide it.</param>
        public void SetDiameter(DiameterResult value)
        {
            diameter = value;
            Invalidate();
        }

        /// <summary>Number of pixels per world unit.</summary>
        public double PixelsPerUnit
        {
            get
            {
                double w = Math.Max(1, ClientSize.Width - 2 * Border);
                double h = Math.Max(1, ClientSize.Height - 2 * Border);
                return Math.Min(w / viewBox.Width, h / viewBox.Height);
            }
        }

        /// <summary>Screen position of a world point.</summary>
        public PointF WorldToScreen(double x, double y)
        {
            double s = PixelsPerUnit;
            double cx = viewBox.X + viewBox.Width / 2.0, cy = viewBox.Y + viewBox.Height / 2.0;
            return new PointF((float)(ClientSize.Width / 2.0 + (x - cx) * s),
                              (float)(ClientSize.Height / 2.0 - (y - cy) * s));
        }

        /// <summary>World point under a screen position, rounded to the nearest integer coordinates.</summary>
        public Point2D ScreenToWorld(Point screen)
        {
            double s = PixelsPerUnit;
            double cx = viewBox.X + viewBox.Width / 2.0, cy = viewBox.Y + viewBox.Height / 2.0;
            double x = cx + (screen.X - ClientSize.Width / 2.0) / s;
            double y = cy - (screen.Y - ClientSize.Height / 2.0) / s;
            return new Point2D((long)Math.Round(x), (long)Math.Round(y));
        }

        private PointF ToScreen(Point2D p) => WorldToScreen(p.X, p.Y);

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawIntegerGrid(g);
            if (fillPixels != null)
            {
                DrawScanlineFill(g);
            }
            else
            {
                FillHull(g);
            }
            DrawFilterPolygon(g);
            DrawHullOutline(g);
            DrawPolyline(g);
            DrawPoints(g);
            DrawDiameter(g);
            DrawVertexNumbers(g);

            if (points.Count == 0)
            {
                TextRenderer.DrawText(g, "Left click: add a point    Right click: remove a point", Font,
                    ClientRectangle, Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }
            int labelY = 4;
            if (filter != null)
            {
                TextRenderer.DrawText(g, "Akl-Toussaint filter: extreme points and their polygon in orange, "
                    + "discarded points in light gray", LabelFont, new Point(6, labelY), FilterColor);
                labelY += 16;
            }
            if (fillPixels != null)
            {
                string side = fillPixelSide == 1 ? "" : $" (pixels of side {fillPixelSide:N0})";
                TextRenderer.DrawText(g, $"ScanlineFill: pixels whose center is inside the polygon, even-odd rule{side}",
                    LabelFont, new Point(6, labelY), PixelLabelColor);
                labelY += 16;
            }
            if (diameter != null)
            {
                TextRenderer.DrawText(g, string.Format(CultureInfo.InvariantCulture,
                    "Diameter: d = {0:0.###} from {1} to {2}, between two parallel support lines", diameter.Diameter,
                    diameter.P, diameter.Q), LabelFont, new Point(6, labelY), DiameterColor);
            }
        }

        /// <summary>Light lines at integer coordinates, when they are at least 12 pixels apart.</summary>
        private void DrawIntegerGrid(Graphics g)
        {
            if (PixelsPerUnit < 12)
            {
                return;
            }

            Point2D min = ScreenToWorld(new Point(0, ClientSize.Height));
            Point2D max = ScreenToWorld(new Point(ClientSize.Width, 0));
            using var pen = new Pen(Color.FromArgb(232, 232, 232));
            using var axisPen = new Pen(Color.FromArgb(200, 200, 200));
            for (long x = min.X - 1; x <= max.X + 1; x++)
            {
                PointF a = WorldToScreen(x, min.Y - 1), b = WorldToScreen(x, max.Y + 1);
                g.DrawLine(x == 0 ? axisPen : pen, a, b);
            }
            for (long y = min.Y - 1; y <= max.Y + 1; y++)
            {
                PointF a = WorldToScreen(min.X - 1, y), b = WorldToScreen(max.X + 1, y);
                g.DrawLine(y == 0 ? axisPen : pen, a, b);
            }
        }

        private PointF[] ToScreen(IReadOnlyList<Point2D> polygon)
        {
            var result = new PointF[polygon.Count];
            for (int i = 0; i < polygon.Count; i++)
            {
                result[i] = ToScreen(polygon[i]);
            }
            return result;
        }

        /// <summary>
        /// Pixels colored by the scanline fill, in light blue. The borders of the squares are rounded to whole screen
        /// pixels, so that neighbors neither overlap nor leave a gap; large pixels are separated by a thin white line,
        /// and their centers are marked by a gray dot.
        /// </summary>
        private void DrawScanlineFill(Graphics g)
        {
            if (fillPixels.Count == 0)
            {
                return;
            }

            double s = fillPixelSide;
            double side = s * PixelsPerUnit;
            int gap = side >= 6 ? 1 : 0;
            var squares = new Rectangle[fillPixels.Count];
            for (int i = 0; i < squares.Length; i++)
            {
                Point2D p = fillPixels[i];
                PointF low = WorldToScreen((p.X - 0.5) * s, (p.Y - 0.5) * s);
                PointF high = WorldToScreen((p.X + 0.5) * s, (p.Y + 0.5) * s);
                int left = (int)Math.Round(low.X), right = (int)Math.Round(high.X);
                int top = (int)Math.Round(high.Y), bottom = (int)Math.Round(low.Y);
                squares[i] = new Rectangle(left, top, Math.Max(1, right - left - gap), Math.Max(1, bottom - top - gap));
            }

            SmoothingMode smoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            using (var brush = new SolidBrush(PixelColor))
            {
                g.FillRectangles(brush, squares);
            }
            g.SmoothingMode = smoothing;

            if (side >= 14)
            {
                const float r = 1.8f;
                using var centerBrush = new SolidBrush(Color.FromArgb(110, 110, 110));
                foreach (Point2D p in fillPixels)
                {
                    PointF c = WorldToScreen(p.X * s, p.Y * s);
                    g.FillEllipse(centerBrush, c.X - r, c.Y - r, 2 * r, 2 * r);
                }
            }
        }

        private void FillHull(Graphics g)
        {
            if (hull.Count >= 3)
            {
                using var fill = new SolidBrush(Color.FromArgb(40, 60, 120, 220));
                g.FillPolygon(fill, ToScreen(hull));
            }
        }

        /// <summary>
        /// The diameter with arrows at both ends, its endpoints circled, and the support lines through them,
        /// perpendicular to it: no point of the cloud lies beyond them.
        /// </summary>
        private void DrawDiameter(Graphics g)
        {
            if (diameter == null || diameter.SquaredDiameter == 0)
            {
                return;
            }
            PointF p = ToScreen(diameter.P), q = ToScreen(diameter.Q);
            float dx = q.X - p.X, dy = q.Y - p.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            if (length < 1)
            {
                return;
            }
            float nx = -dy / length, ny = dx / length;                  // perpendicular to the diameter
            float far = 2 * (ClientSize.Width + ClientSize.Height);
            using (var support = new Pen(DiameterColor, 1.5f))
            {
                foreach (PointF s in new[] { p, q })
                {
                    g.DrawLine(support, s.X - far * nx, s.Y - far * ny, s.X + far * nx, s.Y + far * ny);
                }
            }
            using (var arrow = new Pen(DiameterColor, 2f))
            {
                arrow.CustomStartCap = new AdjustableArrowCap(4f, 5f);
                arrow.CustomEndCap = new AdjustableArrowCap(4f, 5f);
                g.DrawLine(arrow, p, q);
            }
            const float r = 6f;
            using var ring = new Pen(DiameterColor, 2f);
            foreach (PointF s in new[] { p, q })
            {
                g.DrawEllipse(ring, s.X - r, s.Y - r, 2 * r, 2 * r);
            }
        }

        /// <summary>Polygon of the extreme points, inscribed in the hull: the points strictly inside are discarded.</summary>
        private void DrawFilterPolygon(Graphics g)
        {
            if (filter == null || filter.Polygon.Count < 2)
            {
                return;
            }

            PointF[] polygon = ToScreen(filter.Polygon);
            using var outline = new Pen(FilterColor, 1.5f) { LineJoin = LineJoin.Round };
            if (polygon.Length >= 3)
            {
                using var fill = new SolidBrush(Color.FromArgb(45, 255, 150, 40));
                g.FillPolygon(fill, polygon);
                g.DrawPolygon(outline, polygon);
            }
            else
            {
                g.DrawLine(outline, polygon[0], polygon[1]);
            }
        }

        private void DrawHullOutline(Graphics g)
        {
            int h = hull.Count;
            if (h == 0)
            {
                return;
            }

            PointF[] polygon = ToScreen(hull);
            using var outline = new Pen(Color.FromArgb(30, 70, 170), 2f) { LineJoin = LineJoin.Round };
            if (h >= 3)
            {
                g.DrawPolygon(outline, polygon);
            }
            else if (h == 2)
            {
                g.DrawLine(outline, polygon[0], polygon[1]);
            }

            // First edge drawn with an arrow: the direction of traversal (counterclockwise).
            if (h >= 2)
            {
                using var arrow = new Pen(Color.FromArgb(200, 40, 40), 2.5f)
                {
                    CustomEndCap = new AdjustableArrowCap(4.5f, 5.5f),
                };
                PointF a = polygon[0], b = polygon[1];
                float length = (float)Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
                float t = Math.Min(0.6f, 45f / Math.Max(length, 1f));
                g.DrawLine(arrow, a, new PointF(a.X + t * (b.X - a.X), a.Y + t * (b.Y - a.Y)));
            }
        }

        /// <summary>The points joined in their order, from a square on the first one.</summary>
        private void DrawPolyline(Graphics g)
        {
            if (!showPolyline || points.Count == 0)
            {
                return;
            }

            PointF[] line = ToScreen(points);
            using var pen = new Pen(Color.FromArgb(150, 90, 90, 90), 1f) { LineJoin = LineJoin.Round };
            if (line.Length >= 2)
            {
                g.DrawLines(pen, line);
            }
            if (fillPixels != null && line.Length >= 3)
            {
                // The polygon filled is the closed line: its last edge, back to the first point.
                using var closing = new Pen(Color.FromArgb(150, 90, 90, 90), 1f) { DashStyle = DashStyle.Dash };
                g.DrawLine(closing, line[line.Length - 1], line[0]);
            }
            using var startPen = new Pen(Color.FromArgb(90, 90, 90), 1.5f);
            g.DrawRectangle(startPen, line[0].X - 6, line[0].Y - 6, 12, 12);
        }

        private void DrawPoints(Graphics g)
        {
            float r = points.Count > 5000 ? 1.2f : points.Count > 500 ? 2f : 3f;
            using (var brush = new SolidBrush(Color.FromArgb(60, 60, 60)))
            using (var discardedBrush = new SolidBrush(Color.FromArgb(185, 185, 185)))
            {
                // With the filter, every point is drawn in light gray, then the kept points in dark gray on top.
                foreach (Point2D p in points)
                {
                    PointF s = ToScreen(p);
                    g.FillEllipse(filter == null ? brush : discardedBrush, s.X - r, s.Y - r, 2 * r, 2 * r);
                }
                if (filter != null)
                {
                    foreach (Point2D p in filter.Kept)
                    {
                        PointF s = ToScreen(p);
                        g.FillEllipse(brush, s.X - r, s.Y - r, 2 * r, 2 * r);
                    }
                }
            }

            float rv = r + 1.5f;
            if (filter != null)
            {
                // Extreme points: an orange ring around the vertex of the hull that they usually are.
                float re = rv + 2.5f;
                using var extremeBrush = new SolidBrush(FilterColor);
                foreach (Point2D p in filter.Polygon)
                {
                    PointF s = ToScreen(p);
                    g.FillEllipse(extremeBrush, s.X - re, s.Y - re, 2 * re, 2 * re);
                }
            }
            using (var vertexBrush = new SolidBrush(Color.FromArgb(30, 70, 170)))
            {
                foreach (Point2D p in hull)
                {
                    PointF s = ToScreen(p);
                    g.FillEllipse(vertexBrush, s.X - rv, s.Y - rv, 2 * rv, 2 * rv);
                }
            }

            if (hull.Count > 0)
            {
                // First vertex of the list returned by the algorithm.
                PointF s = ToScreen(hull[0]);
                float rf = rv + 1.5f;
                using var firstBrush = new SolidBrush(Color.FromArgb(200, 40, 40));
                g.FillEllipse(firstBrush, s.X - rf, s.Y - rf, 2 * rf, 2 * rf);
            }
        }

        /// <summary>Rank of each vertex, written outside the hull, away from its centroid.</summary>
        private void DrawVertexNumbers(Graphics g)
        {
            int h = hull.Count;
            if (!showVertexNumbers || h == 0 || h > 60)
            {
                return;
            }

            double cx = 0, cy = 0;
            foreach (Point2D p in hull)
            {
                PointF s = ToScreen(p);
                cx += s.X;
                cy += s.Y;
            }
            cx /= h;
            cy /= h;

            for (int i = 0; i < h; i++)
            {
                PointF s = ToScreen(hull[i]);
                double dx = s.X - cx, dy = s.Y - cy;
                double length = Math.Sqrt(dx * dx + dy * dy);
                if (length < 1e-9)
                {
                    dx = 0;
                    dy = -1;
                    length = 1;
                }
                string text = i.ToString(CultureInfo.InvariantCulture);
                SizeF size = g.MeasureString(text, LabelFont);
                float x = (float)(s.X + 13 * dx / length) - size.Width / 2;
                float y = (float)(s.Y + 13 * dy / length) - size.Height / 2;
                g.DrawString(text, LabelFont, i == 0 ? Brushes.Firebrick : Brushes.MidnightBlue, x, y);
            }
        }
    }
}
