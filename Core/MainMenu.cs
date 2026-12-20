

using osrs_farming_herblore_calc.Domain;


/**
* Allow the user to select what feature to run.
* Run the feature based on user selection.
**/
namespace osrs_farming_herblore_calc.Core;

public class MainMenu
{
    private int _userChoice;
    private readonly ProfitCalculator _calculator;
    private readonly SeedYieldTrackerMenu _seedYieldTrackerMenu;
    private const int _profitCalculatorOption = 1;
    private const int _seedYieldTrackerOption = 3;

    private readonly List<int> _validChoices = new()
    {
        1, 2, 3
    };

    public MainMenu(ProfitCalculator calculator, SeedYieldTrackerMenu seedYieldTrackerMenu)
    {
        _calculator = calculator;
        _seedYieldTrackerMenu = seedYieldTrackerMenu;
    }

    public void DisplayMenu()
    {
        Console.WriteLine("Enter a number to select option.");
        Console.WriteLine("1) Profit Calculator");
        Console.WriteLine("2) Profit Tracker");
        Console.WriteLine("3) Seed Yield Tracker");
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
            case _profitCalculatorOption:
                await _calculator.CalculateProfitForPotions();
                _calculator.DisplayCalculations();
                return;
            case _seedYieldTrackerOption:
                _seedYieldTrackerMenu.DisplayMenu();
                await _seedYieldTrackerMenu.GetUserChoice();
                return;
            default:
                Console.WriteLine("TODO: This feature hasn't been implemented yet");
                return;
        }
    }
}