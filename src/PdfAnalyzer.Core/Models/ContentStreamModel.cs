namespace PdfAnalyzer.Core.Models;

public record ContentStreamModel
{
    public int PageNumber { get; init; }
    public IReadOnlyList<ContentOperator> Operators { get; init; } = [];
    public string RawText { get; init; } = string.Empty;
}
