using System.Text;
using System.Text.RegularExpressions;
using PdfAnalyzer.Core.Models;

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

        // Build text-to-operator index: accumulate text from each Tj/TJ operator
        var textOperatorMap = BuildTextOperatorMap(page.ContentStream);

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

            var contextStart = Math.Max(0, index - 30);
            var contextEnd = Math.Min(text.Length, index + length + 30);
            var contextBefore = text[contextStart..index];
            var contextAfter = text[(index + length)..contextEnd];

            // Find corresponding content stream operator by character offset
            var operatorIndex = FindOperatorByCharOffset(textOperatorMap, index);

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

    /// <summary>
    /// Build a map of (charStartOffset, charEndOffset, operatorIndex) by walking
    /// all TextShowing operators and accumulating their text content in order.
    /// This lets us map any character position in page.Text to its source operator.
    /// </summary>
    private static List<(int Start, int End, int OperatorIndex)> BuildTextOperatorMap(ContentStreamModel stream)
    {
        var map = new List<(int Start, int End, int OperatorIndex)>();
        var sb = new StringBuilder();

        foreach (var op in stream.Operators)
        {
            if (op.Category != OperatorCategory.TextShowing) continue;

            var startPos = sb.Length;

            // Extract raw text from the operand (strip PDF string delimiters)
            foreach (var operand in op.Operands)
            {
                var text = StripPdfStringDelimiters(operand);
                if (!string.IsNullOrEmpty(text))
                    sb.Append(text);
            }

            var endPos = sb.Length;
            if (endPos > startPos)
            {
                map.Add((startPos, endPos, op.Index));
            }
        }

        return map;
    }

    private static string StripPdfStringDelimiters(string operand)
    {
        if (string.IsNullOrEmpty(operand)) return string.Empty;

        // Handle (...) string
        if (operand.StartsWith('(') && operand.EndsWith(')'))
        {
            var inner = operand[1..^1];
            // Unescape PDF string
            return inner.Replace("\\(", "(").Replace("\\)", ")").Replace("\\\\", "\\");
        }

        // Handle TJ array like [(text) 10 (more)]
        if (operand.StartsWith('['))
        {
            var sb = new StringBuilder();
            int i = 0;
            while (i < operand.Length)
            {
                if (operand[i] == '(')
                {
                    int end = FindClosingParen(operand, i);
                    if (end > i)
                    {
                        var inner = operand[(i + 1)..end];
                        sb.Append(inner.Replace("\\(", "(").Replace("\\)", ")").Replace("\\\\", "\\"));
                        i = end + 1;
                        continue;
                    }
                }
                i++;
            }
            return sb.ToString();
        }

        return string.Empty;
    }

    private static int FindClosingParen(string s, int openPos)
    {
        int depth = 0;
        for (int i = openPos; i < s.Length; i++)
        {
            if (s[i] == '(' && (i == 0 || s[i - 1] != '\\')) depth++;
            else if (s[i] == ')' && (i == 0 || s[i - 1] != '\\'))
            {
                depth--;
                if (depth == 0) return i;
            }
        }
        return s.Length - 1;
    }

    private static int FindOperatorByCharOffset(List<(int Start, int End, int OperatorIndex)> map, int charOffset)
    {
        // Page.Text may include spaces/newlines not present in stream text,
        // so do best-effort: find operator whose accumulated text range covers charOffset,
        // or fall back to proportional mapping.
        foreach (var (start, end, opIdx) in map)
        {
            if (charOffset >= start && charOffset < end)
                return opIdx;
        }

        // Fallback: proportional mapping based on position ratio
        if (map.Count > 0)
        {
            int totalChars = map[^1].End;
            if (totalChars > 0)
            {
                double ratio = (double)charOffset / totalChars;
                int idx = Math.Clamp((int)(ratio * map.Count), 0, map.Count - 1);
                return map[idx].OperatorIndex;
            }
        }

        return -1;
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
}
