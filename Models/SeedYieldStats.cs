namespace osrs_farming_herblore_calc.Models;

public record SeedYieldStats
{
    public decimal MaxHerbsPerSeed { get; init; }
    public decimal MinHerbsPerSeed { get; init; }
    public decimal AverageHerbsPerSeed { get; init; }
    public decimal MedianHerbsPerSeed { get; init; }
    public decimal AverageHerbs { get; init; }
    public int MaxHerbs { get; init; }
    public int MinHerbs { get; init; }
    public int MedianHerbs { get; init; }
}