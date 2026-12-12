using System;
using System.Data;
using System.Text;
using ClosedXML.Excel;

namespace HospitalClient.Services
{
    internal class ReportService
    {
        public static void Export(DataTable table, string title)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx|Текстовый файл (*.txt)|*.txt",
                FileName = title
            };
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            if (dlg.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                ToXlsx(table, dlg.FileName, title);
            else
                ToTxt(table, dlg.FileName, title);

            MessageBox.Show("Отчёт сохранён:\n" + dlg.FileName, "Готово");
        }

        private static void ToXlsx(DataTable table, string fileName, string title)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(title);
            worksheet.Cell(1, 1).InsertTable(table);
            workbook.SaveAs(fileName);
        }

        private static void ToTxt(DataTable table, string fileName, string title)
        {
            var sb = new StringBuilder();
            sb.AppendLine(title);
            sb.AppendLine($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine();

            sb.AppendLine(string.Join("\t", table.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));
            foreach (DataRow row in table.Rows)
                sb.AppendLine(string.Join("\t", row.ItemArray.Select(v => v?.ToString())));

            File.WriteAllText(fileName, sb.ToString(), Encoding.UTF8);
        }
    }
}
