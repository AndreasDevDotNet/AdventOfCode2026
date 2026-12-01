using AoCToolbox;

Console.WriteLine("--- Day1: Dusty Shed ---");

var numbers = (await File.ReadAllLinesAsync("input.txt")).Select(long.Parse).ToList();

var idsByFrequency = numbers
    .CountBy(x => x)
    .OrderByDescending(kv => kv.Value)
    .Select(kv => kv.Key)
    .ToList();

long Product(IEnumerable<long> ids) => ids.Aggregate(1L, (a, b) => a * b);

Console.WriteLine($"Part 1: {Product(idsByFrequency.Take(3))}");
Console.WriteLine($"Part 2: {Product(idsByFrequency.TakeLast(3))}");