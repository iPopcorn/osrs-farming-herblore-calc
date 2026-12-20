using osrs_farming_herblore_calc.Models;
using osrs_farming_herblore_calc.Constants;
using osrs_farming_herblore_calc.Domain;
using osrs_farming_herblore_calc.Core;

using System.Net.Http.Headers;
using static System.IO.Path;
using static System.IO.Directory;


var debug = false;

HttpClient httpClient = new()
{
    BaseAddress = new Uri("https://prices.runescape.wiki")
};

httpClient.DefaultRequestHeaders.UserAgent.Add(
    new ProductInfoHeaderValue(new ProductHeaderValue("farming_herblore_calc_ipopcorn_on_Discord")));

var currentDir = GetCurrentDirectory();
var filePath = Join(currentDir, "Data", "SeedYield.csv");
var credentialPath = Join(currentDir, "credentials_service_account.json");
var fileReader = File.OpenText(filePath);
var credentialFileStream = File.OpenText(credentialPath).BaseStream;

List<PotionComponents> potionsToGet = new()
{
    new PotionComponents("prayer", new Item("Prayer potion(4)", ItemIds.PRAYER_POT_4), new Item("Ranarr seed", ItemIds.RANARR_SEED)),
    new PotionComponents("super restore", new Item("Super restore(4)", ItemIds.SUPER_RESTORE_4), new Item("Snapdragon seed", ItemIds.SNAPDRAGON_SEED)),
    new PotionComponents("sara brew", new Item("Saradomin brew(4)", ItemIds.SARADOMIN_BREW_4), new Item("Toadflax seed", ItemIds.TOADFLAX_SEED)),
    new PotionComponents("super att", new Item("Super attack(4)", ItemIds.SUPER_ATTACK_4), new Item("Irit seed", ItemIds.IRIT_SEED)),
    new PotionComponents("super str", new Item("Super strength(4)", ItemIds.SUPER_STRENGTH_4), new Item("Kwuarm seed", ItemIds.KWUARM_SEED)), 
    new PotionComponents("super def", new Item("Super defense(4)", ItemIds.SUPER_DEFENSE_4), new Item("Cadantine seed", ItemIds.CADANTINE_SEED)),
    new PotionComponents("antifire", new Item("Antifire potion(4)", ItemIds.ANTIFIRE_POT_4), new Item("Lantadyme seed", ItemIds.LANTADYME_SEED)),
};



var googleApiHandler = new GoogleApiHandler(credentialFileStream);
var calculator = new ProfitCalculator(httpClient, potionsToGet, debug);
var seedYieldTracker = new SeedYieldTracker(googleApiHandler, debug);

var seedYieldTrackerMenu = new SeedYieldTrackerMenu(seedYieldTracker);
var menu = new MainMenu(calculator, seedYieldTrackerMenu);

menu.DisplayMenu();
await menu.GetUserChoice();