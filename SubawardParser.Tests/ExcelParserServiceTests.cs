using SubawardParser.Services;

namespace SubawardParser.Tests;

public class ExcelParserServiceTests
{
    private readonly ExcelParserService _parser = new();

    private static string GetTestFilePath(string fileName)
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestFiles", fileName);
    }

    [Fact]
    public void Example1_Should_Find_Expected_Subrecipients()
    {
        var results = _parser.ReadSubawards(GetTestFilePath("SubawardBudgetExample1.xlsx"));

        var names = results.Select(x => x.Name).ToList();

        Assert.Equal(4, results.Count);
        Assert.Contains("Indiana", names);
        Assert.Contains("Mayo", names);
        Assert.Contains("Purdue", names);
        Assert.Contains("Florida", names);
    }

    [Fact]
    public void Example1_Should_Parse_Subaward_Amounts_Without_Exempt_Costs()
    {
        var results = _parser.ReadSubawards(GetTestFilePath("SubawardBudgetExample1.xlsx"));

        Assert.Equal(25000, results.Single(x => x.Name == "Indiana").Amount);
        Assert.Equal(20637, results.Single(x => x.Name == "Mayo").Amount);
        Assert.Equal(25000, results.Single(x => x.Name == "Purdue").Amount);
        Assert.Equal(25000, results.Single(x => x.Name == "Florida").Amount);
    }

    [Fact]
    public void Example2_Should_Parse_Names_When_Name_Is_In_Same_Cell_As_SubawardLabel()
    {
        var results = _parser.ReadSubawards(GetTestFilePath("SubawardBudgetExample2.xlsx"));

        Assert.Equal(3, results.Count);
        Assert.Equal(25000, results.Single(x => x.Name == "Ecotek").Amount);
        Assert.Equal(20000, results.Single(x => x.Name == "Purdue").Amount);
        Assert.Equal(19782, results.Single(x => x.Name == "Mayo").Amount);
    }

    [Fact]
    public void Example3_Should_Skip_Subaward_Row_With_Missing_Recipient_Name()
    {
        var results = _parser.ReadSubawards(GetTestFilePath("SubawardBudgetExample3.xlsx"));

        var names = results.Select(x => x.Name).ToList();

        Assert.Equal(3, results.Count);
        Assert.Contains("U WA", names);
        Assert.Contains("U CO", names);
        Assert.Contains("Mayo", names);
        Assert.DoesNotContain("", names);
    }

    [Fact]
    public void AllExamples_Should_Aggregate_Subrecipient_Totals_Across_Files()
    {
        var files = new[]
        {
            "SubawardBudgetExample1.xlsx",
            "SubawardBudgetExample2.xlsx",
            "SubawardBudgetExample3.xlsx"
        };

        var totals = files
            .SelectMany(file => _parser.ReadSubawards(GetTestFilePath(file)))
            .GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(x => x.Amount),
                StringComparer.OrdinalIgnoreCase);

        Assert.Equal(25000, totals["Indiana"]);
        Assert.Equal(65419, totals["Mayo"]);    // 20637 + 19782 + 25000
        Assert.Equal(45000, totals["Purdue"]);  // 25000 + 20000
        Assert.Equal(25000, totals["Florida"]);
        Assert.Equal(25000, totals["Ecotek"]);
        Assert.Equal(25000, totals["U WA"]);
        Assert.Equal(25000, totals["U CO"]);
    }
}