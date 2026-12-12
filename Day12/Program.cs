using AoCToolbox;

Console.WriteLine("--- Day 12: Unfathomable Workshop ---");

const int Size = 19;
const int Expansions = 8;
const char Workshop = 'T';
const long Unreachable = long.MaxValue / 4;

// Sides, clockwise, so the opposite side is always (side + 2) % 4.
const int Up = 0, Right = 1, Down = 2, Left = 3;
(int r, int c)[] doors = [(0, Size / 2), (Size / 2, Size - 1), (Size - 1, Size / 2), (Size / 2, 0)];
(int dr, int dc)[] steps = [(-1, 0), (0, 1), (1, 0), (0, -1)];

var rooms = new Dictionary<char, (string[] Layout, string[] Maze)>();
foreach (var room in (await File.ReadAllTextAsync("Input.txt")).Split("Room \"").Skip(1))
{
    var parts = room.SplitByDoubleNewline();
    rooms[parts[0][0]] = ([.. parts[1].SplitByNewline()], [.. parts[2].SplitByNewline()]);
}

// costs[room][from, to] = fewest steps from one side of the room to another.
// Start with the mundane mazes, then build each level from the one below:
// every expansion adds a level, and the workshop itself (room T) adds one more.
var costs = rooms.ToDictionary(room => room.Key, room => MazeCosts(room.Value.Maze));
for (int level = 0; level <= Expansions; level++)
    costs = rooms.ToDictionary(room => room.Key, room => LayoutCosts(room.Value.Layout, costs));

Console.WriteLine($"Part 1: {costs[Workshop][Left, Right]}");
Console.WriteLine("Merry Christmas!");

// BFS through the maze from each door.
long[,] MazeCosts(string[] maze)
{
    var table = new long[4, 4];

    for (int from = 0; from < 4; from++)
    {
        var distance = new Dictionary<(int r, int c), long> { [doors[from]] = 0 };
        var queue = new Queue<(int r, int c)>([doors[from]]);

        while (queue.TryDequeue(out var current))
        {
            foreach (var (dr, dc) in steps)
            {
                var next = (r: current.r + dr, c: current.c + dc);
                if (InBounds(next) && maze[next.r][next.c] == '.' && distance.TryAdd(next, distance[current] + 1))
                    queue.Enqueue(next);
            }
        }

        for (int to = 0; to < 4; to++)
            table[from, to] = distance.GetValueOrDefault(doors[to], Unreachable);
    }

    return table;
}

// Dijkstra over the layout, where a node is (cell, side of that cell). From a node you can
// cross the cell to another of its sides (cost from the level below), or step through the
// door into the neighbouring cell (cost 1). Each run starts from every cell along one side.
long[,] LayoutCosts(string[] layout, Dictionary<char, long[,]> below)
{
    var table = new long[4, 4];

    for (int from = 0; from < 4; from++)
    {
        var best = new Dictionary<(int r, int c, int side), long>();
        var queue = new PriorityQueue<(int r, int c, int side), long>();

        void Relax((int r, int c, int side) node, long distance)
        {
            if (distance < best.GetValueOrDefault(node, Unreachable))
            {
                best[node] = distance;
                queue.Enqueue(node, distance);
            }
        }

        foreach (var (r, c) in Edge(from))
            Relax((r, c, from), 0);

        while (queue.TryDequeue(out var node, out var distance))
        {
            if (distance > best[node])
                continue;

            var (r, c, side) = node;

            var cell = below[layout[r][c]];
            for (int other = 0; other < 4; other++)
                if (other != side && cell[side, other] != Unreachable)
                    Relax((r, c, other), distance + cell[side, other]);

            var neighbour = (r: r + steps[side].dr, c: c + steps[side].dc);
            if (InBounds(neighbour))
                Relax((neighbour.r, neighbour.c, (side + 2) % 4), distance + 1);
        }

        for (int to = 0; to < 4; to++)
            table[from, to] = Edge(to).Min(p => best.GetValueOrDefault((p.r, p.c, to), Unreachable));
    }

    return table;
}

// The cells along one side of a grid.
IEnumerable<(int r, int c)> Edge(int side) => Enumerable.Range(0, Size).Select(i => side switch
{
    Up => (0, i),
    Right => (i, Size - 1),
    Down => (Size - 1, i),
    _ => (i, 0),
});

static bool InBounds((int r, int c) p) => p.r >= 0 && p.r < Size && p.c >= 0 && p.c < Size;
