using ClosedXML.Excel;
using SubawardParser.Models;

namespace SubawardParser.Services;

public class ExcelParserService
{
    public List<Subaward> ReadSubawards(string filePath)
    {
        var results = new List<Subaward>();
        using var workbook = new XLWorkbook(filePath);

        foreach (var worksheet in workbook.Worksheets)
        {
            bool inOtherDirectCostsSection = false;
            var totalColumns = FindTotalColumns(worksheet);
            foreach (var row in worksheet.RowsUsed())
            {
                string columnA = GetText(row.Cell("A"));
                string columnB = GetText(row.Cell("B"));
                string columnC = GetText(row.Cell("C"));

                string rowText = string.Join(" ", row.CellsUsed().Select(GetText));

                if (IsOtherDirectCostsHeader(columnA, rowText))
                {
                    inOtherDirectCostsSection = true;
                    continue;
                }

                if (!inOtherDirectCostsSection)
                {
                    continue;
                }

                if (IsNextSection(columnA))
                {
                    break;
                }

                if (!columnB.StartsWith("Subaward:", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string name = GetSubrecipientName(columnB, columnC);

                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }
                
                decimal amount = GetSubawardAmount(row, totalColumns);

                results.Add(new Subaward
                {
                    Name = name,
                    Amount = amount
                });
            }
        }
        return results;
    }

    private static bool IsOtherDirectCostsHeader(string columnA, string rowText)
    {
        return columnA.Equals("G.", StringComparison.OrdinalIgnoreCase)
            && rowText.Contains("Other Direct Costs", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsNextSection(string columnA)
    {
        if (string.IsNullOrWhiteSpace(columnA))
        {
            return false;
        }

        return !columnA.Equals("G.", StringComparison.OrdinalIgnoreCase)
               && columnA.EndsWith(".");
    }

    private static string GetSubrecipientName(string columnB, string columnC)
    {
        string nameFromColumnB = columnB
            .Replace("Subaward:", "", StringComparison.OrdinalIgnoreCase)
            .Trim();

        if (!string.IsNullOrWhiteSpace(nameFromColumnB))
        {
            return nameFromColumnB;
        }

        return columnC.Trim();
    }

    private static List<int> FindTotalColumns(IXLWorksheet worksheet)
    {
        var totalColumns = new List<int>();

        foreach (var row in worksheet.RowsUsed())
        {
            foreach (var cell in row.CellsUsed())
            {
                string text = GetText(cell);

                if (!text.Equals("Total", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var mergedRange = cell.MergedRange();

                if (mergedRange != null)
                {
                    int firstColumn = mergedRange.RangeAddress.FirstAddress.ColumnNumber;
                    int lastColumn = mergedRange.RangeAddress.LastAddress.ColumnNumber;

                    for (int col = firstColumn; col <= lastColumn; col++)
                    {
                        totalColumns.Add(col);
                    }
                }
                else
                {
                    totalColumns.Add(cell.Address.ColumnNumber);
                }
            }
        }

        return totalColumns.Distinct().OrderBy(x => x).ToList();
    }

    private static decimal GetSubawardAmount(IXLRow row, List<int> totalColumns)
    {
        decimal total = 0;

        foreach (int columnNumber in totalColumns)
        {
            if (TryGetDecimal(row.Cell(columnNumber), out decimal value))
            {
                total += value;
            }
        }

        return total;
    }

    private static bool TryGetDecimal(IXLCell cell, out decimal value)
    {
        if (cell.TryGetValue(out value))
        {
            return true;
        }

        string text = GetText(cell)
            .Replace("$", "")
            .Replace(",", "")
            .Trim();

        return decimal.TryParse(text, out value);
    }

    private static string GetText(IXLCell cell)
    {
        return cell.GetValue<string>().Trim();
    }
}