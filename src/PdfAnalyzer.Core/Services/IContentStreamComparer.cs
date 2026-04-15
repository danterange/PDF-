using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.Core.Services;

public interface IContentStreamComparer
{
    ComparisonResult Compare(ContentStreamModel left, ContentStreamModel right);
}
