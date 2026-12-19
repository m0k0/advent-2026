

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
        var sr = new StreamReader(inputFile);
        string? line;
        while ((line = await sr.ReadLineAsync()) is not null)
        {
            yield return line;
        }
        sr.Close();
        yield break;
    }

    public async Task<Result<string>> Solve(string inputName)
    {

        var inputPath = GetInputPath(inputName);
        if (!File.Exists(inputPath))
        {
            return new Error("Input file does not exist");
        }

        var inputFile = File.OpenRead(inputPath);
        await foreach (var line in ReadInputLines(inputFile))
        {
            Console.WriteLine(line);
        }

        return "";
    }
}