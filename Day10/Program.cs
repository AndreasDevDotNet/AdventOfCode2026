using AoCToolbox;
using Pos = (int r, int c);

Console.WriteLine("--- Day 10: Icy Expanse ---");

Pos[] directions = [(-1, 0), (1, 0), (0, -1), (0, 1)];
const int Unreachable = int.MaxValue;

var regions = (await File.ReadAllTextAsync("Input.txt"))
    .SplitByDoubleNewline()
    .Select(region => region.SplitByNewline().Select(line => line.ToCharArray()).ToArray())
    .Select(map => (map, areas: FindAreas(map)))
    .ToArray();

// Every robot lives in its own enclosed area with exactly one shelter, so robots never get in each other's way.
Console.WriteLine($"Part 1: {regions.Aggregate(1L, (product, region) => product * region.areas.Sum(area => area.Distances[area.Robot]))}");
Console.WriteLine($"Part 2: {regions.Aggregate(1L, (product, region) => product * BroadcastMoves(region.map, region.areas))}");

// One area per shelter: the robot that lives there, every tile's distance to the shelter,
// and for the pair tables an index per tile plus, per direction, the tiles a robot can step from to land on it.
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
        var areaTiles = distances.Keys.ToArray();
        var index = areaTiles.Index().ToDictionary(x => x.Item, x => x.Index);
        var previous = directions
            .Select(direction => areaTiles.Select(pos => Previous(map, pos, direction).Select(p => index[p]).ToArray()).ToArray())
            .ToArray();
        return new Area(robot, t.pos, distances, areaTiles, index, previous);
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
    var pairTables = BuildPairTables(areas);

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
            int h = H(next);
            if (h != Unreachable && moves + 1 < best.GetValueOrDefault(key, int.MaxValue))
            {
                best[key] = moves + 1;
                queue.Enqueue((next, moves + 1), moves + 1 + h);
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
        foreach (var table in pairTables)
            h = Math.Max(h, table.Moves[areas[table.I].Index[state[table.I]] * areas[table.J].Tiles.Length + areas[table.J].Index[state[table.J]]]);
        return h;
    }

    static string Key(Pos[] state) => string.Join(";", state);
}

// For each pair of robots: the fewest broadcast instructions that put both in their shelters at once, from every combination of positions.
// Built with a BFS backwards from the pair of shelters, so every pair of positions is visited once.
List<PairTable> BuildPairTables(Area[] areas)
{
    var tables = new List<PairTable>();

    for (int i = 0; i < areas.Length; i++)
    {
        for (int j = i + 1; j < areas.Length; j++)
        {
            var (a, b) = (areas[i], areas[j]);
            int width = b.Tiles.Length;
            var moves = new int[a.Tiles.Length * width];
            Array.Fill(moves, Unreachable);

            int goal = a.Index[a.Shelter] * width + b.Index[b.Shelter];
            moves[goal] = 0;
            var queue = new Queue<int>([goal]);

            while (queue.TryDequeue(out int pair))
            {
                var (indexA, indexB) = (pair / width, pair % width);
                for (int d = 0; d < directions.Length; d++)
                    foreach (int previousA in a.Previous[d][indexA])
                        foreach (int previousB in b.Previous[d][indexB])
                        {
                            int previous = previousA * width + previousB;
                            if (moves[previous] == Unreachable)
                            {
                                moves[previous] = moves[pair] + 1;
                                queue.Enqueue(previous);
                            }
                        }
            }

            tables.Add(new PairTable(i, j, moves));
        }
    }

    return tables;
}

// The outer border is all walls, so a step never leaves the map.
static Pos Step(char[][] map, Pos pos, Pos direction)
{
    var next = (r: pos.r + direction.r, c: pos.c + direction.c);
    return map[next.r][next.c] == '#' ? pos : next;
}

// Every position a robot can come from to end up on pos after one step in direction: the tile behind it, or pos itself if it bumps into a wall.
static IEnumerable<Pos> Previous(char[][] map, Pos pos, Pos direction)
{
    var behind = (r: pos.r - direction.r, c: pos.c - direction.c);
    if (map[behind.r][behind.c] != '#')
        yield return behind;
    if (map[pos.r + direction.r][pos.c + direction.c] == '#')
        yield return pos;
}

record Area(Pos Robot, Pos Shelter, Dictionary<Pos, int> Distances, Pos[] Tiles, Dictionary<Pos, int> Index, int[][][] Previous);

// Moves[indexA * tilesB + indexB] is the fewest instructions for robots I and J to reach their shelters together.
record PairTable(int I, int J, int[] Moves);
