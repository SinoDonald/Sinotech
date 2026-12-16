using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace Sinotech.SpeedTool
{
    internal static class LandPattern
    {
        internal const double Tolerance = 1 / 304.8;

        private sealed class Node
        {
            public readonly Point Position;
            public Node(Point point) => Position = point;
            public readonly List<Node> Neighbors = new List<Node>();
        }

        // Snap endpoints in adjacent 1 mm grid cells, including across cell boundaries.
        internal static IEnumerable<List<Point>> Chains(IEnumerable<IList<Point>> paths)
        {
            var cells = new Dictionary<(long, long), List<Node>>();
            var edges = new HashSet<(Node, Node)>();
            Node Snap(Point p)
            {
                long x = (long)Math.Floor(p.X / Tolerance), y = (long)Math.Floor(p.Y / Tolerance);
                for (long i = x - 1; i <= x + 1; i++)
                    for (long j = y - 1; j <= y + 1; j++)
                        if (cells.TryGetValue((i, j), out var nodes))
                            foreach (var node in nodes)
                                if ((node.Position - p).Length <= Tolerance) return node;

                if (!cells.TryGetValue((x, y), out var bucket)) cells[(x, y)] = bucket = new List<Node>();
                var result = new Node(p);
                bucket.Add(result);
                return result;
            }

            foreach (var path in paths)
            {
                Node previous = null;
                foreach (var point in path)
                {
                    if (previous != null && (previous.Position - point).Length <= Tolerance) continue;
                    var current = Snap(point);
                    if (previous != null && previous != current && !edges.Contains((current, previous))
                        && edges.Add((previous, current)))
                    {
                        previous.Neighbors.Add(current);
                        current.Neighbors.Add(previous);
                    }
                    previous = current;
                }
            }

            // Start at branches first, then free ends, then remaining cycles.
            foreach (var start in cells.Values.SelectMany(c => c)
                         .OrderBy(n => n.Neighbors.Count > 2 ? 0 : n.Neighbors.Count == 1 ? 1 : 2))
            foreach (var neighbor in start.Neighbors)
            {
                var a = start;
                var b = neighbor;
                List<Point> chain = null;
                while (edges.Remove((a, b)) || edges.Remove((b, a)))
                {
                    chain ??= new List<Point>() { start.Position };
                    chain.Add(b.Position);
                    if (b == start || b.Neighbors.Count != 2) break;
                    (a, b) = (b, b.Neighbors[0] == a ? b.Neighbors[1] : b.Neighbors[0]);
                }
                if (chain != null) yield return chain;
            }
        }

        // Revit renders a Dot as a 1.5 pt dash even when its stored length is zero.
        internal const double DotMm = 1.5 * 25.4 / 72;
        internal const double TempPeriod = 16 + 3 * DotMm;

        internal static IEnumerable<(Point A, Point B)> Draw(List<Point> chain, int scale, double minimum)
        {
            double k = scale / 304.8;
            int last = chain.Count - 1;
            bool closed = chain[0] == chain[last];
            double period = TempPeriod;
            // A closed CAD polyline fits complete repeats around the entire perimeter.
            // Use one scale factor across all edges, including the closing edge.
            if (closed)
            {
                double perimeter = 0;
                for (int i = 0; i < last; i++) perimeter += (chain[i + 1] - chain[i]).Length / k;
                int repeats = (int)Math.Round(perimeter / TempPeriod, MidpointRounding.AwayFromZero);
                if (repeats > 0) period = perimeter / repeats;
            }
            double dash = 10 * period / TempPeriod;
            double crossCenter = (dash + period) / 2;
            double offset = 0;
            Vector Direction(int i) => (chain[i + 1] - chain[i]) / (chain[i + 1] - chain[i]).Length;

            // Clip each paper-space motif to this edge while keeping the global phase.
            for (int i = 0; i < last; i++)
            {
                var d = Direction(i);
                double end = offset + (chain[i + 1] - chain[i]).Length / k;
                Point At(double s) => chain[i] + d * ((s - offset) * k);
                for (double s = Math.Floor(offset / period) * period; s < end; s += period)
                {
                    double a = Math.Max(s, offset), b = Math.Min(s + dash, end);
                    if ((b - a) * k > minimum) yield return (At(a), At(b));
                    double center = s + crossCenter;
                    a = Math.Max(center - 1, offset);
                    b = Math.Min(center + 1, end);
                    if ((b - a) * k > minimum) yield return (At(a), At(b));

                    if (center < offset - 1e-9 || (i > 0 && center <= offset + 1e-9)
                        || center > end + 1e-9 || 2 * k <= minimum) continue;
                    var tangent = d;
                    if (end - center < 1 && (i + 1 < last || closed))
                        tangent += Direction((i + 1) % last);
                    else if (center - offset < 1 && (i > 0 || closed))
                        tangent += Direction((i + last - 1) % last);
                    if (tangent.Length < 1e-8) tangent = d;
                    var normal = new Vector(-tangent.Y, tangent.X) * (k / tangent.Length);
                    yield return (At(center) - normal, At(center) + normal);
                }
                offset = end;
            }
        }
    }
}
