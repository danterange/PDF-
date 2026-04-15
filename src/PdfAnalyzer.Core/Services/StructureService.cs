using PdfAnalyzer.Core.Models;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Tokens;

namespace PdfAnalyzer.Core.Services;

public class StructureService : IStructureService
{
    public PdfObjectNode BuildObjectTree(PdfDocumentModel document)
    {
        if (document.PdfPigDocument == null)
            throw new ObjectDisposedException(nameof(PdfDocumentModel));

        var catalog = document.PdfPigDocument.Structure.Catalog;
        var catalogDict = catalog.CatalogDictionary;

        return new PdfObjectNode
        {
            Label = "Catalog",
            ObjectType = "Dictionary",
            Children = BuildDictionaryChildren(catalogDict, document.PdfPigDocument, 0),
        };
    }

    public PdfObjectNode BuildPageTree(PdfDocumentModel document)
    {
        if (document.PdfPigDocument == null)
            throw new ObjectDisposedException(nameof(PdfDocumentModel));

        var pages = new List<PdfObjectNode>();
        for (int i = 1; i <= document.PageCount; i++)
        {
            try
            {
                var page = document.PdfPigDocument.GetPage(i);
                var pageDict = page.Dictionary;
                pages.Add(new PdfObjectNode
                {
                    Label = $"Page {i}",
                    ObjectType = "Dictionary",
                    Children = BuildDictionaryChildren(pageDict, document.PdfPigDocument, 0),
                });
            }
            catch
            {
                pages.Add(new PdfObjectNode
                {
                    Label = $"Page {i} (Error)",
                    ObjectType = "Error",
                    Value = "Failed to load page",
                });
            }
        }

        return new PdfObjectNode
        {
            Label = "Pages",
            ObjectType = "PageTree",
            Children = pages,
        };
    }

    public IReadOnlyList<CrossReferenceEntry> GetCrossReferenceTable(PdfDocumentModel document)
    {
        if (document.PdfPigDocument == null)
            throw new ObjectDisposedException(nameof(PdfDocumentModel));

        var entries = new List<CrossReferenceEntry>();
        var xref = document.PdfPigDocument.Structure.CrossReferenceTable;

        foreach (var offset in xref.ObjectOffsets)
        {
            entries.Add(new CrossReferenceEntry
            {
                ObjectNumber = offset.Key.ObjectNumber,
                Generation = offset.Key.Generation,
                ByteOffset = offset.Value,
                Type = "n", // in-use
            });
        }

        return entries.OrderBy(e => e.ObjectNumber).ToList();
    }

    private List<PdfObjectNode> BuildDictionaryChildren(DictionaryToken dict, PdfDocument document, int depth)
    {
        if (depth > 5) // Prevent infinite recursion
            return [new PdfObjectNode { Label = "...", ObjectType = "Truncated", Value = "Max depth reached" }];

        var children = new List<PdfObjectNode>();
        foreach (var kvp in dict.Data)
        {
            children.Add(new PdfObjectNode
            {
                Label = $"/{kvp.Key}",
                ObjectType = GetTokenType(kvp.Value),
                Value = FormatTokenValue(kvp.Value),
                Children = GetTokenChildren(kvp.Value, document, depth + 1),
            });
        }
        return children;
    }

    private List<PdfObjectNode> GetTokenChildren(IToken token, PdfDocument document, int depth)
    {
        if (depth > 5) return [];

        return token switch
        {
            DictionaryToken dict => BuildDictionaryChildren(dict, document, depth),
            ArrayToken arr => arr.Data.Select((t, i) => new PdfObjectNode
            {
                Label = $"[{i}]",
                ObjectType = GetTokenType(t),
                Value = FormatTokenValue(t),
                Children = GetTokenChildren(t, document, depth + 1),
            }).ToList(),
            StreamToken stream => BuildDictionaryChildren(stream.StreamDictionary, document, depth),
            IndirectReferenceToken indirect => TryResolveReference(indirect, document, depth),
            _ => [],
        };
    }

    private List<PdfObjectNode> TryResolveReference(IndirectReferenceToken indirect, PdfDocument document, int depth)
    {
        if (depth > 4) return [];

        try
        {
            var obj = document.Structure.GetObject(indirect.Data);
            if (obj?.Data != null)
            {
                return
                [
                    new PdfObjectNode
                    {
                        Label = $"-> {indirect.Data}",
                        ObjectType = GetTokenType(obj.Data),
                        Value = FormatTokenValue(obj.Data),
                        Children = GetTokenChildren(obj.Data, document, depth + 1),
                    }
                ];
            }
        }
        catch { }

        return [];
    }

    private static string GetTokenType(IToken token) => token switch
    {
        DictionaryToken => "Dictionary",
        ArrayToken => "Array",
        StreamToken => "Stream",
        NameToken => "Name",
        NumericToken => "Number",
        StringToken => "String",
        BooleanToken => "Boolean",
        IndirectReferenceToken => "Reference",
        NullToken => "Null",
        _ => token.GetType().Name,
    };

    private static string FormatTokenValue(IToken token) => token switch
    {
        NameToken name => $"/{name.Data}",
        NumericToken num => num.Data.ToString("G"),
        StringToken str => $"({str.Data})",
        BooleanToken b => b.Data.ToString().ToLower(),
        IndirectReferenceToken ind => $"{ind.Data.ObjectNumber} {ind.Data.Generation} R",
        NullToken => "null",
        DictionaryToken dict => $"<< {dict.Data.Count} entries >>",
        ArrayToken arr => $"[ {arr.Data.Count} items ]",
        StreamToken stream => $"stream ({stream.StreamDictionary.Data.Count} dict entries)",
        _ => token.ToString() ?? string.Empty,
    };
}
