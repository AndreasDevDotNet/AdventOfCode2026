Console.WriteLine("--- Day 8: Word Pass ---");

var input = (await File.ReadAllLinesAsync("Input.txt")).Select(line => line.Split(": ")[1]).ToArray();
var seed = input[0];
var passwordStart = long.Parse(input[1]);
var passwordLength = int.Parse(input[2]);

Console.WriteLine($"Part 1: {Password(passwordStart)}");
Console.WriteLine($"Part 2: {Password(passwordStart + 100_000_000_000_000)}");

// The text counts from 1, the code from 0.
string Password(long start) => new(Enumerable.Range(0, passwordLength)
    .Select(offset => GetCharacter(seed, start - 1 + offset))
    .ToArray());

// Every letter after the seed is a copy of an earlier letter: follow the copies back into the seed.
static char GetCharacter(string seed, long index)
{
    while (index >= seed.Length)
    {
        // Find the step whose appended block contains index: the last step that starts at or before it.
        long low = 1;
        long high = 1;
        while (StepStart(high + 1, seed.Length) <= index)
            high *= 2;

        while (low < high)
        {
            long middle = low + (high - low + 1) / 2;
            if (StepStart(middle, seed.Length) <= index)
                low = middle;
            else
                high = middle - 1;
        }

        // Step N appends letters N-1 .. 2N-2 reversed, so offset k in its block is a copy of letter 2N-2-k.
        index = 2 * low - 2 - (index - StepStart(low, seed.Length));
    }

    return seed[(int)index];
}

// Where the block appended by step N starts: the seed plus the 1 + 2 + ... + (N-1) letters before it.
static long StepStart(long step, int seedLength) => seedLength + (step - 1) * step / 2;
