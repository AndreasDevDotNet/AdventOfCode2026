using AoCToolbox;
using Pos = (int r, int c);

Console.WriteLine("--- Day 10: Icy Expanse ---");

Pos[] directions = [(-1, 0), (1, 0), (0, -1), (0, 1)];

var regions = (await File.ReadAllTextAsync("Input.txt"))
    .SplitByDoubleNewline()
    .Select(region => region.SplitByNewline().Select(line => line.ToCharArray()).ToArray())
    .Select(map => (map, areas: FindAreas(map)))
    .ToArray();

// Every robot lives in its own enclosed area with exactly one shelter, so robots never get in each other's way.
Console.WriteLine($"Part 1: {regions.Aggregate(1L, (product, region) => product * region.areas.Sum(area => area.Distances[area.Robot]))}");
Console.WriteLine($"Part 2: {regions.Aggregate(1L, (product, region) => product * BroadcastMoves(region.map, region.areas))}");

// One area per shelter: the robot that lives there and every tile's distance to the shelter.
Area[] FindAreas(char[][] map)
{
    var tiles = map.SelectMany((row, r) => row.Select((tile, c) => (pos: (r, c), tile))).ToArray();
    var robots = tiles.Where(t => t.tile == '@').Select(t => t.pos).ToHashSet();

    return tiles.Where(t => t.tile == 'S').Select(t =>
    {
        var distances = DistancesFrom(map, t.pos);
        var robot = distances.Keys.Where(robots.Contains).DefaultIfEmpty((-1, -1)).Single();
        if (robot == (-1, -1))
            throw new InvalidOperationException($"Shelter at {t.pos} cannot reach any robot.");
        return new Area(robot, distances);
    }).ToArray();
}

Dictionary<Pos, int> DistancesFrom(char[][] map, Pos start)
{
    var distances = new Dictionary<Pos, int> { [start] = 0 };
    var queue = new Queue<Pos>([start]);

    while (queue.TryDequeue(out var pos))
    {
        foreach (var direction in directions)
        {
            var next = Step(map, pos, direction);
            if (distances.TryAdd(next, distances[pos] + 1))
                queue.Enqueue(next);
        }
    }

    return distances;
}

// A* over the positions of all robots at once, where every instruction moves every robot that can move.
int BroadcastMoves(char[][] map, Area[] areas)
{
    var pairTables = BuildPairTables(map, areas);

    var start = areas.Select(area => area.Robot).ToArray();
    var best = new Dictionary<string, int> { [Key(start)] = 0 };
    var queue = new PriorityQueue<(Pos[] state, int moves), int>();
    queue.Enqueue((start, 0), H(start));

    while (queue.TryDequeue(out var current, out _))
    {
        var (state, moves) = current;
        if (moves > best[Key(state)])
            continue;
        if (state.All(pos => map[pos.r][pos.c] == 'S'))
            return moves;

        foreach (var direction in directions)
        {
            var next = state.Select(pos => Step(map, pos, direction)).ToArray();
            var key = Key(next);
            if (moves + 1 < best.GetValueOrDefault(key, int.MaxValue))
            {
                best[key] = moves + 1;
                queue.Enqueue((next, moves + 1), moves + 1 + H(next));
            }
        }
    }

    throw new InvalidOperationException("The robots can never all reach their shelters at the same time.");

    // Lower bound on the remaining instructions: the robot furthest from home, or the hardest pair to get home together.
    int H(Pos[] state)
    {
        int h = 0;
        for (int i = 0; i < state.Length; i++)
            h = Math.Max(h, areas[i].Distances[state[i]]);
        foreach (var ((i, j), table) in pairTables)
            h = Math.Max(h, table[(state[i], state[j])]);
        return h;
    }

    static string Key(Pos[] state) => string.Join(";", state);
}

// For each pair of robots: the fewest broadcast instructions that put both in their shelters at once, from every combination of positions.
// Pairs with very large areas are skipped; the single-robot distances are enough there.
Dictionary<(int i, int j), Dictionary<(Pos, Pos), int>> BuildPairTables(char[][] map, Area[] areas)
{
    var tables = new Dictionary<(int i, int j), Dictionary<(Pos, Pos), int>>();

    for (int i = 0; i < areas.Length; i++)
    for (int j = i + 1; j < areas.Length; j++)
    {
        if (areas[i].Distances.Count * areas[j].Distances.Count > 100_000)
            continue;

        var table = new Dictionary<(Pos, Pos), int>();
        foreach (var (a, distanceA) in areas[i].Distances)
            foreach (var (b, distanceB) in areas[j].Distances)
                table[(a, b)] = distanceA == 0 && distanceB == 0 ? 0 : int.MaxValue;

        // Keep improving until stable: a pair needs one more instruction than the best pair it can reach in one move.
        bool changed = true;
        while (changed)
        {
            changed = false;
            foreach (var (a, b) in table.Keys.ToArray())
            {
                int min = directions.Min(d => table[(Step(map, a, d), Step(map, b, d))]);
                if (min != int.MaxValue && min + 1 < table[(a, b)])
                {
                    table[(a, b)] = min + 1;
                    changed = true;
                }
            }
        }

        tables[(i, j)] = table;
    }

    return tables;
}

// The outer border is all walls, so a step never leaves the map.
static Pos Step(char[][] map, Pos pos, Pos direction)
{
    var next = (r: pos.r + direction.r, c: pos.c + direction.c);
    return map[next.r][next.c] == '#' ? pos : next;
}

record Area(Pos Robot, Dictionary<Pos, int> Distances);
