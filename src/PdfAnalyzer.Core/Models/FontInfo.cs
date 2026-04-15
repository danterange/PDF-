namespace PdfAnalyzer.Core.Models;

public record FontInfo
{
    public string Name { get; init; } = string.Empty;
    public string BaseFont { get; init; } = string.Empty;
    public string Subtype { get; init; } = string.Empty;
    public string Encoding { get; init; } = string.Empty;
    public bool IsEmbedded { get; init; }
    public bool HasToUnicode { get; init; }
}
