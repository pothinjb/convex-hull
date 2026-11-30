# ConvexHull

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
![C#](https://img.shields.io/badge/language-C%23-239120.svg)
![.NET](https://img.shields.io/badge/.NET-5.0-512BD4.svg)
![Tests: MSTest](https://img.shields.io/badge/tests-MSTest-blue.svg)
![Viewer: Windows Forms](https://img.shields.io/badge/viewer-Windows%20Forms-0078D6.svg)

> 📖 **Companion book (in French):** this code accompanies the chapter on convex hulls of a French book on algorithms, which presents and analyzes these algorithms.

A **C# implementation of five convex hull algorithms in the plane** — the naive algorithm, the Jarvis march, Graham's scan, Andrew's monotone chain and QuickHull — and of **Melkman's algorithm** for simple polygonal lines, with three companions: **Akl and Toussaint's filter**, the **diameter by the rotating calipers** and the **scanline fill** of a polygon. An **MSTest suite** checks them against each other, and a **Windows Forms viewer** runs them on the same cloud and counts their orientation tests.

As in the companion repositories [sorting-algorithms](https://github.com/pothinjb/sorting-algorithms) and [douglas-peucker](https://github.com/pothinjb/douglas-peucker), **readability comes first**: the code keeps the usual notations of the algorithms (P, H, S, p, q, r, θ, h), each algorithm is a class of its own, and every geometric computation is exact on integers.

![The viewer on 2,000 points of a Gaussian distribution, with Akl and Toussaint's filter and the diameter: the octagon of the extreme points leaves 31 points, whose hull has 16 vertices](imgs/convex-hull.png)

*The viewer on 2,000 points of a Gaussian distribution (seed 3), with Akl and Toussaint's filter and the diameter. The octagon of the extreme points (in orange) leaves 31 points out of 2,000 (in dark gray, the discarded points in light gray); the Jarvis march finds among them the h = 16 vertices of the hull (in blue, numbered counterclockwise from the first one, in red) with 496 orientation tests, instead of 32,000 without the filter. The diameter (in red) joins the vertices 1 and 9, between two parallel support lines.*

## The algorithms

The convex hull of a finite set of points is the smallest convex polygon that contains them; its vertices are points of the set. Every algorithm reduces to a single predicate, the **orientation** of three points a, b, p: the sign of the cross product (b − a) ⊙ (p − a), positive if p is to the left of a → b, negative if it is to the right, zero if the three points are collinear.

| Algorithm | Class | Idea | Time |
|---|---|---|---|
| Naive | `SlowConvexHull` | (p, q) is an edge, traversed counterclockwise, iff no point is to the right of p → q and the points collinear with p and q lie on [pq]; the edges are then chained | O(n³) |
| Jarvis march (gift wrapping) | `JarvisMarch` | from the leftmost point, the next vertex is the point q with no point to the right of p → q (the farthest one among collinear candidates) | Θ(nh) |
| Graham's scan | `GrahamScan` | sort by angle around the lowest point, then one scan with a stack that keeps only the strict left turns | O(n log n) |
| Andrew's monotone chain | `MonotoneChain` | lexicographic sort, then the lower hull from left to right and the upper hull from right to left, with the same stack | O(n log n) |
| QuickHull | `QuickHull` | the chord between the extreme points splits the cloud; on each side, the point farthest from the chord is a vertex, the points of the triangle are discarded, and both new chords are processed recursively | O(n log n) on average, O(n²) worst case |
| Melkman's algorithm | `MelkmanHull` | for the vertices of a **simple polygonal line**, in their order: a double-ended queue holds the hull of the vertices already seen, and two orientation tests decide whether the next vertex is ignored | Θ(n) |

n is the number of points and h the number of vertices of the hull. The naive algorithm, which needs no sort and no clever structure, serves as a reference on small clouds; the Jarvis march is output-sensitive, fast when h is small and quadratic when all the points are extreme; Melkman's algorithm, the only linear one, requires a simple line.

The three companions use the hull or prepare it:

- **Akl and Toussaint's filter** (`AklToussaintFilter`) — the points extreme in eight directions form a convex polygon inscribed in the hull; every point strictly inside it can be discarded before running any algorithm, for at most eight orientation tests per point, in Θ(n).
- **Diameter by the rotating calipers** (`HullDiameter`) — the largest distance between two points is reached by two antipodal vertices of the hull, which a single turn around the hull enumerates: Θ(h) once the hull is known, instead of Θ(n²) for the comparison of every pair.
- **Scanline fill** (`ScanlineFill`) — colors the pixels whose center is inside a polygon (the hull, for example), by the even-odd rule, one line of the image at a time, with a table of edges and a list of active edges: O(n log n + H n_a + N) for H lines, at most n_a active edges per line and N pixels.

## Projects

| Project | Content |
|---|---|
| `ConvexHull.Core` | The six hull algorithms, the orientation predicate and its counter, Akl and Toussaint's filter, the diameter, the scanline fill (real and exact versions), the simplicity test of a polygonal line, and point cloud generators (class library) |
| `ConvexHull.Tests` | MSTest suite: the sample cloud checked vertex by vertex, all the algorithms against each other and against the definition on random clouds and on every subset of small grids, degenerate cases, Melkman's algorithm on simple lines, the filter, the diameter against every pair, the fill against a direct even-odd test of every pixel |
| `ConvexHull.Viewer` | Windows Forms application: generated or mouse-edited cloud, choice of the algorithm, filter, diameter and fill on demand, comparison of all the algorithms on the same cloud |

## Getting started

### Prerequisites

- A [.NET SDK](https://dotnet.microsoft.com/download), 5.0 or later (tested with the .NET 10 SDK).
- The [.NET 5.0 runtime](https://dotnet.microsoft.com/download/dotnet/5.0) to run the tests and the viewer: the *.NET Runtime* for the tests, the *.NET Desktop Runtime* for the viewer (both come with the .NET 5.0 SDK).
- Windows for the viewer. The library and the tests do not depend on Windows.

The projects target `net5.0`, which is out of support: the target is chosen on purpose, to stay consistent with the companion repositories, and the warning NETSDK1138 is silenced in `Directory.Build.props`.

Open `ConvexHull.sln` in Visual Studio 2022 or later, or in JetBrains Rider; in Visual Studio Code, install the [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit). Everything also works from the command line with the `dotnet` CLI.

### Build, test and run

```bash
git clone https://github.com/pothinjb/convex-hull.git
cd convex-hull

dotnet build ConvexHull.sln
dotnet test ConvexHull.Tests
dotnet run -c Release --project ConvexHull.Viewer
```

Run a single test class:

```bash
dotnet test ConvexHull.Tests --filter "FullyQualifiedName~SampleCloudTests"
```

Run the viewer in Release to compare the times: the timings below were measured in Release.

### Usage

```csharp
using System;
using System.Collections.Generic;
using ConvexHull.Core;

Point2D[] cloud = PointClouds.SampleCloud();                    // 15 points, 8 of them are vertices

// Any of the five general algorithms: the vertices, counterclockwise, without collinear vertices
List<Point2D> hull = new MonotoneChain().ComputeHull(cloud);
// (0;3) (1;1) (4;0) (8;1) (10;3) (9;6) (6;7) (2;6)

// The orientation tests are counted, per thread
Geometry.ResetOrientationCount();
new JarvisMarch().ComputeHull(cloud);
long tests = Geometry.OrientationCount;                         // 120 = hn = 8 × 15

// The first vertex depends on the algorithm: Graham's scan starts at the lowest point
List<Point2D> graham = new GrahamScan().ComputeHull(cloud);     // (4;0) (8;1) … (0;3) (1;1)
bool same = ConvexHullAlgorithms.SameHull(hull, graham);        // true

// Akl and Toussaint's filter, then any algorithm on the kept points
AklToussaintResult filter = AklToussaintFilter.Apply(cloud);    // polygon of m = 8 points, 9 points kept
List<Point2D> filtered = new QuickHull().ComputeHull(filter.Kept);   // the same hull

// Diameter by the rotating calipers, in Θ(h) once the hull is known
DiameterResult d = HullDiameter.Compute(hull);                  // d² = 100, from (10;3) to (0;3), 19 comparisons

// Melkman's algorithm: the vertices of a simple polygonal line, in their order
Point2D[] hand = PointClouds.HandContour();                     // 44 vertices
bool simple = Polyline.IsSimple(hand);                          // true
List<Point2D> handHull = new MelkmanHull().ComputeHull(hand);   // 14 vertices

// Exact scanline fill of a polygon with integer vertices
var pixels = new List<Point2D>();
ScanlineFillResult fill = ScanlineFill.FillExact(hull, (x, y) => pixels.Add(new Point2D(x, y)));
// N = 49 pixels for an area of 49.5, H = 7 lines, n_a = 2 active edges

foreach (ConvexHullAlgorithm algorithm in ConvexHullAlgorithms.All)
{
    Geometry.ResetOrientationCount();
    List<Point2D> h = algorithm.ComputeHull(cloud);
    Console.WriteLine($"{algorithm.Name,-15}{algorithm.Complexity,-42}{Geometry.OrientationCount,4} tests, from {h[0]}");
}
```

The last loop prints:

```
SlowConvexHull O(n³)                                      727 tests, from (0;3)
JarvisMarch    Θ(nh)                                      120 tests, from (0;3)
GrahamScan     O(n log n)                                 105 tests, from (4;0)
MonotoneChain  O(n log n)                                  46 tests, from (0;3)
QuickHull      O(n log n) on average, O(n²) worst case     64 tests, from (0;3)
```

The input cloud is copied, never modified. Every public type and member carries XML documentation (cost, preconditions, conventions), so IntelliSense is the quickest way to explore the API.

## Design

- `Point2D` has **integer** coordinates (`long`), bounded by `Geometry.MaxCoordinate` = 2³⁰ − 1: the differences of coordinates stay below 2³¹, their products below 2⁶², and a cross product below 2⁶³. Every orientation test is therefore **exact**, without any tolerance ε: three collinear points are always seen as collinear. The natural order of `Point2D` is the lexicographic order (x, then y), and it formats as `(x;y)`.
- `Geometry.Orientation(a, b, p)` returns +1, −1 or 0. Each call increments a per-thread counter (`OrientationCount`, `ResetOrientationCount`): this is the cost measured by the tests and the viewer. The other primitives (`Cross`, `Dot`, `SquaredNorm`, `OnSegment`) are not counted.
- `ConvexHullAlgorithm` is the base class of the six algorithms: `ComputeHull` checks the coordinates, removes the duplicates (every algorithm assumes distinct points), then calls the algorithm itself on a private array, which it may reorder. `Name` and `Complexity` are displayed by the viewer. `ConvexHullAlgorithms.All` lists the five algorithms that accept any cloud; Melkman's algorithm, which requires a simple line, is apart.
- **Conventions**, the same for every algorithm: the vertices are returned counterclockwise; a point collinear with two consecutive vertices is not a vertex; if all the points are collinear, the hull is the segment joining the two extreme points, described by its two vertices. Only the first vertex differs: the leftmost point (lowest on ties) for Jarvis, Andrew and QuickHull, the lowest point (leftmost on ties) for Graham, the last vertex added for Melkman, the first input point that is a vertex for the naive algorithm. `ConvexHullAlgorithms.Normalize` rotates a hull to start at its lexicographically smallest vertex, and `SameHull` compares two hulls.
- The collinear points are handled by each algorithm without a special case: the strict left turns of the stacks of Graham, Andrew and Melkman (a point is popped when the turn is ≤ 0), the farthest candidate of the Jarvis march, the segment test of the naive algorithm, and, for QuickHull, the points strictly to the right of a chord, with ties on the farthest line broken by the projection on the chord.
- `AklToussaintResult` gives the polygon of the m ≤ 8 distinct extreme points (counterclockwise) and the kept points, in the order of the input; nothing is filtered when m < 3.
- `DiameterResult` gives the squared diameter d (exact), √d, the two vertices that reach it, h and the number of area comparisons, at most 3h. `HullDiameter.OfPoints` computes the hull with Andrew's algorithm first. The distance to an edge is compared without division, through twice the area of a triangle.
- `ScanlineFill.Fill` works with real coordinates and accumulates the increment k = Δx/Δy in floating point; `ScanlineFill.FillExact` takes integer vertices and a pixel side s, and keeps the abscissa of each cut as x = q + r/(s Δy), without any floating-point computation (active edges compared on 128 bits). Each edge is half-open (y_A ≤ y < y_B), so that a vertex where the contour crosses a line is counted once, and two polygons sharing an edge share its pixels without overlap. `ScanlineFillResult` gives |E|, H, n_a and N.
- `PointClouds` provides the sample cloud of 15 points and its hull, five random distributions (uniform in a square or a disk, on a circle, Gaussian, integer grid full of collinear points), and simple lines for Melkman's algorithm: a small step-by-step example, the contour of a hand (44 vertices), random star-shaped polygons and outward spirals.

## Edge cases

- No point gives an empty hull, a single point (or several copies of it) a hull of one vertex, two distinct points or collinear points a hull of two vertices. Duplicates are ignored.
- A `null` collection throws `ArgumentNullException`; a coordinate beyond `Geometry.MaxCoordinate` in absolute value throws `ArgumentOutOfRangeException`.
- `MelkmanHull` on a line that is **not simple** may return a wrong polygon, though always convex and counterclockwise: on the line (0;0), (1;3), (0;3), (3;0), whose last segment crosses the first one, the vertex (3;0) is ignored. `Polyline.IsSimple` checks the input in O(n²).
- `HullDiameter.Compute` throws `ArgumentException` on an empty hull, and is also right on a hull of one vertex (d = 0) or two.
- `ScanlineFill` colors nothing for fewer than three vertices, a flat polygon or a polygon between two lines of pixels; a polygon that crosses itself is filled by the even-odd rule (the center of a pentagram stays empty).

## Notes

- **Sample cloud.** The tests check every value on `PointClouds.SampleCloud`: its 8 vertices for every algorithm, Graham's final stack from (4;0), the hn = 120 orientation tests of the Jarvis march, the diameter 10 from (0;3) to (10;3), and the 49 pixels of its hull for an area of 49.5.
- **Points on a circle.** 20,000 points of the circle of radius 10⁶, rounded to integers, have only h = 7,160 vertices: two neighbors are about 314 apart, the arc between them bulges by only 314²/(8 · 10⁶) ≈ 0.01, while rounding moves a point by up to 0.7. The circle is still the worst case of the Jarvis march.
- **Floating point.** On the contour of the hand, the floating-point `Fill` and the exact `FillExact` differ on 8 pixels out of 2,652: edges of slopes such as Δx/Δy = −1/3 pass exactly through pixel centers, which the repeated additions of k move to one side or the other. The test `FloatingPointErrorsOnTheHandContour` checks that every pixel that differs has its center on an edge.
- **Melkman's algorithm.** On the step-by-step example, the final queue (P[5], P[4], P[0], P[1], P[5]) gives the hull (4;4), (0;2), (1;0), (5;0); on the hand, 185 orientation tests for 44 vertices. Each vertex is added and removed at most once at each end of the queue, which the test `LinearNumberOfOrientationTests` checks on outward spirals, where every vertex lies outside the hull of the previous ones.

## Measured cost

Clouds of n = 20,000 points (the largest of the viewer), seed 1, radius R = 10⁶, in Release, best of 5 runs after a warm-up. The orientation tests are the ones the viewer shows for the same cloud.

| Cloud | h | Jarvis | Graham | Andrew | QuickHull | Filter (points kept) |
|---|---:|---:|---:|---:|---:|---:|
| Uniform in a square | 38 | 760,000 | 349,884 | 79,952 | 91,080 | 158,842 (289) |
| Uniform in a disk | 88 | 1,760,000 | 354,736 | 79,903 | 100,260 | 153,265 (2,067) |
| On a circle | 7,160 | 143,200,000 | 344,565 | 72,823 | 473,464 | 90,499 (20,000) |
| Gaussian | 23 | 460,000 | 358,906 | 79,969 | 82,284 | 159,785 (69) |
| Integer grid | 9 | 180,000 | 348,639 | 79,682 | 80,978 | 158,211 (427) |

*Orientation tests.*

| Cloud | Jarvis | Graham | Andrew | QuickHull | Filter alone |
|---|---:|---:|---:|---:|---:|
| Uniform in a square | 6.4 / 3.2 ms | 6.8 / 3.2 ms | 3.7 / 3.2 ms | 3.4 / 3.2 ms | 3.1 ms |
| Uniform in a disk | 13.7 / 4.2 ms | 7.0 / 3.3 ms | 3.9 / 3.0 ms | 3.7 / 3.3 ms | 2.7 ms |
| On a circle | 966 / 975 ms | 6.9 / 9.1 ms | 3.7 / 6.2 ms | 15.5 / 18.6 ms | 2.4 ms |
| Gaussian | 5.0 / 3.1 ms | 6.9 / 3.1 ms | 3.8 / 3.1 ms | 3.3 / 3.1 ms | 3.1 ms |
| Integer grid | 2.3 / 2.5 ms | 7.0 / 2.6 ms | 3.7 / 2.5 ms | 3.1 / 2.6 ms | 2.5 ms |

*Time without / with the filter (the filter included).*

The Jarvis march makes exactly hn tests: it is the fastest on the grid (h = 9) and takes almost a second on the circle. Andrew's algorithm makes about 4 tests per point, whatever the cloud, and its time is that of the lexicographic sort; Graham's scan makes about 17.5 per point, most of them in the angular sort; QuickHull makes 4 to 5 per point on random clouds, but 24 on the circle, where many vertices make the recursion deeper. The filter costs at most 8 tests per point, and keeps 1.4 % of the square (its octagon nearly fills the square), 10 % of the disk (the octagon covers 2√2/π ≈ 90 % of it), 0.3 % of the Gaussian, and the whole circle. With it, every algorithm takes about the time of the filter: it is worth it for the Jarvis march and Graham's scan, neutral for Andrew and QuickHull, and useless on the circle.

Other measurements, with the same settings:

- **Naive algorithm** (limited to 2,000 points in the viewer): on 2,000 points of a disk, 12.3 million tests and 126 ms; after the filter, which keeps 224 points, 0.23 million tests and 2.3 ms.
- **Melkman's algorithm** on simple lines of 20,000 vertices: 81,380 tests and 2.1 ms on a star-shaped polygon (Andrew: 79,914 tests, 4.1 ms), 118,125 tests and 2.4 ms on a spiral with h = 1,857 (Andrew: 3.2 ms). No sort: its time stays linear.
- **One million points** (best of 3): in a disk (h = 332), QuickHull 332 ms, Andrew 361 ms, Graham 683 ms, Jarvis 2.6 s (332 million tests), the filter alone 140 ms (99,732 points kept); on a circle (h = 17,525), Andrew 356 ms, Graham 600 ms, QuickHull 836 ms.
- **Diameter** of the 20,000 points of the circle: 17,873 comparisons and 0.45 ms on the hull (h = 7,160), against 674 ms for the 200 million pairs of points.

## Viewer

- *Algorithm*: the five algorithms and Melkman's; below the list, its time complexity. Selecting an algorithm computes the hull.
- *Point cloud*: distribution, number of points (up to 20,000) and seed. *Generate* draws a new cloud, then increments the seed; *Clear* empties it. The fixed examples (sample cloud, hand contour, Melkman example) ignore the number and the seed. On the canvas, the left button adds a point (at the end of the line, for Melkman's algorithm), the right button removes the nearest one.
- *Number the vertices of the hull* (up to 60 vertices), *Akl-Toussaint filter before the algorithm* (never applied to Melkman's algorithm: the kept points would not form a simple line), *Diameter of the cloud (rotating calipers)*.
- *Fill (ScanlineFill)*: fills the hull, or for Melkman's algorithm the line closed by its last edge (up to 3,000 points), with the exact version. The side of the pixels (1, 2, 5, 10, 20…) is chosen so that the view spans at most 100 of them: pixels of side 1 on the fixed examples. The results box gives |E|, H, n_a, N, the time, the area of the hull in pixels, and the number of pixels on which the floating-point version differs.
- Colors: the points in dark gray, the hull in blue, its first vertex in red with an arrow on the first edge (the direction of traversal); the polygon of the extreme points and its vertices in orange, the discarded points in light gray; the diameter in red, with its endpoints circled and the two parallel support lines through them; the line read by Melkman's algorithm in gray, from a square on its first point; the pixels of the fill in light blue. On the small examples, the lines of the integer grid are drawn.
- With Melkman's algorithm, the results box tells whether the line is simple (checked up to 3,000 points) and whether its hull is the one of `MonotoneChain`; if not, the status bar starts with *NOT THE HULL*.
- The status bar gives n, h, the orientation tests and the time (of the filter and of the algorithm, if the filter is checked), and the coordinates under the mouse. The results box lists the vertices (h ≤ 60) and the diameter: d², d, its endpoints, the comparisons, the time, and a check against the n(n − 1)/2 pairs of points up to 5,000 points.
- *Compare the algorithms*: runs every algorithm on the cloud (the naive one up to 2,000 points), with h, the orientation tests and the time; with the filter checked, each algorithm is also run on the kept points, the cost of the filter included. The box tells whether all the hulls are identical, and whether Melkman's is too.
- Examples to try: *On a circle* with the Jarvis march, the worst case; *Integer grid* for the collinear points; *Gaussian* with the filter, as in the screenshot; *Spiral* with Melkman's algorithm, then a few clicks that make the line cross itself.

## Project structure

```
ConvexHull.sln
├── Directory.Build.props            # settings shared by the projects (C# 9, net5.0 kept on purpose)
├── ConvexHull.Core/                 # class library
│   ├── Point2D.cs                   # point with integer coordinates, lexicographic order
│   ├── Geometry.cs                  # orientation (counted), cross and dot products, MaxCoordinate
│   ├── ConvexHullAlgorithm.cs       # base class, ConvexHullAlgorithms (All, Normalize, SameHull)
│   ├── SlowConvexHull.cs, JarvisMarch.cs, GrahamScan.cs, MonotoneChain.cs, QuickHull.cs
│   ├── MelkmanHull.cs, Polyline.cs  # hull of a simple polygonal line, simplicity test
│   ├── AklToussaintFilter.cs        # filter by the extreme points in eight directions
│   ├── HullDiameter.cs              # diameter by the rotating calipers
│   ├── ScanlineFill.cs              # scanline fill, floating-point and exact versions
│   └── PointClouds.cs               # sample cloud, random distributions, hand, simple lines
├── ConvexHull.Tests/                # MSTest suite
└── ConvexHull.Viewer/               # Windows Forms viewer
```

## Known limitations

- **Coordinates** — the hull algorithms take integer coordinates of at most 2³⁰ − 1 in absolute value, otherwise `ArgumentOutOfRangeException` is thrown: real data must be scaled and rounded first, which may merge or align points.
- **Melkman's algorithm** — correct only on the vertices of a simple polygonal line, in their order (see *Edge cases*); checking it with `Polyline.IsSimple` costs O(n²).
- **Worst cases** — the naive algorithm is O(n³), the Jarvis march quadratic when all the points are extreme, and QuickHull O(n²) when the splits are unbalanced, with a recursion depth that can reach h; these are properties of the algorithms, not of the implementation.
- **Orientation counter** — it counts per thread: reset it and read it on the thread that runs the algorithm.
- **Scanline fill** — on a polygon that crosses itself very often, the active list changes order at every line and its insertion sort becomes quadratic (the viewer limits the closed line to 3,000 points); the floating-point `Fill` may color or not a pixel whose center lies exactly on an edge.
- **Viewer** — Windows only; clouds of at most 20,000 points, the naive algorithm limited to 2,000.

## Contributing

Issues and pull requests are welcome — bug fixes, new algorithms (Chan's, Kirkpatrick–Seidel), more tests or better visualizations.

- Comments, XML documentation, test messages and user interface texts are in English.
- Keep the usual notations of the algorithms: short names (`P`, `H`, `S`, `p`, `q`, `r`, `theta`, `h`…), as in the rest of the code.
- Keep every computation exact: integer coordinates and orientation tests through `Geometry.Orientation`, so that they are counted.
- Document every public type and member with XML comments (summary, cost, preconditions).
- Run `dotnet test ConvexHull.Tests` before opening a pull request.

## References

- R. L. Graham, "An efficient algorithm for determining the convex hull of a finite planar set", *Information Processing Letters* 1(4), 1972, pp. 132–133.
- R. A. Jarvis, "On the identification of the convex hull of a finite set of points in the plane", *Information Processing Letters* 2(1), 1973, pp. 18–21.
- A. M. Andrew, "Another efficient algorithm for convex hulls in two dimensions", *Information Processing Letters* 9(5), 1979, pp. 216–219.
- W. F. Eddy, "A new convex hull algorithm for planar sets", *ACM Transactions on Mathematical Software* 3(4), 1977, pp. 398–403, and A. Bykat, "Convex hull of a finite set of points in two dimensions", *Information Processing Letters* 7(6), 1978, pp. 296–298 — QuickHull.
- S. G. Akl, G. T. Toussaint, "A fast convex hull algorithm", *Information Processing Letters* 7(5), 1978, pp. 219–222.
- A. A. Melkman, "On-line construction of the convex hull of a simple polyline", *Information Processing Letters* 25(1), 1987, pp. 11–12.
- G. T. Toussaint, "Solving geometric problems with the rotating calipers", *Proc. IEEE MELECON '83*, 1983.
- M. de Berg, O. Cheong, M. van Kreveld, M. Overmars, *Computational Geometry: Algorithms and Applications*, 3rd ed., Springer, 2008 — chapter 1, where the naive algorithm is called *SlowConvexHull*.
- J. D. Foley, A. van Dam, S. K. Feiner, J. F. Hughes, *Computer Graphics: Principles and Practice*, 2nd ed., Addison-Wesley, 1990 — the scan conversion of polygons.
- [Convex hull algorithms](https://en.wikipedia.org/wiki/Convex_hull_algorithms) on Wikipedia.

## License

Released under the [MIT License](LICENSE).
