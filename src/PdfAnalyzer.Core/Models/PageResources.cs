namespace PdfAnalyzer.Core.Models;

public class PageResources
{
    public IReadOnlyList<FontInfo> Fonts { get; init; } = [];
    public IReadOnlyList<ImageInfo> Images { get; init; } = [];
    public IReadOnlyList<XObjectInfo> FormXObjects { get; init; } = [];
    public IReadOnlyDictionary<string, string> ExtGState { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> ColorSpaces { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> Patterns { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> Shadings { get; init; } = new Dictionary<string, string>();
}
