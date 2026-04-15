namespace PdfAnalyzer.Core.Models;

public class XObjectInfo
{
    public string Name { get; init; } = string.Empty;
    public string Subtype { get; init; } = string.Empty;
    public double Width { get; init; }
    public double Height { get; init; }
    public IReadOnlyDictionary<string, string> Properties { get; init; } = new Dictionary<string, string>();
}
