using SubawardParser.Models;
using SubawardParser.Services;

var folderPath = args.Length > 0
    ? args[0]
    : Path.Combine(Directory.GetCurrentDirectory(), "Spreadsheets");

if (!Directory.Exists(folderPath))
{
    Console.WriteLine($"Folder does not exist: {folderPath}");
    return;
}

var excelParser = new ExcelParserService();
var printer = new ConsoleReportPrinter();
var allTotals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
var files = Directory.GetFiles(folderPath, "*.xlsx");

foreach (var file in files)
{
    var subawards = excelParser.ReadSubawards(file);
    printer.PrintPerFile(Path.GetFileName(file), subawards);

    foreach (var subaward in subawards)
    {
        if (!allTotals.ContainsKey(subaward.Name))
        {
            allTotals[subaward.Name] = 0;
        }
        allTotals[subaward.Name] += subaward.Amount;
    }
}
printer.PrintSummary(allTotals);