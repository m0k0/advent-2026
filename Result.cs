namespace AdventOfCode.Y2K26;

public union Result<T>(T, Error);
public record Error(string Message);