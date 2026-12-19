namespace AdventOfCode.Y2K26;

public abstract class Solver
{
    protected int _day;

    public Solver(int day)
    {
        _day = day;
    }


    protected string GetInputPath(string inputName)
    {
        const string daysPath = "./days/";
        string dayText = _day.ToString().PadLeft(2, '0');
        var inputBasePath = Path.Combine(daysPath, dayText);
        return Path.Combine(inputBasePath, $"{inputName}.input.txt");
    }
    protected Result<FileStream?> GetInputFile(string inputName)
    {
        var inputPath = GetInputPath(inputName);
        if (!File.Exists(inputPath))
        {
            return new Error("Input file does not exist");
        }

        return File.OpenRead(inputPath);

    }
    protected async IAsyncEnumerable<string?> ReadInputLines(FileStream? inputFile)
    {
        if (inputFile is null)
        {
            yield break;
        }
        
        using var reader = new StreamReader(inputFile);
        string? line;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            yield return line;
        }
        yield break;
    }

    public abstract Task<Result<string>> Solve(string inputName, Variant variant = Variant.PartOne);
}