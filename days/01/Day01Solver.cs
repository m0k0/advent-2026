using AdventOfCode.Y2K26;

public class Day01Solver
{
    const string inputBasePath = "./days/01";


    static string GetInputPath(string inputName)
    {
        return Path.Combine(inputBasePath, $"{inputName}.input.txt");
    }
    async IAsyncEnumerable<string?> ReadInputLines(FileStream inputFile)
    {
        using var sr = new StreamReader(inputFile);
        string? line;
        while ((line = await sr.ReadLineAsync()) is not null)
        {
            yield return line;
        }
        yield break;
    }




    public async Task<Result<string>> Solve(string inputName)
    {

        var inputPath = GetInputPath(inputName);
        if (!File.Exists(inputPath))
        {
            return new Error("Input file does not exist");
        }

        using var inputFile = File.OpenRead(inputPath);

        var idCounts = new Dictionary<string, int>();

        await foreach (var line in ReadInputLines(inputFile))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var id = line;

            if (idCounts.TryGetValue(id, out int currentCount))
            {
                idCounts[id] = currentCount + 1;
            }
            else
            {
                idCounts.Add(id, 0);
            }
        }

        var top3ids = idCounts
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Select(x => x.Key)
            .ToArray();

        var result = 1;
        foreach (var id in top3ids)
        {
            if (!int.TryParse(id, out int idNumber))
            {
                return new Error($"Failed to parse id: '{idNumber}'");
            }
            result *= idNumber;
        }

        return result.ToString();
    }
}