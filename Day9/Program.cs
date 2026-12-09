using System.Numerics;

Console.WriteLine("--- Day 9: Peaceful Parlor ---");
var mainboard = await File.ReadAllLinesAsync(args.Length > 0 ? args[0] : "Input.txt");
if (mainboard.Length == 0 || mainboard.Any(line => line.Length != mainboard[0].Length))
    throw new InvalidDataException("The mainboard must be a non-empty rectangular grid.");

// Every tile holds the set of shapes it can still be, as a bitmask over Shapes. Obstructions have no shapes.
const string Shapes = "|-F7LJ";
const string Directions = "NSWE"; // The opposite of direction d is d ^ 1.
string[] connects = ["NS", "EW", "SE", "SW", "NE", "NW"];
int[] printTimes = [2, 3, 5, 7, 11, 13];
// pointing[d] = the shapes that connect in direction d.
int[] pointing = [.. Directions.Select(d => Enumerable.Range(0, Shapes.Length).Where(s => connects[s].Contains(d)).Sum(s => 1 << s))];

int rows = mainboard.Length, columns = mainboard[0].Length;
int[] tiles = [.. mainboard.SelectMany(line => line).Select((tile, i) => tile switch
{
    '#' => 0,
    '.' => (1 << Shapes.Length) - 1,
    _ when Shapes.Contains(tile) => 1 << Shapes.IndexOf(tile),
    _ => throw new InvalidDataException($"Unknown tile '{tile}' at row {i / columns + 1}, column {i % columns + 1}.")
})];
int traces = tiles.Count(shapes => shapes != 0);

Console.WriteLine($"Part 1: {PrintTime(Deduce(singleLoop: false))}");

var repaired = Deduce(singleLoop: true);
if (repaired.Any(shapes => shapes != 0 && BitOperations.PopCount((uint)shapes) != 1))
    throw new InvalidDataException("The rules are not enough to repair every trace.");
Console.WriteLine($"Part 2: {PrintTime(repaired)}");

// Part 1 uses only the neighbour rule. Part 2 adds the single-loop rule, and the two rules feed each other until neither changes anything.
int[] Deduce(bool singleLoop)
{
    var shapes = (int[])tiles.Clone();
    var queue = new Queue<int>(Enumerable.Range(0, shapes.Length));
    do
    {
        while (queue.TryDequeue(out int cell))
            Narrow(cell, NeighbourRule(cell));
    }
    while (singleLoop && SingleLoopRule());
    return shapes;

    // A shape must point at a neighbour that can point back, and must point at a neighbour that has to point here.
    int NeighbourRule(int cell)
    {
        int allowed = shapes[cell];
        for (int d = 0; d < 4; d++)
        {
            int neighbour = Neighbour(cell, d), other = neighbour < 0 ? 0 : shapes[neighbour], back = pointing[d ^ 1];
            if ((other & back) == 0)
                allowed &= ~pointing[d];
            if (other != 0 && (other & ~back) == 0)
                allowed &= pointing[d];
        }
        return allowed;
    }

    // Certain connections join tiles into chains (union-find). Connecting two tiles of the same chain would close a loop,
    // which is only allowed when that loop holds every trace.
    bool SingleLoopRule()
    {
        int[] parent = [.. Enumerable.Range(0, shapes.Length)], size = [.. Enumerable.Repeat(1, shapes.Length)];
        int Find(int x)
        {
            while (parent[x] != x)
                x = parent[x] = parent[parent[x]];
            return x;
        }

        for (int cell = 0; cell < shapes.Length; cell++)
        {
            foreach (int d in (int[])[1, 3]) // S and E, so every connection is seen once.
            {
                int neighbour = Neighbour(cell, d);
                if (neighbour < 0 || shapes[cell] == 0 || (shapes[cell] & ~pointing[d]) != 0)
                    continue;
                int a = Find(cell), b = Find(neighbour);
                if (a == b && size[a] != traces)
                    throw new InvalidDataException("The traces close a loop that misses some of the board.");
                if (a == b)
                    continue;
                parent[b] = a;
                size[a] += size[b];
            }
        }

        bool changed = false;
        for (int cell = 0; cell < shapes.Length; cell++)
        {
            int root = Find(cell), allowed = shapes[cell];
            if (allowed == 0 || size[root] == traces)
                continue;
            for (int d = 0; d < 4; d++)
            {
                int neighbour = Neighbour(cell, d);
                bool certain = (shapes[cell] & ~pointing[d]) == 0;
                if (neighbour >= 0 && !certain && Find(neighbour) == root)
                    allowed &= ~pointing[d];
            }
            changed |= Narrow(cell, allowed);
        }
        return changed;
    }

    // Keep only the allowed shapes. When a tile loses shapes, its neighbours have to be checked again.
    bool Narrow(int cell, int allowed)
    {
        if (allowed == shapes[cell])
            return false;
        if (allowed == 0)
            throw new InvalidDataException($"No valid trace at row {cell / columns + 1}, column {cell % columns + 1}.");
        shapes[cell] = allowed;
        for (int d = 0; d < 4; d++)
            if (Neighbour(cell, d) is int neighbour and >= 0)
                queue.Enqueue(neighbour);
        return true;
    }
}

int Neighbour(int cell, int d) => d switch
{
    0 => cell >= columns ? cell - columns : -1,
    1 => cell + columns < rows * columns ? cell + columns : -1,
    2 => cell % columns > 0 ? cell - 1 : -1,
    _ => cell % columns < columns - 1 ? cell + 1 : -1
};

// Only tiles with exactly one possible shape are counted. The position factor is 1 + row + 1000 * column.
long PrintTime(int[] shapes) => Enumerable.Range(0, shapes.Length)
    .Where(cell => BitOperations.PopCount((uint)shapes[cell]) == 1)
    .Sum(cell => printTimes[BitOperations.TrailingZeroCount(shapes[cell])] * (1L + cell / columns + 1000L * (cell % columns)));
