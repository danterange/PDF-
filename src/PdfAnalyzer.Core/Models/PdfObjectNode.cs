namespace PdfAnalyzer.Core.Models;

public class PdfObjectNode
{
    public string Label { get; init; } = string.Empty;
    public string ObjectType { get; init; } = string.Empty;
    public string? Reference { get; init; }
    public string Value { get; init; } = string.Empty;
    public IReadOnlyList<PdfObjectNode> Children { get; init; } = [];
    public bool IsExpandable => Children.Count > 0;
    public byte[]? StreamData { get; init; }
}
