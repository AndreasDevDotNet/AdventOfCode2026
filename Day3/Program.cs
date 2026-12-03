Console.WriteLine("--- Day3: Foggy Forest ---");

var grid = (await File.ReadAllLinesAsync("Input.txt")).Select(line => line.ToCharArray()).ToArray();
var trees = new HashSet<(int x, int y)>();

for (var r = 0; r < grid.Length; r++)
{
    for (var c = 0; c < grid[r].Length; c++)
    {
        // Found tree
        if (grid[r][c] == '#')
        {
            trees.Add((c, r));
        }
        
    }
}

var squareCount = 0;

foreach (var topLeft in trees)
{
    foreach (var bottomLeft in trees.Where(tree => tree.x == topLeft.x && tree.y > topLeft.y))
    {
        var sideLength = bottomLeft.y - topLeft.y;
        var topRight = (x: topLeft.x + sideLength, y: topLeft.y);
        var bottomRight = (x: bottomLeft.x + sideLength, y: bottomLeft.y);

        if (trees.Contains(topRight) && trees.Contains(bottomRight))
        {
            squareCount++;
        }
    }
}

Console.WriteLine($"Part 1: {squareCount}");

long orientedSquares = 0;
foreach (var first in trees)
{
    foreach (var second in trees)
    {
        var dx = second.x - first.x;
        var dy = second.y - first.y;
        if (dx == 0 && dy == 0)
        {
            continue;
        }

        var third = (x: second.x - dy, y: second.y + dx);
        var fourth = (x: first.x - dy, y: first.y + dx);
        if (trees.Contains(third) && trees.Contains(fourth))
        {
            orientedSquares++;
        }
    }
}

Console.WriteLine($"Part 2: {orientedSquares / 4}");
