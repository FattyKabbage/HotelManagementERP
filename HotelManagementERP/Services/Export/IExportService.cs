using ClosedXML.Excel;

namespace HotelManagementERP.Services.Export
{
    public interface IExportService
    {
        XLWorkbook CreateWorkbook(
            string worksheetName,
            List<string> headers,
            List<List<object>> rows);

        byte[] ExportToExcel(XLWorkbook workbook);

        byte[] ExportToPdf(
            string title,
            List<string> headers,
            List<List<object>> rows);

        byte[] ExportToCsv(
            List<string> headers,
            List<List<object>> rows);
    }
}