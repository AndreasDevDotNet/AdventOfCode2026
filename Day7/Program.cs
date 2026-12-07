Console.WriteLine("--- Day 7: Lava Flows ---");

// Every rule is a linear equation. x and y share coefficients, so both axes are solved at once.
// Gauss-Jordan elimination, one equation at a time: pivots[name] is the row that solves for name.
var pivots = new Dictionary<string, Equation>();

foreach (var eq in (await File.ReadAllLinesAsync("Input.txt")).Select(Parse))
{
    foreach (var name in eq.Coef.Keys.Where(pivots.ContainsKey).ToList())
        eq.Subtract(pivots[name], eq.Coef[name]);

    if (eq.Coef.Count == 0)
    {
        if (Math.Abs(eq.Rhs.X) > Equation.Epsilon || Math.Abs(eq.Rhs.Y) > Equation.Epsilon)
            throw new InvalidOperationException("The rules contradict each other.");
        continue;
    }

    var pivot = eq.Coef.MaxBy(kv => Math.Abs(kv.Value)).Key;
    eq.Divide(eq.Coef[pivot]);
    foreach (var row in pivots.Values.Where(r => r.Coef.ContainsKey(pivot)))
        row.Subtract(eq, row.Coef[pivot]);
    pivots[pivot] = eq;
}

Console.WriteLine($"Part 1: {Locate("SHOVEL")}");
Console.WriteLine($"Part 2: {Locate("X")}");

string Locate(string name) => pivots.TryGetValue(name, out var row) && row.Coef.Count == 1
    ? $"{Math.Round(row.Rhs.X)},{Math.Round(row.Rhs.Y)}"
    : throw new InvalidOperationException($"Location '{name}' has no unique solution.");

static Equation Parse(string line) => line.Split(' ') switch
{
    [var n, "is", "at", var p] => new(new() { [n] = 1 }, Xy(p)),
    [var n, "is", var d, "from", var m] => new(new() { [n] = 1, [m] = -1 }, Xy(d)),
    [var n, "is", "between", var a, "and", var b] => new(new() { [n] = 2, [a] = -1, [b] = -1 }, (0, 0)),
    _ => throw new FormatException($"Unknown rule: {line}")
};

static (double X, double Y) Xy(string s) => s.Split(',') is [var x, var y]
    ? (int.Parse(x), int.Parse(y))
    : throw new FormatException($"Bad coordinates: {s}");

class Equation(Dictionary<string, double> coef, (double X, double Y) rhs)
{
    public const double Epsilon = 1e-9;
    public Dictionary<string, double> Coef { get; } = coef;
    public (double X, double Y) Rhs { get; private set; } = rhs;

    public void Subtract(Equation other, double factor)
    {
        foreach (var (name, c) in other.Coef)
        {
            var v = Coef.GetValueOrDefault(name) - factor * c;
            if (Math.Abs(v) < Epsilon) Coef.Remove(name); else Coef[name] = v;
        }
        Rhs = (Rhs.X - factor * other.Rhs.X, Rhs.Y - factor * other.Rhs.Y);
    }

    public void Divide(double d)
    {
        foreach (var name in Coef.Keys.ToList()) Coef[name] /= d;
        Rhs = (Rhs.X / d, Rhs.Y / d);
    }
}
