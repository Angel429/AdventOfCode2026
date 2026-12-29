namespace Day02;

static internal class Part2
{
    public static void Execute()
    {
        var program = File.ReadAllText("input.txt");
        var pattern = "roygbv";

        var precalculations = new Dictionary<(char Origin, char Destination), int>();

        for (int originIndex = 0; originIndex < pattern.Length; originIndex++)
        {
            var origin = pattern[originIndex];
            for (int destinationIndex = 0; destinationIndex < pattern.Length; destinationIndex++)
            {
                var destination = pattern[destinationIndex];

                var distance = destinationIndex - originIndex;

                if (distance <= 0)
                {
                    distance += pattern.Length;
                }

                precalculations[(origin, destination)] = distance;
            }
        }

        var optimalRearrangements = new Dictionary<char, (char Point, int Distance)[]>();

        foreach (var point in pattern)
        {
            var distances = new List<(char Point, int Distance)>();

            foreach (var newPoint in pattern)
            {
                distances.Add((newPoint, precalculations[(point, newPoint)]));
            }

            optimalRearrangements[point] = [.. distances.OrderByDescending(x => x.Distance)];
        }

        var programCounts = new Dictionary<char, int>();

        foreach (var point in pattern)
        {
            programCounts.Add(point, 0);
        }

        foreach (var point in program)
        {
            programCounts[point]++;
        }

        var remainingCount = program.Length;
        var totalDistance = 0;
        var currentPoint = 'r';

        while (remainingCount > 0)
        {
            var (newPoint, newDistance) = optimalRearrangements[currentPoint].First(x => programCounts[x.Point] > 0);

            currentPoint = newPoint;
            totalDistance += newDistance;
            remainingCount--;
            programCounts[newPoint]--;
        }

        Console.WriteLine(totalDistance);
    }
}
