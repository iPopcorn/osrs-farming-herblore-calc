/**
* Tracks the number of herbs per seed for an individual herb run.
* Displays stats for all tracked herb runs.
**/

namespace osrs_farming_herblore_calc.Domain;

public class SeedYieldTracker
{
    private readonly StreamReader _reader;
    // private readonly StreamWriter _writer;
    public SeedYieldTracker(StreamReader reader)
    {
        _reader = reader;
        // _writer = writer;
    }

    public void DisplaySeedYieldStats()
    {
        decimal maxHerbsPerSeed = 0;

        while(!_reader.EndOfStream)
        {
            var line = _reader.ReadLine();
            Console.WriteLine(line);
        }
    }
}