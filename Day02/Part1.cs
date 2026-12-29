namespace Day02;

static internal class Part1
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

        var totalDistance = 0;
        var currentPoint = 'r';

        foreach (var newPoint in program)
        {
            totalDistance += precalculations[(currentPoint, newPoint)];
            currentPoint = newPoint;
        }

        Console.WriteLine(totalDistance);
    }
}
