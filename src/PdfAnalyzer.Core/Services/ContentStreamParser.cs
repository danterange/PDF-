using System.Text;
using PdfAnalyzer.Core.Helpers;
using PdfAnalyzer.Core.Models;
using UglyToad.PdfPig.Graphics.Operations;
using UglyToad.PdfPig.Graphics.Operations.General;
using UglyToad.PdfPig.Graphics.Operations.InlineImages;
using UglyToad.PdfPig.Graphics.Operations.MarkedContent;
using UglyToad.PdfPig.Graphics.Operations.PathConstruction;
using UglyToad.PdfPig.Graphics.Operations.PathPainting;
using UglyToad.PdfPig.Graphics.Operations.SpecialGraphicsState;
using UglyToad.PdfPig.Graphics.Operations.TextObjects;
using UglyToad.PdfPig.Graphics.Operations.TextPositioning;
using UglyToad.PdfPig.Graphics.Operations.TextShowing;
using UglyToad.PdfPig.Graphics.Operations.TextState;
using UglyToad.PdfPig.Tokens;

namespace PdfAnalyzer.Core.Services;

public class ContentStreamParser : IContentStreamParser
{
    public ContentStreamModel Parse(IReadOnlyList<IGraphicsStateOperation> operations, int pageNumber)
    {
        var operators = new List<ContentOperator>(operations.Count);

        for (int i = 0; i < operations.Count; i++)
        {
            var op = operations[i];
            var operatorName = op.Operator ?? "?";
            var info = OperatorDefinitions.GetInfo(operatorName);

            List<string> operands;
            try
            {
                operands = ExtractOperands(op);
            }
            catch
            {
                operands = [];
            }

            var rawLine = FormatOperatorLine(operatorName, operands);

            operators.Add(new ContentOperator
            {
                Index = i,
                OperatorName = operatorName,
                Description = info.DescriptionZh,
                Category = info.Category,
                Operands = operands,
                RawLine = rawLine,
                LineNumber = i + 1
            });
        }

        var model = new ContentStreamModel
        {
            PageNumber = pageNumber,
            Operators = operators,
        };

        return model with { RawText = SerializeToText(model) };
    }

    public string SerializeToText(ContentStreamModel model)
    {
        var sb = new StringBuilder();
        foreach (var op in model.Operators)
        {
            sb.AppendLine(op.RawLine);
        }
        return sb.ToString();
    }

    private static List<string> ExtractOperands(IGraphicsStateOperation op)
    {
        return op switch
        {
            // Text State
            SetFontAndSize font => [font.Font?.Data ?? "?", font.Size.ToString("G")],
            SetCharacterSpacing cs => [cs.Spacing.ToString("G")],
            SetWordSpacing ws => [ws.Spacing.ToString("G")],
            SetHorizontalScaling hs => [hs.Scale.ToString("G")],
            SetTextLeading tl => [tl.Leading.ToString("G")],
            SetTextRenderingMode tr => [tr.Mode.ToString()],
            SetTextRise ts => [ts.Rise.ToString("G")],

            // Text Positioning
            MoveToNextLineWithOffset td => [td.Tx.ToString("G"), td.Ty.ToString("G")],
            MoveToNextLineWithOffsetSetLeading td2 => [td2.Tx.ToString("G"), td2.Ty.ToString("G")],
            SetTextMatrix tm when tm.Value != null => FormatMatrix(tm.Value),

            // Text Showing
            ShowText tj => [EscapeString(tj.Text ?? "")],
            ShowTextsWithPositioning tj2 when tj2.Array != null => ExtractTJOperands(tj2),

            // Graphics State
            SetLineWidth lw => [lw.Width.ToString("G")],
            SetLineCap lc => [lc.Cap.ToString()],
            SetLineJoin lj => [lj.Join.ToString()],
            ModifyCurrentTransformationMatrix ctm when ctm.Value != null => FormatMatrix(ctm.Value),
            SetGraphicsStateParametersFromDictionary gs => [gs.Name?.Data ?? "?"],

            // Path Construction
            BeginNewSubpath m => [m.X.ToString("G"), m.Y.ToString("G")],
            AppendStraightLineSegment l => [l.X.ToString("G"), l.Y.ToString("G")],
            AppendDualControlPointBezierCurve c => [c.X1.ToString("G"), c.Y1.ToString("G"),
                c.X2.ToString("G"), c.Y2.ToString("G"), c.X3.ToString("G"), c.Y3.ToString("G")],
            AppendRectangle re => [re.LowerLeftX.ToString("G"), re.LowerLeftY.ToString("G"),
                re.Width.ToString("G"), re.Height.ToString("G")],

            // Color
            SetNonStrokeColorDeviceRgb rgb => [rgb.R.ToString("G"), rgb.G.ToString("G"), rgb.B.ToString("G")],
            SetStrokeColorDeviceRgb srgb => [srgb.R.ToString("G"), srgb.G.ToString("G"), srgb.B.ToString("G")],
            SetNonStrokeColorDeviceGray gray => [gray.Gray.ToString("G")],
            SetStrokeColorDeviceGray sgray => [sgray.Gray.ToString("G")],
            SetNonStrokeColorDeviceCmyk cmyk => [cmyk.C.ToString("G"), cmyk.M.ToString("G"),
                cmyk.Y.ToString("G"), cmyk.K.ToString("G")],
            SetStrokeColorDeviceCmyk scmyk => [scmyk.C.ToString("G"), scmyk.M.ToString("G"),
                scmyk.Y.ToString("G"), scmyk.K.ToString("G")],

            // XObject
            InvokeNamedXObject doOp => [doOp.Name?.Data ?? "?"],

            // Marked Content
            BeginMarkedContentWithProperties bdc => [bdc.Name?.Data ?? "?"],
            BeginMarkedContent bmc => [bmc.Name?.Data ?? "?"],

            _ => []
        };
    }

    private static List<string> FormatMatrix(decimal[] values)
    {
        if (values == null || values.Length == 0) return [];
        if (values.Length >= 6)
            return [values[0].ToString("G"), values[1].ToString("G"),
                    values[2].ToString("G"), values[3].ToString("G"),
                    values[4].ToString("G"), values[5].ToString("G")];
        return values.Select(v => v.ToString("G")).ToList();
    }

    private static List<string> ExtractTJOperands(ShowTextsWithPositioning tj)
    {
        var sb = new StringBuilder("[");
        foreach (var item in tj.Array)
        {
            if (item is StringToken str)
                sb.Append($"({str.Data ?? ""})");
            else if (item is NumericToken num)
                sb.Append(num.Data.ToString("G"));
            else if (item is HexToken hex)
                sb.Append($"<{hex.Data ?? ""}>");
            sb.Append(' ');
        }
        sb.Append(']');
        return [sb.ToString()];
    }

    private static string EscapeString(string text)
    {
        if (string.IsNullOrEmpty(text)) return "()";
        return $"({text.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)")})";
    }

    private static string FormatOperatorLine(string operatorName, List<string> operands)
    {
        if (operands.Count == 0)
            return operatorName;
        return $"{string.Join(" ", operands)} {operatorName}";
    }
}
