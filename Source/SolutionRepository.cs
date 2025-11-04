namespace AdventOfCode;

public static class SolutionRepository
{
    private static readonly List<ISolution> _allSolutions = [
        new Day01.Solution(),
        new Day02.Solution(),
        new Day03.Solution(),
        new Day04.Solution(),
        new Day05.Solution(),
        new Day06.Solution(),
        new Day07.Solution(),
        new Day08.Solution(),
        new Day09.Solution(),
        new Day10.Solution(),
        new Day11.Solution(),
        new Day12.Solution(),
    ];

    public static ISolution GetSolutionByDay(int day)
    {
        if (day > _allSolutions.Count || 0 >= day)
        {
            throw new ArgumentOutOfRangeException($"'{nameof(day)}' must be between 1 and 25");
        }
        return _allSolutions[day - 1];
    }

    public static List<ISolution> GetAllSolutions()
    {
        return _allSolutions;
    }
}