namespace NightmareRebalance;

// Tile-space planner. The caller must supply a verified start, footprint and
// excluded event/door/visibility mask. A plan alone never certifies a native map.
internal static class ReachablePlacement
{
    internal readonly record struct Tile(int X, int Y);
    internal sealed record Plan(Tile Start, Tile[] Objects, Tile[] Approaches, int Visited);

    internal static Plan? Find(int width, int height, Tile start, int count,
        Func<int, int, bool> walkable, Func<int, int, bool> permitted, int budget = 16384)
    {
        if (width <= 0 || height <= 0 || count is < 1 or > 8 || budget < 1 ||
            (long)width * height > budget || !Inside(start) || !Clear(start)) return null;
        bool Inside(Tile t) => t.X >= 0 && t.Y >= 0 && t.X < width && t.Y < height;
        bool Clear(Tile t) => Inside(t) && permitted(t.X,t.Y) && walkable(t.X,t.Y);
        var blocked = new HashSet<Tile>();
        HashSet<Tile> Flood()
        {
            var seen = new HashSet<Tile>();
            var queue = new Queue<Tile>();
            if (blocked.Contains(start) || !Clear(start)) return seen;
            seen.Add(start); queue.Enqueue(start);
            while (queue.TryDequeue(out var p))
                foreach (var t in new[] {new Tile(p.X-1,p.Y),new Tile(p.X+1,p.Y),new Tile(p.X,p.Y-1),new Tile(p.X,p.Y+1)})
                    if (Inside(t) && !blocked.Contains(t) && !seen.Contains(t) && Clear(t)) {seen.Add(t); queue.Enqueue(t);}
            return seen;
        }
        var reached = Flood();
        var nodes = new List<Tile>(); var approaches = new List<Tile>();
        foreach (var p in reached.OrderBy(p => Math.Abs(p.X-start.X)+Math.Abs(p.Y-start.Y)).ThenBy(p=>p.Y).ThenBy(p=>p.X))
        {
            // Native talk requires standing below the clerk, not merely touching
            // any adjacent tile. Reserve two tiles below and separate all actors.
            var approach = new Tile(p.X,p.Y+2);
            if (!reached.Contains(p) || Math.Abs(p.X-start.X)<5 && Math.Abs(p.Y-start.Y)<5 ||
                nodes.Any(n=>Math.Abs(n.X-p.X)<5 && Math.Abs(n.Y-p.Y)<5) ||
                !reached.Contains(approach) || !reached.Contains(new Tile(p.X,p.Y+1))) continue;
            blocked.Add(p);
            var after = Flood();
            if (!after.Contains(approach) || approaches.Any(a=>!after.Contains(a))) {blocked.Remove(p);continue;}
            nodes.Add(p); approaches.Add(approach); reached=after;
            if (nodes.Count==count) return new(start,nodes.ToArray(),approaches.ToArray(),reached.Count);
        }
        return null; // No partial plan and no guessed anchor or failed candidate.
    }
}
