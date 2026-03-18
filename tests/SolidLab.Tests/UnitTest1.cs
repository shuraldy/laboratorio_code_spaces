using SolidLab.App;

namespace SolidLab.Tests;

public class ReportProcessorTests
{
    [Fact]
    public void Process_UsesMatchingFormatter_AndSavesResult()
    {
        var storage = new FakeStorage();
        var processor = new ReportProcessor(storage, new IReportFormatter[]
        {
            new PdfFormatter(),
            new JsonFormatter()
        });

        processor.Process("Ventas Q1", "PDF", "reporte.txt");

        Assert.Equal("reporte.txt", storage.LastPath);
        Assert.Equal("[PDF]Ventas Q1[/PDF]", storage.LastContent);
    }

    [Fact]
    public void Process_IsCaseInsensitive_ForFormatType()
    {
        var storage = new FakeStorage();
        var processor = new ReportProcessor(storage, new IReportFormatter[]
        {
            new JsonFormatter()
        });

        processor.Process("Ventas Q1", "json", "reporte.txt");

        Assert.Equal("{\"content\":\"Ventas Q1\"}", storage.LastContent);
    }

    [Fact]
    public void Process_Throws_WhenFormatIsNotSupported()
    {
        var storage = new FakeStorage();
        var processor = new ReportProcessor(storage, new IReportFormatter[]
        {
            new PdfFormatter()
        });

        var action = () => processor.Process("Ventas Q1", "XML", "reporte.txt");

        Assert.Throws<InvalidOperationException>(action);
    }

    private sealed class FakeStorage : IStorage
    {
        public string? LastPath { get; private set; }
        public string? LastContent { get; private set; }

        public void Save(string path, string content)
        {
            LastPath = path;
            LastContent = content;
        }
    }
}
