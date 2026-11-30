using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ConvexHull.Core;

namespace ConvexHull.Viewer
{
    /// <summary>
    /// Main window: the algorithm chosen in the list box computes the hull of the cloud, which the canvas draws,
    /// optionally after Akl and Toussaint's filter. The cloud is generated from a distribution, or edited with the
    /// mouse. Melkman's algorithm reads the points as the vertices of a polygonal line, in their order: the canvas then
    /// draws the line, and the viewer checks whether it is simple. The fill button colors the pixels of the polygon drawn
    /// (the hull, or the line closed by its last edge) with the scanline algorithm.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>The random clouds lie in the square [−R, R]².</summary>
        private const long R = 1_000_000;

        /// <summary>Beyond this size, the naive algorithm is not run, to keep the window responsive.</summary>
        private const int SlowConvexHullLimit = 2000;

        /// <summary>Largest hull whose vertices are listed in the results box.</summary>
        private const int MaxListedVertices = 60;

        /// <summary>Beyond this size, the simplicity of the line, in O(n²), is not checked.</summary>
        private const int SimplicityCheckLimit = 3000;

        /// <summary>Beyond this size, the diameter is not checked against the n(n − 1)/2 pairs.</summary>
        private const int DiameterCheckLimit = 5000;

        /// <summary>
        /// The pixels of the fill are chosen so that the view box spans at most this many of them: they stay visible,
        /// and the fixed examples, up to the hand (83 units), are filled with pixels of side 1.
        /// </summary>
        private const int MaxFillPixelsAcross = 100;

        /// <summary>
        /// Beyond this size, the closed line is not filled: on a line that crosses itself thousands of times, the active
        /// list changes order at every line, and its sort by insertion becomes quadratic (1.2 s for 20,000 random points).
        /// </summary>
        private const int FillLineLimit = 3000;

        private const int GridIndex = 4;
        private const int SampleCloudIndex = 5;
        private const int StarIndex = 6;
        private const int SpiralIndex = 7;
        private const int HandIndex = 8;
        private const int MelkmanExampleIndex = 9;

        private static readonly string[] Distributions =
        {
            "Uniform in a square",
            "Uniform in a disk",
            "On a circle",
            "Gaussian",
            "Integer grid (collinear points)",
            "Sample cloud (15 points)",
            "Star-shaped polygon (simple line)",
            "Spiral (simple line)",
            "Hand contour (44 points)",
            "Melkman example (6 points)",
        };

        private readonly MelkmanHull melkman = new MelkmanHull();

        private readonly List<Point2D> points = new List<Point2D>();
        private string cloudDescription = "";

        /// <summary>Creates the window.</summary>
        public MainForm()
        {
            InitializeComponent();
        }

        private ConvexHullAlgorithm SelectedAlgorithm => lstAlgorithms.SelectedItem as ConvexHullAlgorithm;

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Compile every algorithm once, so that the first measured time does not include the JIT.
            foreach (ConvexHullAlgorithm algorithm in ConvexHullAlgorithms.All)
            {
                algorithm.ComputeHull(PointClouds.SampleCloud());
            }
            melkman.ComputeHull(PointClouds.MelkmanExample());
            AklToussaintFilter.Apply(PointClouds.SampleCloud());
            HullDiameter.Compute(PointClouds.SampleCloudHull());
            ScanlineFill.FillExact(PointClouds.SampleCloudHull(), (x, y) => { });
            ScanlineFill.Fill(new[] { (0.0, 0.0), (2.0, 0.0), (1.0, 2.0) }, (x, y) => { });

            cboDistribution.Items.AddRange(Distributions);
            cboDistribution.SelectedIndex = SampleCloudIndex;
            canvas.Points = points;
            GenerateCloud();

            foreach (ConvexHullAlgorithm algorithm in ConvexHullAlgorithms.All)
            {
                lstAlgorithms.Items.Add(algorithm);
            }
            lstAlgorithms.Items.Add(melkman);
            lstAlgorithms.SelectedIndex = 1; // JarvisMarch; selecting computes the hull
        }

        private void lstAlgorithms_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConvexHullAlgorithm algorithm = SelectedAlgorithm;
            if (algorithm != null)
            {
                lblComplexity.Text = $"Time: {algorithm.Complexity}";
                ComputeHull();
            }
        }

        private void cboDistribution_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool random = !IsFixed(cboDistribution.SelectedIndex);
            nudCount.Enabled = random;
            nudSeed.Enabled = random;
        }

        /// <summary>The distributions that always give the same points, without count nor seed.</summary>
        private static bool IsFixed(int distribution) =>
            distribution == SampleCloudIndex || distribution == HandIndex || distribution == MelkmanExampleIndex;

        private void btnGenerate_Click(object sender, EventArgs e) => GenerateCloud();

        private void btnClear_Click(object sender, EventArgs e)
        {
            points.Clear();
            cloudDescription = "empty cloud";
            ComputeHull();
        }

        private void chkNumbers_CheckedChanged(object sender, EventArgs e) =>
            canvas.ShowVertexNumbers = chkNumbers.Checked;

        private void chkAklToussaint_CheckedChanged(object sender, EventArgs e) => ComputeHull();

        private void chkScanlineFill_CheckedChanged(object sender, EventArgs e) => ComputeHull();

        private void chkDiameter_CheckedChanged(object sender, EventArgs e) => ComputeHull();

        private void btnCompare_Click(object sender, EventArgs e) => CompareAlgorithms();

        private void canvas_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point2D p = canvas.ScreenToWorld(e.Location);
                if (Math.Abs(p.X) > Geometry.MaxCoordinate || Math.Abs(p.Y) > Geometry.MaxCoordinate || points.Contains(p))
                {
                    return;
                }
                points.Add(p);
            }
            else if (e.Button == MouseButtons.Right)
            {
                int nearest = NearestPoint(e.Location, 10);
                if (nearest < 0)
                {
                    return;
                }
                points.RemoveAt(nearest);
            }
            else
            {
                return;
            }

            if (!cloudDescription.EndsWith("(edited)", StringComparison.Ordinal))
            {
                cloudDescription += " (edited)";
            }
            ComputeHull();
        }

        private void canvas_MouseMove(object sender, MouseEventArgs e) =>
            lblMouse.Text = canvas.ScreenToWorld(e.Location).ToString();

        private void canvas_MouseLeave(object sender, EventArgs e) => lblMouse.Text = "";

        /// <summary>Index of the point closest to a screen position, within a radius in pixels, or −1.</summary>
        private int NearestPoint(Point screen, double radius)
        {
            int best = -1;
            double bestDistance = radius * radius;
            for (int i = 0; i < points.Count; i++)
            {
                PointF s = canvas.WorldToScreen(points[i].X, points[i].Y);
                double dx = s.X - screen.X, dy = s.Y - screen.Y;
                double d = dx * dx + dy * dy;
                if (d <= bestDistance)
                {
                    best = i;
                    bestDistance = d;
                }
            }
            return best;
        }

        /// <summary>Replaces the cloud by a new one, drawn from the selected distribution.</summary>
        private void GenerateCloud()
        {
            int n = (int)nudCount.Value;
            int seed = (int)nudSeed.Value;
            var random = new Random(seed);
            int distribution = cboDistribution.SelectedIndex;

            IEnumerable<Point2D> cloud;
            RectangleF box = new RectangleF(-R, -R, 2 * R, 2 * R);
            switch (distribution)
            {
                case 0:
                    cloud = PointClouds.Square(n, R, random);
                    break;
                case 1:
                    cloud = PointClouds.Disk(n, R, random);
                    break;
                case 2:
                    cloud = PointClouds.Circle(n, R, random);
                    break;
                case 3:
                    cloud = PointClouds.Gaussian(n, R, random);
                    break;
                case GridIndex:
                    int side = PointClouds.GridSide(n);
                    cloud = PointClouds.Grid(n, side, random);
                    box = new RectangleF(0, 0, side, side);
                    break;
                case StarIndex:
                    cloud = PointClouds.StarShapedPolygon(n, R, random);
                    break;
                case SpiralIndex:
                    cloud = PointClouds.Spiral(n, R, random);
                    break;
                case HandIndex:
                    cloud = PointClouds.HandContour();
                    box = new RectangleF(-3, 0, 70, 77);
                    break;
                case MelkmanExampleIndex:
                    cloud = PointClouds.MelkmanExample();
                    box = new RectangleF(0, 0, 5, 4);
                    break;
                default:
                    cloud = PointClouds.SampleCloud();
                    box = new RectangleF(0, 0, 10, 7);
                    break;
            }

            points.Clear();
            points.AddRange(cloud);

            float pad = Math.Max(1f, 0.04f * Math.Max(box.Width, box.Height));
            canvas.ViewBox = RectangleF.Inflate(box, pad, pad);

            if (IsFixed(distribution))
            {
                cloudDescription = Distributions[distribution];
            }
            else
            {
                cloudDescription = $"{Distributions[distribution]}, seed {seed}";
                // Next click on "Generate": a new cloud.
                nudSeed.Value = seed < nudSeed.Maximum ? seed + 1 : nudSeed.Minimum;
            }
            ComputeHull();
        }

        /// <summary>
        /// Runs the selected algorithm on the cloud, after Akl and Toussaint's filter if it is checked, and shows the
        /// hull. Melkman's algorithm is never filtered: the kept points would not form a simple line in general.
        /// </summary>
        private void ComputeHull()
        {
            ConvexHullAlgorithm algorithm = SelectedAlgorithm;
            if (algorithm == null)
            {
                return;
            }

            bool isMelkman = algorithm is MelkmanHull;
            canvas.Points = points;
            canvas.ShowPolyline = isMelkman;
            Measurement<AklToussaintResult> filter = chkAklToussaint.Checked && !isMelkman ? RunFilter() : null;
            canvas.Filter = filter?.Value;
            IReadOnlyList<Point2D> input = filter != null ? filter.Value.Kept : points;

            var text = new StringBuilder();
            if (filter != null)
            {
                AppendFilter(text, filter);
            }
            else if (chkAklToussaint.Checked)
            {
                text.AppendLine("Akl-Toussaint filter not applied: the kept");
                text.AppendLine("points would not form a simple line.");
                text.AppendLine();
            }

            if (algorithm is SlowConvexHull && input.Count > SlowConvexHullLimit)
            {
                canvas.Hull = null;
                canvas.SetScanlineFill(null, 1);
                canvas.SetDiameter(null);
                lblStatus.Text = $"{algorithm.Name} is limited to {SlowConvexHullLimit:N0} points in the viewer "
                    + (filter != null ? $"({input.Count:N0} points kept by the filter)." : $"(n = {points.Count:N0}).");
                txtResults.Text = text.ToString();
                return;
            }

            Measurement<List<Point2D>> m = Run(algorithm, input);
            canvas.Hull = m.Value;
            if (filter == null)
            {
                lblStatus.Text = $"{algorithm.Name}: n = {points.Count:N0}, h = {m.Value.Count:N0}, "
                    + $"{m.OrientationTests:N0} orientation tests, {m.Milliseconds:0.###} ms    —    {cloudDescription}";
            }
            else
            {
                lblStatus.Text = $"{AklToussaintFilter.Name} + {algorithm.Name}: n = {points.Count:N0}, "
                    + $"{input.Count:N0} kept, h = {m.Value.Count:N0}, "
                    + $"{filter.OrientationTests:N0} + {m.OrientationTests:N0} orientation tests, "
                    + $"{filter.Milliseconds:0.###} + {m.Milliseconds:0.###} ms    —    {cloudDescription}";
            }
            if (isMelkman && !AppendLineCheck(text, m.Value))
            {
                lblStatus.Text = "NOT THE HULL (the line is not simple)    —    " + lblStatus.Text;
            }

            if (!chkScanlineFill.Checked)
            {
                canvas.SetScanlineFill(null, 1);
            }
            else if (isMelkman && points.Count > FillLineLimit)
            {
                canvas.SetScanlineFill(null, 1);
                text.AppendLine($"{ScanlineFill.Name} not run: the closed line");
                text.AppendLine($"is limited to {FillLineLimit:N0} points in the viewer.");
                text.AppendLine();
            }
            else if (isMelkman)
            {
                AppendFill(text, points, $"the closed line (n = {points.Count:N0})", false);
            }
            else
            {
                AppendFill(text, m.Value, $"the hull (h = {m.Value.Count:N0})", true);
            }

            if (chkDiameter.Checked && m.Value.Count > 0)
            {
                Measurement<DiameterResult> diameter = Measure(() => HullDiameter.Compute(m.Value));
                canvas.SetDiameter(diameter.Value);
                AppendDiameter(text, diameter);
            }
            else
            {
                canvas.SetDiameter(null);
            }

            text.AppendLine($"{algorithm.Name}: h = {m.Value.Count}");
            if (m.Value.Count > 0 && m.Value.Count <= MaxListedVertices)
            {
                text.AppendLine("Vertices, counterclockwise:");
                for (int i = 0; i < m.Value.Count; i++)
                {
                    text.AppendLine($"{i,4}  {m.Value[i]}");
                }
            }
            txtResults.Text = text.ToString();
        }

        /// <summary>
        /// Writes the diameter computed on the hull by the rotating calipers, its
        /// cost, and checks it against the n(n − 1)/2 pairs of points when the cloud is small enough.
        /// </summary>
        private void AppendDiameter(StringBuilder text, Measurement<DiameterResult> diameter)
        {
            DiameterResult d = diameter.Value;
            text.AppendLine($"{HullDiameter.Name}, rotating calipers");
            text.AppendLine($"  d² = {d.SquaredDiameter:N0}, d = {d.Diameter:0.###}");
            text.AppendLine($"  from {d.P} to {d.Q}");
            text.AppendLine($"  h = {d.HullSize:N0}, {d.Comparisons:N0} area comparisons, {diameter.Milliseconds:0.###} ms");
            if (points.Count > DiameterCheckLimit)
            {
                text.AppendLine($"  pairs not checked (n > {DiameterCheckLimit:N0})");
            }
            else
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                long best = 0;
                for (int i = 0; i < points.Count; i++)
                {
                    for (int k = i + 1; k < points.Count; k++)
                    {
                        best = Math.Max(best, Geometry.SquaredNorm(points[i] - points[k]));
                    }
                }
                stopwatch.Stop();
                long pairs = (long)points.Count * (points.Count - 1) / 2;
                text.AppendLine($"  {pairs:N0} pairs: {(best == d.SquaredDiameter ? "same d²" : $"d² = {best:N0}, DIFFERENT")}, "
                    + $"{stopwatch.Elapsed.TotalMilliseconds:0.###} ms");
            }
            text.AppendLine();
        }

        /// <summary>
        /// Melkman's algorithm requires a simple line: writes whether the line is simple, if it is small enough to be
        /// checked, and whether the hull is the one of Andrew's algorithm.
        /// </summary>
        /// <returns>True if Melkman's hull is the hull of the points.</returns>
        private bool AppendLineCheck(StringBuilder text, List<Point2D> hull)
        {
            bool sameHull = ConvexHullAlgorithms.SameHull(hull, new MonotoneChain().ComputeHull(points));
            string simple = points.Count > SimplicityCheckLimit ? $"not checked (n > {SimplicityCheckLimit:N0})"
                : Polyline.IsSimple(points) ? "yes" : "NO";
            text.AppendLine($"Simple polygonal line: {simple}");
            text.AppendLine(sameHull ? "Same hull as MonotoneChain." : "NOT THE HULL: the line is not simple.");
            text.AppendLine();
            return sameHull;
        }

        /// <summary>
        /// Fills a polygon with <see cref="ScanlineFill.FillExact"/>, shows its pixels and writes the sizes on which the
        /// time depends. The pixels are squares of side s centered on the points (s x; s y), with s chosen from the view
        /// box: s = 1 on the fixed examples. The floating-point version, <see cref="ScanlineFill.Fill"/>, is run on the
        /// same pixels, to count the pixels that its rounding errors color wrongly.
        /// </summary>
        /// <param name="text">The results, to which the sizes are added.</param>
        /// <param name="polygon">The vertices of the polygon, in order; it may be non-simple (even-odd rule).</param>
        /// <param name="description">Name of the polygon, for the results.</param>
        /// <param name="isHull">True if the polygon is the hull, convex: its area is compared with the number of pixels.</param>
        private void AppendFill(StringBuilder text, IReadOnlyList<Point2D> polygon, string description, bool isHull)
        {
            long s = FillPixelSide(canvas.ViewBox);
            var pixels = new List<Point2D>();
            Stopwatch stopwatch = Stopwatch.StartNew();
            ScanlineFillResult result = ScanlineFill.FillExact(polygon, (x, y) => pixels.Add(new Point2D(x, y)), s);
            stopwatch.Stop();
            canvas.SetScanlineFill(pixels, s);

            var differ = new HashSet<Point2D>();
            (double X, double Y)[] scaled = polygon.Select(p => ((double)p.X / s, (double)p.Y / s)).ToArray();
            ScanlineFill.Fill(scaled, (x, y) => differ.Add(new Point2D(x, y)));
            differ.SymmetricExceptWith(pixels);

            text.AppendLine($"{ScanlineFill.Name}, exact version");
            text.AppendLine($"  polygon: {description}");
            text.AppendLine(s == 1 ? "  pixels of side 1, centered on integer points"
                : $"  pixels of side s = {s:N0}, centers (s x; s y)");
            text.AppendLine($"  |E| = {result.Edges:N0} edges, H = {result.Lines:N0} lines, n_a = {result.MaxActiveEdges:N0}");
            text.AppendLine($"  N = {result.Pixels:N0} pixels, {stopwatch.Elapsed.TotalMilliseconds:0.###} ms");
            if (isHull)
            {
                text.AppendLine($"  area of the hull / s² = {Area(polygon) / ((double)s * s):N1}");
            }
            text.AppendLine($"  floating-point version: {differ.Count:N0} pixels differ");
            text.AppendLine();
        }

        /// <summary>
        /// Side of the pixels of the fill: the smallest of 1, 2, 5, 10, 20, 50… with which the view box spans at most
        /// <see cref="MaxFillPixelsAcross"/> pixels. It depends on the cloud only, not on the size of the window.
        /// </summary>
        private static long FillPixelSide(RectangleF viewBox)
        {
            double extent = Math.Max(viewBox.Width, viewBox.Height);
            for (long power = 1; ; power *= 10)
            {
                foreach (long m in new long[] { 1, 2, 5 })
                {
                    if (extent <= (double)MaxFillPixelsAcross * m * power)
                    {
                        return m * power;
                    }
                }
            }
        }

        /// <summary>Area of a simple polygon, by the shoelace formula.</summary>
        private static double Area(IReadOnlyList<Point2D> polygon)
        {
            double twice = 0;
            for (int i = 0; i < polygon.Count; i++)
            {
                twice += Geometry.Cross(polygon[i], polygon[(i + 1) % polygon.Count]);
            }
            return Math.Abs(twice) / 2;
        }

        /// <summary>
        /// Runs the five algorithms on the cloud, and checks that they return the same hull. If the filter is checked,
        /// each algorithm is also run on the points kept by the filter, and the cost of the filter is added to its own.
        /// Melkman's algorithm comes last, apart: its hull is the same only if the points form a simple line.
        /// </summary>
        private void CompareAlgorithms()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var text = new StringBuilder();
                text.AppendLine($"n = {points.Count:N0}");
                Measurement<AklToussaintResult> filter = null;
                if (chkAklToussaint.Checked)
                {
                    filter = RunFilter();
                    AppendFilter(text, filter);
                    text.AppendLine("\"+ filter\": filter and algorithm together");
                }
                text.AppendLine($"{"Algorithm",-15}{"h",6}{"tests",13}{"ms",10}");

                List<Point2D> reference = null;
                bool identical = true;
                void Row(string label, ConvexHullAlgorithm algorithm, IReadOnlyList<Point2D> input, long tests, double milliseconds)
                {
                    if (algorithm is SlowConvexHull && input.Count > SlowConvexHullLimit)
                    {
                        text.AppendLine($"{label,-15} skipped ({input.Count:N0} > {SlowConvexHullLimit:N0} points)");
                        return;
                    }

                    Measurement<List<Point2D>> m = Run(algorithm, input);
                    text.AppendLine($"{label,-15}{m.Value.Count,6}{tests + m.OrientationTests,13:N0}"
                        + $"{milliseconds + m.Milliseconds,10:0.000}");
                    if (reference == null)
                    {
                        reference = m.Value;
                    }
                    else if (!ConvexHullAlgorithms.SameHull(reference, m.Value))
                    {
                        identical = false;
                    }
                }

                foreach (ConvexHullAlgorithm algorithm in ConvexHullAlgorithms.All)
                {
                    Row(algorithm.Name, algorithm, points, 0, 0);
                    if (filter != null)
                    {
                        Row("  + filter", algorithm, filter.Value.Kept, filter.OrientationTests, filter.Milliseconds);
                    }
                }
                Measurement<List<Point2D>> mm = Run(melkman, points);
                text.AppendLine($"{melkman.Name,-15}{mm.Value.Count,6}{mm.OrientationTests,13:N0}{mm.Milliseconds,10:0.000}");
                if (filter != null)
                {
                    text.AppendLine($"{"  + filter",-15} not applicable");
                }

                text.AppendLine();
                text.AppendLine(identical ? "All the hulls are identical." : "THE HULLS DIFFER!");
                if (reference != null)
                {
                    text.AppendLine(ConvexHullAlgorithms.SameHull(reference, mm.Value) ? "MelkmanHull: same hull."
                        : "MelkmanHull: different hull, the points do not form a simple line.");
                }
                txtResults.Text = text.ToString();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>Writes the size of the polygon, the number of kept points and the cost of the filter.</summary>
        private void AppendFilter(StringBuilder text, Measurement<AklToussaintResult> filter)
        {
            int kept = filter.Value.Kept.Count;
            double percent = points.Count == 0 ? 0 : 100.0 * kept / points.Count;
            text.AppendLine($"{AklToussaintFilter.Name}: m = {filter.Value.Polygon.Count}");
            text.AppendLine($"  {kept:N0} points kept ({percent:0.##} %), {points.Count - kept:N0} discarded");
            text.AppendLine($"  {filter.OrientationTests:N0} orientation tests, {filter.Milliseconds:0.000} ms");
            text.AppendLine();
        }

        private Measurement<AklToussaintResult> RunFilter() => Measure(() => AklToussaintFilter.Apply(points));

        private Measurement<List<Point2D>> Run(ConvexHullAlgorithm algorithm, IReadOnlyList<Point2D> input) =>
            Measure(() => algorithm.ComputeHull(input));

        /// <summary>Runs a computation, counting its orientation tests and measuring its time.</summary>
        private Measurement<T> Measure<T>(Func<T> computation)
        {
            Cursor previous = Cursor;
            Cursor = Cursors.WaitCursor;
            try
            {
                Geometry.ResetOrientationCount();
                Stopwatch stopwatch = Stopwatch.StartNew();
                T value = computation();
                stopwatch.Stop();
                return new Measurement<T>(value, Geometry.OrientationCount, stopwatch.Elapsed.TotalMilliseconds);
            }
            finally
            {
                Cursor = previous;
            }
        }

        private sealed record Measurement<T>(T Value, long OrientationTests, double Milliseconds);
    }
}
