using PdfAnalyzer.Core.Models;
using UglyToad.PdfPig.Graphics.Operations;

namespace PdfAnalyzer.Core.Services;

public interface IContentStreamParser
{
    ContentStreamModel Parse(IReadOnlyList<IGraphicsStateOperation> operations, int pageNumber);
    string SerializeToText(ContentStreamModel model);
}
