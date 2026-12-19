using AdventOfCode.Y2K26;

Console.Clear();

Solver solver = new Day01Solver();
var result = await solver.Solve("full", Variant.PartTwo);


if (result is Error e)
{
    Console.BackgroundColor = ConsoleColor.DarkRed;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"Error: {e.Message}");
    return;
} else if (result is string s)
{
    Console.WriteLine($"OK: {s}");
}
