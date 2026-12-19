/**
* Handles authentication and communication with google APIs
**/
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;

namespace osrs_farming_herblore_calc.Core;

public class GoogleApiHandler
{
    private readonly ServiceAccountCredential _serviceAccountCredential;
    private readonly SheetsService _sheets;
    private readonly SpreadsheetsResource.ValuesResource _valuesResource;
    private readonly List<string> _scopes = [];
    private readonly string _appName = "OSRS Farming Herblore Calculator";
    private readonly string _sheetId = "1UCwaxcD6ymrsisDNjCsgXD2kNjFM8mXZVASy3H4PUq4";
    
    public GoogleApiHandler(Stream stream)
    {
        _serviceAccountCredential = CredentialFactory.FromStream<ServiceAccountCredential>(stream);
        _sheets = new SheetsService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = _serviceAccountCredential,
            ApplicationName = _appName
        });
        _valuesResource = new(_sheets);
    }

    public ValueRange? GetCellData(string query)
    {
        return _valuesResource.Get(_sheetId, query).Execute();
    }

    public void AppendRow(string range, IList<IList<object>> values)
    {
        var req = new ValueRange()
        {
            Values = values
        };

        _ = _valuesResource.Append(req, _sheetId, range).Execute();

        return;
    }

    public void GetSheet()
    {
        // var spreadsheet = await _sheets.Spreadsheets.Get(_sheetId).ExecuteAsStreamAsync();
        var filter = new DataFilter
        {
            A1Range = "'Seed Yield'"
        };
        var filters = new List<DataFilter>
        {
            filter
        };
        var req = new GetSpreadsheetByDataFilterRequest
        {
            DataFilters = filters
        };

        Spreadsheet resp = _sheets.Spreadsheets.GetByDataFilter(req, _sheetId).Execute();

        Console.WriteLine($"spreadsheet: {resp}");
        Console.WriteLine($"number of sheets: {resp.Sheets.Count}");
        
        foreach(Sheet sheet in resp.Sheets)
        {
            if (sheet.Tables == null)
            {
                Console.WriteLine("Sheet data is null");
                // return;
            }
            Console.WriteLine($"sheet data: {sheet.Tables}");
        }

        SpreadsheetsResource.ValuesResource values = new(_sheets);
        
        var valResp = values.Get(_sheetId, "F1:F").Execute();
        Console.WriteLine($"number of values: {valResp.Values.Count}");

        foreach(var list in valResp.Values)
        {
            Console.WriteLine($"number of values in list: {list.Count}");
            foreach(var val in list)
            {
                Console.WriteLine($"{val}");
            }
        }
    }
}