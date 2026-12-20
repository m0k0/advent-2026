using AdventOfCode.Y2K26;

Console.Clear();

Solver solver = new Day02Solver();
var result = await solver.Solve("full", Variant.PartOne);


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
