# Subaward Parser

## Overview

This project is a .NET console application that reads Excel budget spreadsheets and extracts subrecipient subaward information from the **"G. Other Direct Costs"** section.

For each spreadsheet, the application:

* Prints the file name
* Lists all detected subrecipients
* Aggregates subaward totals across files
* Outputs a final summary grouped by subrecipient

The parser was built to handle multiple spreadsheet layouts similar to the sample files provided.

---

## Technologies Used

* .NET 9
* C#
* ClosedXML
* xUnit

---

## Project Structure

```text
SubawardParser/
│
├── SubawardParser/
│   ├── Models/
│   ├── Services/
│   ├── Program.cs
│   └── SubawardParser.csproj
│
├── SubawardParser.Tests/
│   ├── TestFiles/
│   ├── ExcelParserServiceTests.cs
│   └── SubawardParser.Tests.csproj
│
└── README.md
```

---

## Running the Application

From the root directory:

```bash
dotnet build SubawardParser/SubawardParser.csproj
dotnet run --project SubawardParser/SubawardParser.csproj
```

By default, the application looks for Excel files inside a `Spreadsheets` folder. You can also provide a custom folder path as a command-line argument.

Example:

```bash
dotnet run --project SubawardParser/SubawardParser.csproj ./Spreadsheets
```

---

## Running Unit Tests

```bash
dotnet test SubawardParser.Tests/SubawardParser.Tests.csproj
```

---

## Parsing Logic

The parser works by:

1. Finding the `"G. Other Direct Costs"` section
2. Looking for rows that begin with `"Subaward:"`
3. Extracting the subrecipient name
4. Identifying the correct total column(s)
5. Aggregating totals across all spreadsheets

The implementation supports several layout variations, including:

* Subrecipient names embedded directly in the `"Subaward:"` cell
* Subrecipient names stored in the next column
* Different total column positions
* Separate sponsor and cost-share total columns

---

## Assumptions

1. Only rows explicitly containing `"Subaward:"` are treated as subrecipient rows.

2. Rows such as `"Exempt Subaward Costs (>$25k)"` are not included in subrecipient totals because they do not explicitly identify a subrecipient using the format `"Subaward: {SubRecipientName}"`.

3. A valid subrecipient row must contain:

   * `"Subaward:"`
   * a non-empty subrecipient name

4. Rows containing `"Subaward:"` without a subrecipient name are treated as incomplete or malformed and are ignored.

5. The spreadsheets are assumed to follow the same general structure as the provided examples:

   * `"G."` appears in column A
   * `"Other Direct Costs"` identifies the section
   * subaward rows appear underneath that section

6. The parser supports multiple spreadsheet layouts, including:

   * subrecipient names in a different column
   * subrecipient names embedded directly in Subaward column
   * varying total column locations

7. If sponsor and cost-share totals are split across multiple columns, the parser sums all detected total-related columns for that row.

8. Currency values are assumed to be valid numeric or currency-formatted Excel cells.

9. Total columns are identified dynamically by locating headers containing `"Total"` instead of relying on fixed column indexes.

10. Spreadsheet formatting may vary, but the overall structure of the `"G. Other Direct Costs"` section is expected to remain consistent.

---

## Questions / Clarifications

1. Should `"Exempt Subaward Costs"` rows be included in the total for the preceding subrecipient, or should totals only include rows explicitly labeled `"Subaward: {SubRecipientName}"`? (Ignored in this scenario)

2. Can a spreadsheet contain more than one `"G. Other Direct Costs"` section?

3. Can subaward rows appear outside the `"G. Other Direct Costs"` section?

4. Are there additional spreadsheet layouts beyond the provided examples that should be supported?

5. If a row contains `"Subaward:"` but no subrecipient name, should it be ignored, logged as a warning, or treated as an error? (It is ignored in this case)

6. Are monetary values always guaranteed to be valid numeric or currency-formatted Excel cells?

7. Could future spreadsheet formats contain more than two total columns?

8. Should malformed rows generate validation warnings, or should they simply be skipped?

9. Should support for legacy `.xls` files be added in addition to `.xlsx`?

---

## Unit Test Coverage

The test suite covers:

* Detection of expected subrecipients
* Correct parsing of subaward amounts
* Multiple spreadsheet layout variations
* Aggregation across multiple files
* Ignoring malformed rows with missing subrecipient names

---

## Notes

The parser intentionally avoids hardcoded row numbers and fixed column indexes so it can better handle layout differences across spreadsheets.
The README doc is written with the help of AI.
