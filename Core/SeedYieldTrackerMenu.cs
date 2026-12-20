using osrs_farming_herblore_calc.Domain;

namespace osrs_farming_herblore_calc.Core;

public class SeedYieldTrackerMenu
{
    private int _userChoice;

    private readonly List<int> _validChoices = new()
    {
        1, 2
    };

    private readonly SeedYieldTracker _seedYieldTracker;

    private const int _displayStatsOption = 1;

    private const int _addRowOption = 2;

    public SeedYieldTrackerMenu(SeedYieldTracker tracker)
    {
        _seedYieldTracker = tracker;
    }

    public void DisplayMenu()
    {
        Console.WriteLine("Enter a number to select option.");
        Console.WriteLine("1) Display seed yield stats");
        Console.WriteLine("2) Add herb run row");
    }

    public async Task GetUserChoice()
    {
        var choice = Console.ReadLine();

        if (choice == null)
        {
            Console.WriteLine("No choice selected.");
            return;
        }

        var valid = int.TryParse(choice, out _userChoice);

        if (!valid)
        {
            Console.WriteLine("User input not valid, please enter a number to select option.");
            return;
        }

        await HandleChoice();
    }

    private async Task HandleChoice()
    {
        if (!_validChoices.Contains(_userChoice))
        {
            var validChoicesHint = "User input not valid, please select a valid option: ";
            _validChoices.ForEach(c => validChoicesHint += $"{c} ");
            Console.WriteLine(validChoicesHint);

            return;
        }

        switch (_userChoice)
        {
            case _displayStatsOption:
                _seedYieldTracker.DisplaySeedYieldStats();
                break;
            case _addRowOption:
                _seedYieldTracker.AppendSeedYieldStats();
                break;
            default:
                return;
        }
    }
}