namespace PdfAnalyzer.Core.Models;

public class SearchResult
{
    public int PageNumber { get; init; }
    public string MatchedText { get; init; } = string.Empty;
    public string ContextBefore { get; init; } = string.Empty;
    public string ContextAfter { get; init; } = string.Empty;
    public double X { get; init; }
    public double Y { get; init; }
    public double Width { get; init; }
    public double Height { get; init; }
    public int ContentStreamOperatorIndex { get; init; } = -1;
    public int ContentStreamLineNumber { get; init; } = -1;
}

public class SearchOptions
{
    public bool CaseSensitive { get; init; }
    public bool WholeWord { get; init; }
    public bool UseRegex { get; init; }
}
