Console.WriteLine("--- Day2: Fulminating Farmland ---");

var robotInstructions = (await File.ReadAllTextAsync("input.txt")).ToCharArray();

var dist = 0;
var prevIns = 'r';

for(int index = 0; index < robotInstructions.Length; index++)
{
    var currIns = robotInstructions[index];

    dist += RobotTravelDistance(currIns, prevIns);

    prevIns = currIns;
}

Console.WriteLine($"Part 1: {dist}");

dist = 0;
prevIns = 'r';

var counts = robotInstructions.CountBy(x => x).ToDictionary();

for (int index = 0; index < robotInstructions.Length; index++)
{
    var currIns = counts
        .Where(kv => kv.Value > 0)
        .MaxBy(kv => RobotTravelDistance(kv.Key, prevIns))
        .Key;

    counts[currIns]--;

    dist += RobotTravelDistance(currIns, prevIns);

    prevIns = currIns;
}

Console.WriteLine($"Part 2: {dist}");


static int RobotTravelDistance(char currentInstruction, char previousInstruction)
{
    var todist = currentInstruction switch
    {
        'r' => 1,
        'o' => 2,
        'y' => 3,
        'g' => 4,
        'b' => 5,
        'v' => 6
    };

    var fromdist = previousInstruction switch
    {
        'r' => 1,
        'o' => 2,
        'y' => 3,
        'g' => 4,
        'b' => 5,
        'v' => 6,
    };

    var diff = todist - fromdist;
    if (diff <= 0)
        diff += 6;
    return diff;
}
