/**
* Tracks the number of herbs per seed for an individual herb run.
* Displays stats for all tracked herb runs.
**/
using System.Text;
using osrs_farming_herblore_calc.Core;
using osrs_farming_herblore_calc.Models;

namespace osrs_farming_herblore_calc.Domain;

public class SeedYieldTracker
{
    private readonly GoogleApiHandler _handler;
    private readonly bool _debug;
    // private readonly StreamWriter _writer;
    public SeedYieldTracker(GoogleApiHandler handler, bool debug)
    {
        _handler = handler;
        _debug = debug;
        // _writer = writer;
    }

    public void DisplaySeedYieldStats()
    {
        var stats = GetSeedYieldStats();

        if (stats == null)
        {
            Console.WriteLine("Failed to get stats");
            return;
        }

        var statsString = new StringBuilder()
            .Append("Seed Yield Stats\n")
            .AppendFormat("Max herbs per seed: {0}\n", stats.MaxHerbsPerSeed)
            .AppendFormat("Min herbs per seed: {0}\n", stats.MinHerbsPerSeed)
            .AppendFormat("Average herbs per seed: {0}\n", stats.AverageHerbsPerSeed)
            .AppendFormat("Median herbs per seed: {0}\n", stats.MedianHerbsPerSeed)
            .AppendFormat("Average herbs: {0}\n", stats.AverageHerbs)
            .AppendFormat("Max herbs: {0}\n", stats.MaxHerbs)
            .AppendFormat("Min herbs: {0}\n", stats.MinHerbs)
            .AppendFormat("Median herbs: {0}\n", stats.MedianHerbs)
            .ToString();
        
        Console.WriteLine(statsString);
    }

    public void AppendSeedYieldStats()
    {
        // var range = "'Seed Yield'!A9:D10";
        var now = DateTime.Now;

        Console.WriteLine($"time: {now:dd/MM/yyyy HHmm}", now);

        return;
    }

    private SeedYieldStats? GetSeedYieldStats()
    {
        var query = "F1:F";
        
        var valResp = _handler.GetCellData(query);

        if (valResp == null)
        {
            return null;
        }

        Log($"number of values: {valResp.Values.Count}");
        var index = 0;
        var currentSeedYieldStats = new SeedYieldStats();

        foreach(var list in valResp.Values)
        {
            Log($"number of values in list: {list.Count}");
            foreach(var val in list)
            {
                Log($"{val}");
                currentSeedYieldStats = GetStatBasedOnIndex(currentSeedYieldStats, index, (string?)val);
            }
            index++;
        }

        return currentSeedYieldStats;
    }

    private SeedYieldStats GetStatBasedOnIndex(SeedYieldStats currentStats, int index, string? value)
    {
        switch(index)
        {
            case 0:
                if (decimal.TryParse(value, out var maxHerbsPerSeed))
                {
                    return currentStats with {MaxHerbsPerSeed = maxHerbsPerSeed};
                }
                Log($"Failed to parse max herbs per seed from value: {value}");
                return currentStats;
            case 1:
                if (decimal.TryParse(value, out var minHerbsPerSeed))
                {
                    return currentStats with {MinHerbsPerSeed = minHerbsPerSeed};
                }
                Log($"Failed to parse min herbs per seed from value: {value}");
                return currentStats;
            case 2:
                if (decimal.TryParse(value, out var avgHerbsPerSeed))
                {
                    return currentStats with {AverageHerbsPerSeed = avgHerbsPerSeed};
                }
                Log($"Failed to parse avg herbs per seed from value: {value}");
                return currentStats;
            case 3:
                if (decimal.TryParse(value, out var medianHerbsPerSeed))
                {
                    return currentStats with {MedianHerbsPerSeed = medianHerbsPerSeed};
                }
                Log($"Failed to parse median herbs per seed from value: {value}");
                return currentStats;
            case 4:
                if (int.TryParse(value, out var maxHerbs))
                {
                    return currentStats with {MaxHerbs = maxHerbs};
                }
                Log($"Failed to parse max herbs from value: {value}");
                return currentStats;
            case 5:
                if (int.TryParse(value, out var minHerbs))
                {
                    return currentStats with {MinHerbs = minHerbs};
                }
                Log($"Failed to parse min herbs from value: {value}");
                return currentStats;
            case 6:
                if (decimal.TryParse(value, out var avgHerbs))
                {
                    return currentStats with {AverageHerbs = avgHerbs};
                }
                Log($"Failed to parse average herbs from value: {value}");
                return currentStats;
            case 7:
                if (int.TryParse(value, out var medianHerbs))
                {
                    return currentStats with {MedianHerbs = medianHerbs};
                }
                Log($"Failed to parse median herbs from value: {value}");
                return currentStats;
            default:
                return currentStats;
        }
    }

    private void Log(string msg)
    {
        if (_debug)
        {
            Console.WriteLine(msg);
        }
    }
}