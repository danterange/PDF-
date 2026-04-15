namespace PdfAnalyzer.Core.Models;

public class PdfPageModel
{
    public int PageNumber { get; init; }
    public double Width { get; init; }
    public double Height { get; init; }
    public string Text { get; init; } = string.Empty;
    public ContentStreamModel ContentStream { get; init; } = new();
    public PageResources Resources { get; init; } = new();
    public IReadOnlyList<OcgLayerInfo> OptionalContentGroups { get; init; } = [];
}
