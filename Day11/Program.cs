using Range = (long lo, long hi);

Console.WriteLine("--- Day 11: Sprawling Warehouse ---");

const long ItemNumber = 2026;

var program = (await File.ReadAllLinesAsync("Input.txt")).Select(Instruction.Parse).ToList();

Console.WriteLine($"Part 1: {Run(program, ItemNumber)}");
Console.WriteLine($"Part 2: {LocationsProducing(program, ItemNumber).Sum(r => r.hi - r.lo + 1)}");

static long Run(List<Instruction> program, long acc)
{
    foreach (var instruction in program)
    {
        if (instruction.Applies(acc))
        {
            acc = instruction.Apply(acc);
        }
    }

    return acc;
}

// Walk the program backwards, tracking every acc value that ends up as the target
static List<Range> LocationsProducing(List<Instruction> program, long target)
{
    List<Range> set = [(target, target)];

    for (var i = program.Count - 1; i >= 0; i--)
    {
        var instruction = program[i];
        var undone = set.Select(instruction.Undo);

        set = instruction.Condition is null
            ? Merge(undone)
            : Merge([.. Clip(undone, instruction.RunsWithin()), .. Clip(set, instruction.SkipsWithin())]);
    }

    return set;
}

// Keep only the parts of the intervals that lie inside the range
static IEnumerable<Range> Clip(IEnumerable<Range> set, Range range) =>
    set.Select(r => (lo: Math.Max(r.lo, range.lo), hi: Math.Min(r.hi, range.hi)))
       .Where(r => r.lo <= r.hi);

// Sort and merge intervals that overlap or touch
static List<Range> Merge(IEnumerable<Range> intervals)
{
    var result = new List<Range>();
    foreach (var r in intervals.OrderBy(r => r.lo))
    {
        if (result.Count > 0 && r.lo <= result[^1].hi + 1)
        {
            result[^1] = (result[^1].lo, Math.Max(result[^1].hi, r.hi));
        }
        else
        {
            result.Add(r);
        }
    }

    return result;
}

// acc = acc + Value   or   acc = Value - acc, optionally "if acc < Threshold" / "if acc > Threshold"
record Instruction(bool Reflects, long Value, (bool isLess, long threshold)? Condition)
{
    const long Infinity = 1_000_000_000_000_000_000;

    public static Instruction Parse(string line)
    {
        // "acc = acc + 48 if acc < 460" / "acc = 1538 - acc"
        var parts = line.Split(' ');
        var reflects = parts[2] != "acc";
        var value = long.Parse(reflects ? parts[2] : parts[4]);
        var condition = parts.Length > 5 ? (parts[7] == "<", long.Parse(parts[8])) : ((bool, long)?)null;
        return new Instruction(reflects, value, condition);
    }

    public bool Applies(long acc) => Condition switch
    {
        null => true,
        var (isLess, threshold) => isLess ? acc < threshold : acc > threshold,
    };

    public long Apply(long acc) => Reflects ? Value - acc : acc + Value;

    public Range Undo(Range r) => Reflects ? (Value - r.hi, Value - r.lo) : (r.lo - Value, r.hi - Value);

    public Range RunsWithin() => Condition!.Value.isLess
        ? (-Infinity, Condition.Value.threshold - 1)
        : (Condition.Value.threshold + 1, Infinity);

    public Range SkipsWithin() => Condition!.Value.isLess
        ? (Condition.Value.threshold, Infinity)
        : (-Infinity, Condition.Value.threshold);
}
