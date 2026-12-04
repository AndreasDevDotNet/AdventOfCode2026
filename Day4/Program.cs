Console.WriteLine("--- Day4: Perilous Pier ---");

var lines = await File.ReadAllLinesAsync("Input.txt");

Console.WriteLine($"Part 1: {lines.Sum(MinInstructions)}");
Console.WriteLine($"Part 2: {MinInstructions(string.Concat(lines))}");

static int MinInstructions(string barcode) =>
    Enumerable.Range(1, barcode.Length).First(p => Fits(barcode, p));

static bool Fits(string barcode, int length)
{
    var slots = new char[length];
    for (var i = 0; i < barcode.Length; i++)
    {
        if (barcode[i] == '?') continue;
        ref var slot = ref slots[i % length];
        if (slot == default) slot = barcode[i];
        else if (slot != barcode[i]) return false;
    }
    return true;
}