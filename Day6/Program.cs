Console.WriteLine("--- Day6: Obscured Airfield ---");

var input = (await File.ReadAllLinesAsync("Input.txt"));
var lights = new Dictionary<long, HashSet<long>>();

foreach (var line in input)
{
    var parts = line.Split('-');
    var id = long.Parse(parts[0]);
    if(!lights.ContainsKey(id))
        lights[id] = new HashSet<long>();
    foreach (var part in parts[1].Split(','))
    {
        var n = long.Parse(part);
        if (!lights.ContainsKey(n))
            lights[n] = new HashSet<long>();

        lights[id].Add(n);
        lights[n].Add(id);
    }
}

var corners = lights
    .Where(light => light.Value.Count == 2)
    .Select(light => light.Key)
    .ToArray();

if (corners.Length != 4)
    throw new InvalidOperationException("Expected four grid corners.");

// Pick a corner as the origin and use its two adjacent corners as axes.
var originDistances = GetDistance(corners[0], lights);
var oppositeDistance = corners.Max(corner => originDistances[corner]);

var adjacentCorners = corners
    .Where(corner => originDistances[corner] > 0
                  && originDistances[corner] < oppositeDistance)
    .ToArray();

if (adjacentCorners.Length != 2)
    throw new InvalidOperationException("Could not identify adjacent corners.");

var width = originDistances[adjacentCorners[0]];
var height = originDistances[adjacentCorners[1]];
var xDistances = GetDistance(adjacentCorners[0], lights);
var yDistances = GetDistance(adjacentCorners[1], lights);

(int X, int Y) GridPosition(long id)
{
    var distance = originDistances[id];
    return (
        (distance - xDistances[id] + width) / 2,
        (distance - yDistances[id] + height) / 2
    );
}

// The middle light sits halfway along both axes.
var middle = lights.Keys.First(id => GridPosition(id) == (width / 2, height / 2));
Console.WriteLine($"Part 1: {middle}");

// Try all rotations and reflections, then translate light 1 into place.
var anchors = new Dictionary<long, (int X, int Y)>
{
    [1] = (47, 30),
    [2] = (29, 59),
    [3] = (56, 35)
};

var solutions = new List<(int X, int Y)>();

foreach (var swap in new[] { false, true })
{
    foreach (var signX in new[] { -1, 1 })
    {
        foreach (var signY in new[] { -1, 1 })
        {
            (int X, int Y) Transform(long id)
            {
                var (x, y) = GridPosition(id);
                return swap ? (signX * y, signY * x) : (signX * x, signY * y);
            }

            var first = Transform(1);
            var offsetX = anchors[1].X - first.X;
            var offsetY = anchors[1].Y - first.Y;

            (int X, int Y) Positioned(long id)
            {
                var (x, y) = Transform(id);
                return (x + offsetX, y + offsetY);
            }

            if (anchors.All(anchor => Positioned(anchor.Key) == anchor.Value))
                solutions.Add(Positioned(2026));
        }
    }
}

if (solutions.Count != 1)
    throw new InvalidOperationException(
        $"Expected one matching orientation, found {solutions.Count}.");

var result = solutions[0];
Console.WriteLine($"Part 2: {result.X},{result.Y}");

static Dictionary<long, int> GetDistance(long start, Dictionary<long, HashSet<long>> lights)
{
    var distances = new Dictionary<long, int> { [start] = 0 };

    var q = new Queue<long>();
    q.Enqueue(start);

    while (q.Count > 0)
    {
        var current = q.Dequeue();
        var currentDistance = distances[current];
        foreach (var neighbor in from neighbor in lights[current]
                                 where !distances.ContainsKey(neighbor)
                                 select neighbor)
        {
            distances[neighbor] = currentDistance + 1;
            q.Enqueue(neighbor);
        }
    }

    return distances;
}

