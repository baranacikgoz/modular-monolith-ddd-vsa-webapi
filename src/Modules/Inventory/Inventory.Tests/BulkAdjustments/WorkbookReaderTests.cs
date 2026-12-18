using ClosedXML.Excel;
using Inventory.Infrastructure.BulkAdjustments;
using Inventory.Tests.Support;
using Xunit;

namespace Inventory.Tests.BulkAdjustments;

public class WorkbookReaderTests
{
    private static readonly Guid FirstProduct = Guid.Parse("0b8e3a52-9d57-4d1e-b6a2-3f0c8d6a1e11");
    private static readonly Guid SecondProduct = Guid.Parse("7f1c2d34-5a6b-4c7d-8e9f-0a1b2c3d4e5f");

    [Fact]
    public void ReadRows_SkipsTheHeaderAndBlankRowsAndKeepsExcelRowNumbers()
    {
        using var workbook = new MemoryStream(Workbooks.Build(
            [FirstProduct, 5],
            ["", ""],
            [SecondProduct, -2]));

        var rows = WorkbookReader.ReadRows(workbook).ToList();

        Assert.Equal([2, 4], rows.Select(r => r.RowNumber));
        Assert.Equal([FirstProduct.ToString(), "5"], rows[0].Cells);
        Assert.Equal([SecondProduct.ToString(), "-2"], rows[1].Cells);
    }

    [Fact]
    public void ReadRows_ReadTwiceFromTheSameStream_LeavesTheStreamOpenForTheSecondPass()
    {
        using var workbook = new MemoryStream(Workbooks.Build([FirstProduct, 5]));

        var counted = WorkbookReader.ReadRows(workbook).Count();
        workbook.Position = 0;
        var rows = WorkbookReader.ReadRows(workbook).ToList();

        Assert.Equal(1, counted);
        Assert.Single(rows);
    }

    [Fact]
    public void ReadRows_FileThatIsNotAWorkbook_Throws()
    {
        using var notAWorkbook = new MemoryStream("plain text"u8.ToArray());

        Assert.ThrowsAny<Exception>(() => WorkbookReader.ReadRows(notAWorkbook).ToList());
    }

    [Fact]
    public void ReadRows_WorkbookWithASecondWorksheet_ReadsOnlyTheFirst()
    {
        using var source = new XLWorkbook();
        foreach (var (sheetName, quantity) in new[] { ("First", 5), ("Second", 7) })
        {
            var sheet = source.Worksheets.Add(sheetName);
            sheet.Cell(1, 1).Value = "ProductId";
            sheet.Cell(1, 2).Value = "Quantity";
            sheet.Cell(2, 1).Value = FirstProduct.ToString();
            sheet.Cell(2, 2).Value = quantity;
        }

        using var workbook = new MemoryStream();
        source.SaveAs(workbook);
        workbook.Position = 0;

        var row = Assert.Single(WorkbookReader.ReadRows(workbook));

        Assert.Equal([FirstProduct.ToString(), "5"], row.Cells);
    }
}
