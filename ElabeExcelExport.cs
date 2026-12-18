using System.Data;
using ClosedXML.Excel;

namespace RefreshVIR
{
    internal static class ElabeExcelExport
    {
        public static void Write(DataTable table, string filePath)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("ELABE");

            for (int col = 0; col < table.Columns.Count; col++)
            {
                var cell = sheet.Cell(1, col + 1);
                cell.Value = table.Columns[col].ColumnName;
                cell.Style.Font.Bold = true;
            }

            int excelRow = 2;
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;

                for (int col = 0; col < table.Columns.Count; col++)
                {
                    object value = row[col];
                    if (value is DBNull or null)
                        continue;

                    var cell = sheet.Cell(excelRow, col + 1);
                    switch (value)
                    {
                        case int i:
                            cell.Value = i;
                            break;
                        case long l:
                            cell.Value = l;
                            break;
                        case float f:
                            cell.Value = f;
                            break;
                        case double d:
                            cell.Value = d;
                            break;
                        case decimal m:
                            cell.Value = m;
                            break;
                        default:
                            cell.Value = Convert.ToString(value) ?? string.Empty;
                            break;
                    }
                }

                excelRow++;
            }

            sheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }
    }
}
