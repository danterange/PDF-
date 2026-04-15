using DiffPlex;
using DiffPlex.DiffBuilder;
using DiffPlex.DiffBuilder.Model;
using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.Core.Services;

public class ContentStreamComparer : IContentStreamComparer
{
    private readonly IContentStreamParser _parser;

    public ContentStreamComparer(IContentStreamParser parser)
    {
        _parser = parser;
    }

    public ComparisonResult Compare(ContentStreamModel left, ContentStreamModel right)
    {
        var leftText = _parser.SerializeToText(left);
        var rightText = _parser.SerializeToText(right);

        var differ = new SideBySideDiffBuilder(new Differ());
        var diffModel = differ.BuildDiffModel(leftText, rightText);

        var leftLines = MapDiffLines(diffModel.OldText.Lines);
        var rightLines = MapDiffLines(diffModel.NewText.Lines);

        int added = rightLines.Count(l => l.ChangeType == DiffChangeType.Added);
        int removed = leftLines.Count(l => l.ChangeType == DiffChangeType.Removed);
        int unchanged = leftLines.Count(l => l.ChangeType == DiffChangeType.Unchanged);

        return new ComparisonResult
        {
            PageNumberLeft = left.PageNumber,
            PageNumberRight = right.PageNumber,
            LeftLines = leftLines,
            RightLines = rightLines,
            AddedCount = added,
            RemovedCount = removed,
            UnchangedCount = unchanged,
        };
    }

    private static List<DiffLine> MapDiffLines(List<DiffPiece> pieces)
    {
        var result = new List<DiffLine>(pieces.Count);
        for (int i = 0; i < pieces.Count; i++)
        {
            var piece = pieces[i];
            result.Add(new DiffLine
            {
                LineNumber = i + 1,
                Text = piece.Text ?? string.Empty,
                ChangeType = piece.Type switch
                {
                    ChangeType.Unchanged => DiffChangeType.Unchanged,
                    ChangeType.Inserted => DiffChangeType.Added,
                    ChangeType.Deleted => DiffChangeType.Removed,
                    ChangeType.Modified => DiffChangeType.Modified,
                    ChangeType.Imaginary => DiffChangeType.Imaginary,
                    _ => DiffChangeType.Unchanged,
                },
            });
        }
        return result;
    }
}
