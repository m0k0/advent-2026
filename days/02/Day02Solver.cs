using System.Drawing;
using AdventOfCode.Y2K26;

record Waypoint(char Id, string Name);
public class Day02Solver : Solver
{

    public Day02Solver()
        : base(2)
    {

    }

    public override async Task<Result<string>> Solve(string inputName, Variant variant = Variant.PartOne)
    {

        var inputFileResult = GetInputFile(inputName);
        if (inputFileResult is Error e)
        {
            return e;
        }
        var inputFile = inputFileResult.Value as FileStream;

        var results = new List<int>();
        var definedWaypoints = new Waypoint[]{
            new('r', "Red"),
            new('o', "Orange"),
            new('y', "Yellow"),
            new('g', "Green"),
            new('b', "Blue"),
            new('v', "Violet"),
        };
        var definedWaypointsSignature = string.Join('\0',
            definedWaypoints.Select(w => w.Id));

        await foreach (var line in ReadInputLines(inputFile))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var program = line.Trim().ToCharArray();

            var position = 0;
            var totalDistance = 0;
            foreach (var nextWaypointId in program)
            {
                var distance = 0;
                if (!definedWaypointsSignature.Contains(nextWaypointId))
                {
                    return new Error($"Invalid waypoint in program: '{program}', '{nextWaypointId}'");
                }
                var currentWaypoint = definedWaypoints[position % definedWaypoints.Length];
                while (currentWaypoint.Id != nextWaypointId || distance == 0)
                {
                    position++;
                    distance++;
                    currentWaypoint = definedWaypoints[position % definedWaypoints.Length];
                }
                totalDistance += distance;
            }

            results.Add(totalDistance);

        }

        return string.Join('\n', results);
    }
}