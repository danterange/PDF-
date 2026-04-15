using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.Core.Services;

public interface IPdfParsingService
{
    PdfDocumentModel OpenDocument(string filePath);
    PdfPageModel LoadPage(PdfDocumentModel document, int pageNumber);
    void CloseDocument(PdfDocumentModel document);
}
