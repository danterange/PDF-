namespace PdfAnalyzer.Core.Models;

public class ImageInfo
{
    public string Name { get; init; } = string.Empty;
    public int Width { get; init; }
    public int Height { get; init; }
    public string ColorSpace { get; init; } = string.Empty;
    public int BitsPerComponent { get; init; }
    public string Filter { get; init; } = string.Empty;
    public long DataLength { get; init; }
    public byte[]? RawData { get; init; }
}
