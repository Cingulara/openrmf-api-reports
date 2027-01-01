using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using openrmf_read_api.Models;
using Xunit;

namespace tests.Models
{
    public class ExcelStyleSheetTests
    {
        [Fact]
        public void GenerateStylesheet_CanBeSavedAndReopenedInWorkbook()
        {
            using var stream = new MemoryStream();
            using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook, true))
            {
                var workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();
                var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet(new SheetData(
                    new Row(new Cell { CellReference = "A1", DataType = CellValues.InlineString, InlineString = new InlineString(new Text("Report")), StyleIndex = 2U })));
                workbookPart.Workbook.AppendChild(new Sheets()).Append(new Sheet
                {
                    Id = workbookPart.GetIdOfPart(worksheetPart),
                    SheetId = 1U,
                    Name = "Report"
                });
                workbookPart.AddNewPart<WorkbookStylesPart>().Stylesheet = ExcelStyleSheet.GenerateStylesheet();
            }

            stream.Position = 0;
            using var reopened = SpreadsheetDocument.Open(stream, false);
            var workbook = reopened.WorkbookPart;
            Assert.NotNull(workbook.WorkbookStylesPart.Stylesheet.CellFormats);
            var cell = workbook.WorksheetParts.Single().Worksheet.Descendants<Cell>().Single();
            Assert.Equal("Report", cell.InnerText);
            Assert.Equal(2U, cell.StyleIndex.Value);
        }
    }
}
