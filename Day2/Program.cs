Console.WriteLine("--- Day2: Fulminating Farmland ---");

const string Colors = "roygbv";

var program = (await File.ReadAllTextAsync("Input.txt")).Trim();

Console.WriteLine($"Part 1: {Distance(program)}");
Console.WriteLine($"Part 2: {Distance(program.OrderBy(c => (6 - Colors.IndexOf(c)) % 6))}");

static int Distance(IEnumerable<char> program)
{
    int pos = 0, total = 0;
    foreach (var c in program)
    {
        var next = Colors.IndexOf(c);
        total += (next - pos + 5) % 6 + 1;
        pos = next;
    }
    return total;
}
