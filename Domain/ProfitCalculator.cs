using osrs_farming_herblore_calc.Models;

namespace osrs_farming_herblore_calc.Domain;

public class ProfitCalculator
{
    private readonly bool _debug = false;
    private readonly string _getItemByIdPath = "api/v2/osrs/latest?id=";
    private readonly HttpClient _httpClient;

    public ProfitCalculator(HttpClient httpClient, bool? debug)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException($"{typeof(HttpClient)} is required");
        _debug = debug ?? false;
    }

    public async Task<List<ProfitCalculation>> CalculateProfitForPotions(IEnumerable<PotionComponents> potions)
    {
        List<ProfitCalculation> calculations = new();

        foreach(var components in potions)
        {
            await GetPriceForComponents(components);

            decimal breakEvenPoint = GetBreakEvenPoint(components);
            decimal profitFor8Herbs = GetProfit(components);

            var calculation = new ProfitCalculation()
            {
              Name = components.Name,
              BreakEvenPoint = breakEvenPoint,
              ProfitPer8Herbs = profitFor8Herbs,  
            };

            calculations.Add(calculation);
        }

        return calculations;
    }

    private async Task GetPriceForComponents(PotionComponents components)
    {
        await GetPriceForItem(components.Potion);
        await GetPriceForItem(components.Seed);
    }

    private async Task GetPriceForItem(Item item)
    {
        using HttpResponseMessage response = await _httpClient.GetAsync(_getItemByIdPath + item.Id);

        if (_debug)
        {
            WriteRequestToConsole(response);
        }

        response.EnsureSuccessStatusCode();

        var jsonResponse = await response.Content.ReadAsStringAsync();
        var price = GetPriceFromResponse(jsonResponse);
        item.Price = price;
    }

    private decimal GetProfit(PotionComponents components)
    {
        // Expected profit for 8 herbs (6 potions)
        decimal potionPrice = components.Potion.Price;
        decimal seedPrice = components.Seed.Price;

        decimal totalCost = seedPrice;
        decimal revenueHerbs = 8m * 0.75m * potionPrice;  // 1 herb makes 0.75 of a 4 dose pot
        
        return revenueHerbs - totalCost;
    }

    private decimal GetBreakEvenPoint(PotionComponents components)
    {
        decimal potionPrice = components.Potion.Price;
        decimal seedPrice = components.Seed.Price;

        if (_debug)
        {
            Console.WriteLine($"Prices for: {components.Name}");
            Console.WriteLine($"Potion Price: {potionPrice}");
            Console.WriteLine($"Seed Price: {seedPrice}");
            Console.WriteLine(); 
        }

        decimal totalCost = seedPrice;
        decimal breakEvenPointPotions = totalCost / potionPrice;
        return Math.Ceiling(breakEvenPointPotions * 1.25m); // It takes 1.25 herbs to make a 4 dose potion
    }

    private decimal GetPriceFromResponse(String response)
    {
        var stripped = response
            .Replace("{", "")
            .Replace("}", "");

        var tokens = stripped.Split("\"high\":");
        var priceString = tokens[1].Split(",")[0];

        if (!decimal.TryParse(priceString, out decimal price))
        {
            throw new Exception("Failed to get price");
        }

        if (price == 0m)
        {
            throw new Exception("Price is 0 when it should not be");
        }

        return price;
    }

    private void WriteRequestToConsole(HttpResponseMessage response)
    {
        if (response is null)
        {
            Console.WriteLine("Response is null");
            return;
        }

        var request = response.RequestMessage;

        Console.Write($"{request?.Method} ");
        Console.Write($"{request?.RequestUri} ");
        Console.WriteLine($"HTTP/{request?.Version}");
        Console.WriteLine($"{request?.Headers}");
    }
}