using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.Core.Services;

public interface ISearchService
{
    IReadOnlyList<SearchResult> Search(PdfDocumentModel document, string query, SearchOptions options);
    IReadOnlyList<SearchResult> SearchPage(PdfPageModel page, string query, SearchOptions options);
}
