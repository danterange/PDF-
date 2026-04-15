namespace PdfAnalyzer.Core.Models;

public class ContentOperator
{
    public int Index { get; init; }
    public string OperatorName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public OperatorCategory Category { get; init; }
    public IReadOnlyList<string> Operands { get; init; } = [];
    public string RawLine { get; init; } = string.Empty;
    public int LineNumber { get; init; }

    public override string ToString() => RawLine;
}
