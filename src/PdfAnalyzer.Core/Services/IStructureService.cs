using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.Core.Services;

public interface IStructureService
{
    PdfObjectNode BuildObjectTree(PdfDocumentModel document);
    PdfObjectNode BuildPageTree(PdfDocumentModel document);
    IReadOnlyList<CrossReferenceEntry> GetCrossReferenceTable(PdfDocumentModel document);
}

public class CrossReferenceEntry
{
    public long ObjectNumber { get; init; }
    public int Generation { get; init; }
    public long ByteOffset { get; init; }
    public string Type { get; init; } = string.Empty;
}
