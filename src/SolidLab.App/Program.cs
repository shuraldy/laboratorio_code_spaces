using SolidLab.App;

var formatters = new IReportFormatter[]
{
    new PdfFormatter(),
    new JsonFormatter()
};

var processor = new ReportProcessor(new FileStorage(), formatters);
processor.Process("Resumen de Ventas Q1", "PDF", "reporte.txt");