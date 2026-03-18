using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SolidLab.App;

public class FileStorage : IStorage
{
    public void Save(string path, string content)
    {
        File.WriteAllText(path, content);
    }
}

public class PdfFormatter : IReportFormatter
{
    public string FormatType => "PDF";

    public string Format(string content)
    {
        return $"[PDF]{content}[/PDF]";
    }
}

public class JsonFormatter : IReportFormatter
{
    public string FormatType => "JSON";

    public string Format(string content)
    {
        return $"{{\"content\":\"{content}\"}}";
    }
}

public class ReportProcessor
{
    private readonly IStorage _storage;
    private readonly IReadOnlyCollection<IReportFormatter> _formatters;

    public ReportProcessor(IStorage storage, IEnumerable<IReportFormatter> formatters)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        _formatters = formatters?.ToArray() ?? throw new ArgumentNullException(nameof(formatters));
    }

    public void Process(string content, string format, string outputPath)
    {
        var formatter = _formatters.FirstOrDefault(f =>
            string.Equals(f.FormatType, format, StringComparison.OrdinalIgnoreCase));

        if (formatter is null)
        {
            throw new InvalidOperationException($"Formato no soportado: {format}");
        }

        var formattedContent = formatter.Format(content);
        _storage.Save(outputPath, formattedContent);

        Console.WriteLine($"Reporte convertido a {formatter.FormatType} y guardado en {outputPath}.");
    }
}
