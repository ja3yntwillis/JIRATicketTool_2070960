using OfficeOpenXml;
using System.Data;
using System.Text.Json.Nodes;

public static class ExcelHelper
{
    public static DataTable ExcelToDataTable(string filePath, string sheetName, bool hasHeader = true)
    {
        ExcelPackage.License.SetNonCommercialPersonal("WTW");

        var dt = new DataTable();

        using (var package = new ExcelPackage(new FileInfo(filePath)))
        {
            var worksheet = package.Workbook.Worksheets[sheetName];
            if (worksheet == null)
                throw new Exception($"Worksheet '{sheetName}' not found.");

            int startRow = hasHeader ? 2 : 1;
            int lastCol = worksheet.Dimension.End.Column;
            int lastRow = worksheet.Dimension.End.Row;

            // Add columns
            for (int col = 1; col <= lastCol; col++)
            {
                string columnName = hasHeader ? worksheet.Cells[1, col].Text : $"Column{col}";
                dt.Columns.Add(columnName);
            }

            // Add rows
            for (int row = startRow; row <= lastRow; row++)
            {
                var newRow = dt.NewRow();

                for (int col = 1; col <= lastCol; col++)
                {
                    newRow[col - 1] = worksheet.Cells[row, col].Text;
                }

                dt.Rows.Add(newRow);
            }
        }

        return dt;
    }
    public static void SaveDataTableToExcel(DataTable dt, string filePath, string sheetName)
    {
        ExcelPackage.License.SetNonCommercialPersonal("WTW");

        using (var package = new ExcelPackage(new FileInfo(filePath)))
        {
            var worksheet = package.Workbook.Worksheets[sheetName];
            if (worksheet == null)
                throw new Exception($"Worksheet '{sheetName}' not found.");

            int lastRow = dt.Rows.Count;
            int lastCol = dt.Columns.Count;

            // Write back dt values to Excel
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    worksheet.Cells[row + 2, col + 1].Value = dt.Rows[row][col];
                }
            }

            package.Save();
        }
    }
    public static string ExtractJiraKey(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return string.Empty;

        try
        {
            var node = JsonNode.Parse(json);
            return node?["key"]?.ToString() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }
}
