namespace Day01;

static internal class Part2
{
    public static void Execute()
    {
        var ids = Array.ConvertAll(File.ReadAllLines("input.txt"), int.Parse);

        var counts = new Dictionary<int, int>();

        foreach (var id in ids)
        {
            if (counts.TryGetValue(id, out var currentCount))
            {
                counts[id]++;
            }
            else
            {
                counts.Add(id, 1);
            }
        }

        var result = counts
            .ToArray()
            .OrderBy(x => x.Value)
            .Take(3)
            .Select(x => x.Key)
            .Aggregate((acum, next) => acum * next);

        Console.WriteLine(result);
    }
}
