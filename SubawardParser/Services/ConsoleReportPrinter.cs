using SubawardParser.Models;

namespace SubawardParser.Services;

public class ConsoleReportPrinter
{
    public void PrintPerFile(string fileName, List<Subaward> subawards)
    {
        Console.WriteLine($"File: {fileName}");

        if (!subawards.Any())
        {
            Console.WriteLine("  No subawards found.");
        }

        foreach (var subaward in subawards)
        {
            Console.WriteLine($"  - {subaward.Name}");
        }

        Console.WriteLine();
    }

    public void PrintSummary(Dictionary<string, decimal> totals)
    {
        Console.WriteLine("========== SUMMARY ==========");

        foreach (var item in totals.OrderBy(x => x.Key))
        {
            Console.WriteLine($"{item.Key}: {item.Value:C}");
        }
    }
}