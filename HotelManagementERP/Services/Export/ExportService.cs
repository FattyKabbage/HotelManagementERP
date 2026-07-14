using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Text;

namespace HotelManagementERP.Services.Export
{
    public class ExportService : IExportService
    {
        public XLWorkbook CreateWorkbook(
            string worksheetName,
            List<string> headers,
            List<List<object>> rows)
        {
            var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add(worksheetName);

            for (int i = 0; i < headers.Count; i++)
            {
                var cell = ws.Cell(1, i + 1);

                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            for (int r = 0; r < rows.Count; r++)
            {
                for (int c = 0; c < rows[r].Count; c++)
                {
                    var cell = ws.Cell(r + 2, c + 1);

                    cell.Value = rows[r][c]?.ToString() ?? "";
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }
            }

            ws.Columns().AdjustToContents();

            return workbook;
        }

        public byte[] ExportToExcel(XLWorkbook workbook)
        {
            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }

        public byte[] ExportToPdf(
            string title,
            List<string> headers,
            List<List<object>> rows)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text(title)
                        .FontSize(20)
                        .Bold();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            for (int i = 0; i < headers.Count; i++)
                                columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            foreach (var item in headers)
                            {
                                header.Cell()
                                    .Border(1)
                                    .Background(Colors.Grey.Lighten2)
                                    .Padding(5)
                                    .Text(item)
                                    .Bold();
                            }
                        });

                        foreach (var row in rows)
                        {
                            foreach (var cell in row)
                            {
                                table.Cell()
                                    .Border(1)
                                    .Padding(5)
                                    .Text(cell?.ToString() ?? "");
                            }
                        }
                    });
                });
            }).GeneratePdf();
        }

        public byte[] ExportToCsv(
            List<string> headers,
            List<List<object>> rows)
        {
            var builder = new StringBuilder();

            builder.AppendLine(string.Join(",", headers));

            foreach (var row in rows)
            {
                builder.AppendLine(
                    string.Join(",", row.Select(x => $"\"{x}\"")));
            }

            return Encoding.UTF8.GetBytes(builder.ToString());
        }
    }
}