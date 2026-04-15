namespace PdfAnalyzer.Core.Services;

public interface IPdfContentStreamWriter
{
    /// <summary>
    /// Create a modified PDF by replacing the content stream of a specific page.
    /// Returns the path to the temporary PDF file.
    /// </summary>
    string CreateModifiedPdf(string originalPdfPath, int pageNumber, string newContentStreamText);
}
