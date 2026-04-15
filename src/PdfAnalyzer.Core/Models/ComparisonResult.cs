namespace PdfAnalyzer.Core.Models;

public class ComparisonResult
{
    public int PageNumberLeft { get; init; }
    public int PageNumberRight { get; init; }
    public IReadOnlyList<DiffLine> LeftLines { get; init; } = [];
    public IReadOnlyList<DiffLine> RightLines { get; init; } = [];
    public int AddedCount { get; init; }
    public int RemovedCount { get; init; }
    public int UnchangedCount { get; init; }
}

public class DiffLine
{
    public int LineNumber { get; init; }
    public string Text { get; init; } = string.Empty;
    public DiffChangeType ChangeType { get; init; }
}

public enum DiffChangeType
{
    Unchanged,
    Added,
    Removed,
    Modified,
    Imaginary
}
