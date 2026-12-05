Console.WriteLine("--- Day5: Rhythmic Factory ---");

var buttons = (await File.ReadAllTextAsync("Input.txt"))
    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(b => b.Trim('[', ']'))
    .ToArray();

Console.WriteLine($"Part 1: {Reachable(3).Sum()}");
Console.WriteLine($"Part 2: {Reachable(int.MaxValue).Sum()}");

// BFS nivå för nivå: en nivå per knapptryck. Tal över 9999 kastas (knappen gör inget).
HashSet<long> Reachable(int maxPresses)
{
    var seen = new HashSet<long> { 0 };
    List<long> level = [0];
    for (var i = 0; i < maxPresses && level.Count > 0; i++)
        level = [.. level.SelectMany(n => buttons.Select(b => Push(n, b))).Where(m => m <= 9999 && seen.Add(m))];
    return seen;
}

static long Push(long n, string button) => button switch
{
    "oct" => long.Parse(Convert.ToString(n, 8)),
    "bksp" => n / 10,
    ['*', .. var k] => n * long.Parse(k),
    ['/', .. var k] => n / long.Parse(k),
    [var from, '-', '>', var to] => long.Parse(n.ToString().Replace(from, to)),
    [var digit] => n * 10 + (digit - '0'),
    _ => throw new ArgumentException($"Okänd knapp: {button}")
};
