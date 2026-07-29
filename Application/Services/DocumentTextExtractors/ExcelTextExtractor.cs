using Application.Interfaces.External;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Text;

namespace Application.Services.DocumentTextExtractors
{
    public class ExcelTextExtractor : IDocumentTextExtractor
    {
        public string[] SupportedExtensions => new[] { ".xlsx" };

        public async Task<string> ExtractTextAsync(Stream fileStream, string extension, CancellationToken ct)
        {
            return await Task.Run(() =>
            {
                var stringBuilder = new StringBuilder();

                using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(fileStream, false))
                {
                    WorkbookPart? workbookPart = spreadsheetDocument.WorkbookPart;
                    if (workbookPart == null)
                        return string.Empty;

                    SharedStringTablePart? sstPart = workbookPart.GetPartsOfType<SharedStringTablePart>().FirstOrDefault();
                    SharedStringTable? sst = sstPart?.SharedStringTable;

                    foreach (WorksheetPart worksheetPart in workbookPart.WorksheetParts)
                    {
                        ct.ThrowIfCancellationRequested();

                        Worksheet worksheet = worksheetPart.Worksheet;
                        SheetData? sheetData = worksheet.Elements<SheetData>().FirstOrDefault();

                        if (sheetData != null)
                        {
                            foreach (Row row in sheetData.Elements<Row>())
                            {
                                ct.ThrowIfCancellationRequested();

                                bool rowHasData = false;

                                foreach (Cell cell in row.Elements<Cell>())
                                {
                                    string? cellValue = cell.CellValue?.Text;

                                    if (!string.IsNullOrEmpty(cellValue))
                                    {
                                        if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
                                        {
                                            if (sst != null && int.TryParse(cellValue, out int ssid))
                                            {
                                                cellValue = sst.ElementAt(ssid).InnerText;
                                            }
                                        }

                                        stringBuilder.Append(cellValue).Append(" \t ");
                                        rowHasData = true;
                                    }
                                }

                                if (rowHasData)
                                {
                                    stringBuilder.AppendLine();
                                }
                            }
                        }
                    }
                }

                return stringBuilder.ToString().Trim();

            }, ct);
        }
    }
}


