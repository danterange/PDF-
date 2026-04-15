using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Tokens;

namespace PdfAnalyzer.Core.Services;

public class PdfContentStreamWriter : IPdfContentStreamWriter
{
    public string CreateModifiedPdf(string originalPdfPath, int pageNumber, string newContentStreamText)
    {
        var tempPath = Path.Combine(Path.GetTempPath(),
            $"PdfAnalyzer_modified_{Path.GetFileNameWithoutExtension(originalPdfPath)}_p{pageNumber}_{DateTime.Now:HHmmss}.pdf");

        BuildWithIncrementalUpdate(originalPdfPath, pageNumber, newContentStreamText, tempPath);
        return tempPath;
    }

    /// <summary>
    /// PDF incremental update:
    /// 1. Copy original file bytes
    /// 2. Append a replacement content stream object (same obj number)
    /// 3. Append new xref section + trailer with /Prev pointing to original xref
    /// Result: PDF readers see the updated content stream for that page.
    /// </summary>
    private static void BuildWithIncrementalUpdate(
        string originalPdfPath, int pageNumber, string newContentStreamText, string outputPath)
    {
        var originalBytes = File.ReadAllBytes(originalPdfPath);

        long contentsObjectNumber;
        int contentsGeneration = 0;
        long maxObjNum;
        string catalogRef;
        long prevXrefOffset;

        using (var originalDoc = PdfDocument.Open(originalPdfPath))
        {
            var page = originalDoc.GetPage(pageNumber);
            var pageDict = page.Dictionary;

            // Find /Contents indirect reference
            contentsObjectNumber = FindContentsObjectNumber(pageDict);
            if (contentsObjectNumber < 0)
                throw new InvalidOperationException($"Cannot find /Contents reference for page {pageNumber}");

            maxObjNum = originalDoc.Structure.CrossReferenceTable.ObjectOffsets.Keys
                .Max(k => k.ObjectNumber);
            catalogRef = FindCatalogReference(originalDoc);
        }

        prevXrefOffset = FindStartxrefOffset(originalBytes);

        // Encode the new content stream
        var contentBytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(newContentStreamText);

        // Copy original + append incremental update
        File.Copy(originalPdfPath, outputPath, overwrite: true);

        using var fs = new FileStream(outputPath, FileMode.Append, FileAccess.Write);

        // Write the replacement stream object
        var newObjOffset = fs.Position;
        WriteAscii(fs, $"\n{contentsObjectNumber} {contentsGeneration} obj\n");
        WriteAscii(fs, $"<< /Length {contentBytes.Length} >>\n");
        WriteAscii(fs, "stream\n");
        fs.Write(contentBytes);
        WriteAscii(fs, "\nendstream\n");
        WriteAscii(fs, "endobj\n");

        // Write new xref section (only the one replaced object)
        var xrefOffset = fs.Position;
        WriteAscii(fs, "xref\n");
        WriteAscii(fs, $"{contentsObjectNumber} 1\n");
        // PDF xref entry: 10-digit offset, 5-digit gen, 'n', CR+LF (exactly 20 bytes)
        WriteAscii(fs, $"{newObjOffset:D10} {contentsGeneration:D5} n \n");

        // Write trailer
        WriteAscii(fs, "trailer\n");
        WriteAscii(fs, $"<< /Size {maxObjNum + 1} /Root {catalogRef} /Prev {prevXrefOffset} >>\n");
        WriteAscii(fs, "startxref\n");
        WriteAscii(fs, $"{xrefOffset}\n");
        WriteAscii(fs, "%%EOF\n");
    }

    private static long FindContentsObjectNumber(DictionaryToken pageDict)
    {
        var contentsName = NameToken.Create("Contents");
        if (!pageDict.TryGet(contentsName, out var contentsToken))
            return -1;

        if (contentsToken is IndirectReferenceToken indRef)
            return indRef.Data.ObjectNumber;

        if (contentsToken is ArrayToken arr && arr.Data.Count > 0 &&
            arr.Data[0] is IndirectReferenceToken firstRef)
            return firstRef.Data.ObjectNumber;

        return -1;
    }

    private static string FindCatalogReference(PdfDocument doc)
    {
        foreach (var offset in doc.Structure.CrossReferenceTable.ObjectOffsets)
        {
            try
            {
                var obj = doc.Structure.GetObject(offset.Key);
                if (obj?.Data is DictionaryToken dict &&
                    dict.TryGet(NameToken.Create("Type"), out var typeToken) &&
                    typeToken is NameToken name && name.Data == "Catalog")
                {
                    return $"{offset.Key.ObjectNumber} {offset.Key.Generation} R";
                }
            }
            catch { }
        }
        return "1 0 R";
    }

    private static long FindStartxrefOffset(byte[] pdfBytes)
    {
        // Scan last 1KB for "startxref"
        int scanLen = Math.Min(1024, pdfBytes.Length);
        var tail = Encoding.ASCII.GetString(pdfBytes, pdfBytes.Length - scanLen, scanLen);
        var idx = tail.LastIndexOf("startxref", StringComparison.Ordinal);
        if (idx < 0) return 0;

        var after = tail[(idx + "startxref".Length)..].Trim();
        var endIdx = after.IndexOfAny(['\r', '\n', '%']);
        var numStr = endIdx > 0 ? after[..endIdx].Trim() : after.Trim();
        return long.TryParse(numStr, out var offset) ? offset : 0;
    }

    private static void WriteAscii(Stream stream, string text)
    {
        var bytes = Encoding.ASCII.GetBytes(text);
        stream.Write(bytes);
    }
}
