using PdfAnalyzer.Core.Models;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Tokens;

namespace PdfAnalyzer.Core.Services;

public class PdfParsingService : IPdfParsingService
{
    private static readonly NameToken ResourcesName = NameToken.Create("Resources");
    private static readonly NameToken FontName = NameToken.Create("Font");
    private static readonly NameToken XObjectName = NameToken.Create("XObject");
    private static readonly NameToken ExtGStateName = NameToken.Create("ExtGState");
    private static readonly NameToken ColorSpaceName = NameToken.Create("ColorSpace");
    private static readonly NameToken PatternName = NameToken.Create("Pattern");
    private static readonly NameToken ShadingName = NameToken.Create("Shading");
    private static readonly NameToken BaseFontName = NameToken.Create("BaseFont");
    private static readonly NameToken SubtypeName = NameToken.Create("Subtype");
    private static readonly NameToken EncodingName = NameToken.Create("Encoding");
    private static readonly NameToken ToUnicodeName = NameToken.Create("ToUnicode");
    private static readonly NameToken WidthName = NameToken.Create("Width");
    private static readonly NameToken HeightName = NameToken.Create("Height");
    private static readonly NameToken BitsPerComponentName = NameToken.Create("BitsPerComponent");
    private static readonly NameToken FilterName = NameToken.Create("Filter");

    private readonly IContentStreamParser _contentStreamParser;

    public PdfParsingService(IContentStreamParser contentStreamParser)
    {
        _contentStreamParser = contentStreamParser;
    }

    public PdfDocumentModel OpenDocument(string filePath)
    {
        var pdfDoc = PdfDocument.Open(filePath);
        var info = pdfDoc.Information;

        return new PdfDocumentModel
        {
            FilePath = filePath,
            PageCount = pdfDoc.NumberOfPages,
            Title = info.Title ?? string.Empty,
            Author = info.Author ?? string.Empty,
            Creator = info.Creator ?? string.Empty,
            Producer = info.Producer ?? string.Empty,
            PdfVersion = pdfDoc.Version.ToString(),
            PdfPigDocument = pdfDoc,
        };
    }

    public PdfPageModel LoadPage(PdfDocumentModel document, int pageNumber)
    {
        if (document.PdfPigDocument == null)
            throw new ObjectDisposedException(nameof(PdfDocumentModel));

        var page = document.PdfPigDocument.GetPage(pageNumber);
        var operations = page.Operations ?? (IReadOnlyList<UglyToad.PdfPig.Graphics.Operations.IGraphicsStateOperation>)[];
        var contentStream = _contentStreamParser.Parse(operations, pageNumber);

        PageResources resources;
        try { resources = ExtractResources(page); }
        catch { resources = new PageResources(); }

        IReadOnlyList<OcgLayerInfo> ocgs;
        try { ocgs = ExtractOcgLayers(page); }
        catch { ocgs = []; }

        return new PdfPageModel
        {
            PageNumber = pageNumber,
            Width = page.Width,
            Height = page.Height,
            Text = page.Text ?? string.Empty,
            ContentStream = contentStream,
            Resources = resources,
            OptionalContentGroups = ocgs,
        };
    }

    public void CloseDocument(PdfDocumentModel document)
    {
        document.Dispose();
    }

    private PageResources ExtractResources(Page page)
    {
        var fonts = new List<FontInfo>();
        var images = new List<ImageInfo>();
        var formXObjects = new List<XObjectInfo>();
        var extGState = new Dictionary<string, string>();
        var colorSpaces = new Dictionary<string, string>();
        var patterns = new Dictionary<string, string>();
        var shadings = new Dictionary<string, string>();

        var pageDict = page.Dictionary;

        if (pageDict.TryGet(ResourcesName, out var resourcesToken))
        {
            var resourcesDict = resourcesToken as DictionaryToken;

            if (resourcesDict != null)
            {
                ExtractFonts(resourcesDict, fonts);
                ExtractXObjects(resourcesDict, images, formXObjects);
                ExtractDictionaryEntries(resourcesDict, ExtGStateName, extGState);
                ExtractDictionaryEntries(resourcesDict, ColorSpaceName, colorSpaces);
                ExtractDictionaryEntries(resourcesDict, PatternName, patterns);
                ExtractDictionaryEntries(resourcesDict, ShadingName, shadings);
            }
        }

        // Also extract images via PdfPig's built-in method
        try
        {
            foreach (var img in page.GetImages())
            {
                if (!images.Any(i => i.Width == img.WidthInSamples && i.Height == img.HeightInSamples))
                {
                    images.Add(new ImageInfo
                    {
                        Name = "Image",
                        Width = img.WidthInSamples,
                        Height = img.HeightInSamples,
                        BitsPerComponent = img.BitsPerComponent,
                        ColorSpace = img.ColorSpaceDetails?.Type.ToString() ?? "Unknown",
                        DataLength = img.RawBytes.Count,
                    });
                }
            }
        }
        catch
        {
            // Image extraction may fail for some PDFs
        }

        return new PageResources
        {
            Fonts = fonts,
            Images = images,
            FormXObjects = formXObjects,
            ExtGState = extGState,
            ColorSpaces = colorSpaces,
            Patterns = patterns,
            Shadings = shadings,
        };
    }

    private void ExtractFonts(DictionaryToken resourcesDict, List<FontInfo> fonts)
    {
        if (!resourcesDict.TryGet(FontName, out var fontToken))
            return;

        if (fontToken is DictionaryToken fontDict)
        {
            foreach (var kvp in fontDict.Data)
            {
                var name = $"/{kvp.Key}";
                var baseFont = string.Empty;
                var subtype = string.Empty;
                var encoding = string.Empty;
                var hasToUnicode = false;

                if (kvp.Value is DictionaryToken fd)
                {
                    baseFont = TryGetNameValue(fd, BaseFontName);
                    subtype = TryGetNameValue(fd, SubtypeName);
                    encoding = TryGetNameValue(fd, EncodingName);
                    hasToUnicode = fd.ContainsKey(ToUnicodeName);
                }

                fonts.Add(new FontInfo
                {
                    Name = name,
                    BaseFont = baseFont,
                    Subtype = subtype,
                    Encoding = encoding,
                    HasToUnicode = hasToUnicode,
                });
            }
        }
    }

    private static void ExtractXObjects(DictionaryToken resourcesDict, List<ImageInfo> images, List<XObjectInfo> formXObjects)
    {
        if (!resourcesDict.TryGet(XObjectName, out var xObjToken))
            return;

        if (xObjToken is DictionaryToken xObjDict)
        {
            foreach (var kvp in xObjDict.Data)
            {
                var name = $"/{kvp.Key}";
                if (kvp.Value is DictionaryToken objDict)
                {
                    var subtype = TryGetNameValue(objDict, NameToken.Create("Subtype"));
                    if (subtype == "Image")
                    {
                        images.Add(new ImageInfo
                        {
                            Name = name,
                            Width = TryGetIntValue(objDict, NameToken.Create("Width")),
                            Height = TryGetIntValue(objDict, NameToken.Create("Height")),
                            BitsPerComponent = TryGetIntValue(objDict, NameToken.Create("BitsPerComponent")),
                            ColorSpace = TryGetNameValue(objDict, NameToken.Create("ColorSpace")),
                            Filter = TryGetNameValue(objDict, NameToken.Create("Filter")),
                        });
                    }
                    else if (subtype == "Form")
                    {
                        formXObjects.Add(new XObjectInfo
                        {
                            Name = name,
                            Subtype = subtype,
                        });
                    }
                }
            }
        }
    }

    private static void ExtractDictionaryEntries(DictionaryToken resourcesDict, NameToken key, Dictionary<string, string> target)
    {
        if (!resourcesDict.TryGet(key, out var token))
            return;

        if (token is DictionaryToken dict)
        {
            foreach (var kvp in dict.Data)
            {
                target[$"/{kvp.Key}"] = kvp.Value?.ToString() ?? "null";
            }
        }
    }

    private static IReadOnlyList<OcgLayerInfo> ExtractOcgLayers(Page page)
    {
        var layers = new List<OcgLayerInfo>();
        try
        {
            var markedContents = page.GetMarkedContents();
            foreach (var mc in markedContents)
            {
                if (mc.Tag == "OC" || mc.Tag == "OCG")
                {
                    layers.Add(new OcgLayerInfo
                    {
                        Name = mc.Tag,
                        IsVisible = true,
                        ElementCount = mc.Children?.Count ?? 0,
                    });
                }
            }
        }
        catch
        {
            // OCG extraction may fail
        }
        return layers;
    }

    private static string TryGetNameValue(DictionaryToken dict, NameToken key)
    {
        if (dict.TryGet(key, out var token) && token is NameToken name)
            return name.Data;
        return string.Empty;
    }

    private static int TryGetIntValue(DictionaryToken dict, NameToken key)
    {
        if (dict.TryGet(key, out var token) && token is NumericToken num)
            return num.Int;
        return 0;
    }
}
