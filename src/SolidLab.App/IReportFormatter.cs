namespace SolidLab.App;

public interface IReportFormatter
{
    string FormatType { get; }
    string Format(string content);
}
