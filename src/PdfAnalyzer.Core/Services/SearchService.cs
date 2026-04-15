using System.Text.RegularExpressions;
using PdfAnalyzer.Core.Models;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Graphics.Operations;
using UglyToad.PdfPig.Graphics.Operations.TextShowing;

namespace PdfAnalyzer.Core.Services;

public class SearchService : ISearchService
{
    private readonly IPdfParsingService _parsingService;

    public SearchService(IPdfParsingService parsingService)
    {
        _parsingService = parsingService;
    }

    public IReadOnlyList<SearchResult> Search(PdfDocumentModel document, string query, SearchOptions options)
    {
        var results = new List<SearchResult>();
        for (int i = 1; i <= document.PageCount; i++)
        {
            var page = _parsingService.LoadPage(document, i);
            var pageResults = SearchPage(page, query, options);
            results.AddRange(pageResults);
        }
        return results;
    }

    public IReadOnlyList<SearchResult> SearchPage(PdfPageModel page, string query, SearchOptions options)
    {
        if (string.IsNullOrEmpty(query) || string.IsNullOrEmpty(page.Text))
            return [];

        var results = new List<SearchResult>();
        var text = page.Text;
        var comparison = options.CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

        IEnumerable<(int Index, int Length)> matches;
        if (options.UseRegex)
        {
            var regexOptions = options.CaseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
            matches = Regex.Matches(text, query, regexOptions)
                .Select(m => (m.Index, m.Length));
        }
        else
        {
            matches = FindAllOccurrences(text, query, comparison);
        }

        foreach (var (index, length) in matches)
        {
            var matchedText = text.Substring(index, length);

            if (options.WholeWord && !IsWholeWord(text, index, length))
                continue;

            var contextStart = Math.Max(0, index - 20);
            var contextEnd = Math.Min(text.Length, index + length + 20);
            var contextBefore = text[contextStart..index];
            var contextAfter = text[(index + length)..contextEnd];

            // Find corresponding content stream operator
            var operatorIndex = FindOperatorForTextPosition(page.ContentStream, matchedText);

            results.Add(new SearchResult
            {
                PageNumber = page.PageNumber,
                MatchedText = matchedText,
                ContextBefore = contextBefore,
                ContextAfter = contextAfter,
                ContentStreamOperatorIndex = operatorIndex,
                ContentStreamLineNumber = operatorIndex >= 0 ? operatorIndex + 1 : -1,
            });
        }

        return results;
    }

    private static IEnumerable<(int Index, int Length)> FindAllOccurrences(string text, string query, StringComparison comparison)
    {
        int pos = 0;
        while (pos < text.Length)
        {
            int index = text.IndexOf(query, pos, comparison);
            if (index < 0) break;
            yield return (index, query.Length);
            pos = index + 1;
        }
    }

    private static bool IsWholeWord(string text, int index, int length)
    {
        if (index > 0 && char.IsLetterOrDigit(text[index - 1]))
            return false;
        var end = index + length;
        if (end < text.Length && char.IsLetterOrDigit(text[end]))
            return false;
        return true;
    }

    private static int FindOperatorForTextPosition(ContentStreamModel stream, string matchedText)
    {
        for (int i = 0; i < stream.Operators.Count; i++)
        {
            var op = stream.Operators[i];
            if (op.Category == OperatorCategory.TextShowing)
            {
                if (op.Operands.Any(o => o.Contains(matchedText, StringComparison.OrdinalIgnoreCase)))
                    return i;
            }
        }
        return -1;
    }
}
