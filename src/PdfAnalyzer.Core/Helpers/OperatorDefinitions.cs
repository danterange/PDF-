using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.Core.Helpers;

public static class OperatorDefinitions
{
    public record OperatorInfo(OperatorCategory Category, string DescriptionEn, string DescriptionZh);

    private static readonly Dictionary<string, OperatorInfo> Definitions = new()
    {
        // Text State
        ["Tc"] = new(OperatorCategory.TextState, "Set character spacing", "设置字符间距"),
        ["Tw"] = new(OperatorCategory.TextState, "Set word spacing", "设置词间距"),
        ["Tz"] = new(OperatorCategory.TextState, "Set horizontal scaling", "设置水平缩放"),
        ["TL"] = new(OperatorCategory.TextState, "Set text leading", "设置文本行距"),
        ["Tf"] = new(OperatorCategory.TextState, "Set font and size", "设置字体和大小"),
        ["Tr"] = new(OperatorCategory.TextState, "Set text rendering mode", "设置文本渲染模式"),
        ["Ts"] = new(OperatorCategory.TextState, "Set text rise", "设置文本上升量"),

        // Text Positioning
        ["Td"] = new(OperatorCategory.TextPositioning, "Move text position", "移动文本位置"),
        ["TD"] = new(OperatorCategory.TextPositioning, "Move text position and set leading", "移动文本位置并设置行距"),
        ["Tm"] = new(OperatorCategory.TextPositioning, "Set text matrix", "设置文本矩阵"),
        ["T*"] = new(OperatorCategory.TextPositioning, "Move to start of next line", "移动到下一行起始位置"),

        // Text Showing
        ["Tj"] = new(OperatorCategory.TextShowing, "Show text", "显示文本"),
        ["TJ"] = new(OperatorCategory.TextShowing, "Show text with positioning", "显示带定位的文本"),
        ["'"] = new(OperatorCategory.TextShowing, "Move to next line and show text", "移到下一行并显示文本"),
        ["\""] = new(OperatorCategory.TextShowing, "Set spacing, move to next line and show text", "设置间距、移到下一行并显示文本"),

        // Text Object
        ["BT"] = new(OperatorCategory.TextObject, "Begin text object", "开始文本对象"),
        ["ET"] = new(OperatorCategory.TextObject, "End text object", "结束文本对象"),

        // Graphics State
        ["q"] = new(OperatorCategory.GraphicsState, "Save graphics state", "保存图形状态"),
        ["Q"] = new(OperatorCategory.GraphicsState, "Restore graphics state", "恢复图形状态"),
        ["cm"] = new(OperatorCategory.GraphicsState, "Modify current transformation matrix", "修改当前变换矩阵"),
        ["w"] = new(OperatorCategory.GraphicsState, "Set line width", "设置线宽"),
        ["J"] = new(OperatorCategory.GraphicsState, "Set line cap style", "设置线端样式"),
        ["j"] = new(OperatorCategory.GraphicsState, "Set line join style", "设置连接样式"),
        ["M"] = new(OperatorCategory.GraphicsState, "Set miter limit", "设置斜接限制"),
        ["d"] = new(OperatorCategory.GraphicsState, "Set line dash pattern", "设置虚线模式"),
        ["ri"] = new(OperatorCategory.GraphicsState, "Set rendering intent", "设置渲染意图"),
        ["i"] = new(OperatorCategory.GraphicsState, "Set flatness tolerance", "设置平坦度容差"),
        ["gs"] = new(OperatorCategory.GraphicsState, "Set graphics state from ExtGState", "从ExtGState设置图形状态"),

        // Path Construction
        ["m"] = new(OperatorCategory.PathConstruction, "Move to point", "移动到点"),
        ["l"] = new(OperatorCategory.PathConstruction, "Line to point", "画线到点"),
        ["c"] = new(OperatorCategory.PathConstruction, "Cubic Bezier curve", "三次贝塞尔曲线"),
        ["v"] = new(OperatorCategory.PathConstruction, "Cubic Bezier curve (initial point replicated)", "三次贝塞尔曲线(起点重复)"),
        ["y"] = new(OperatorCategory.PathConstruction, "Cubic Bezier curve (final point replicated)", "三次贝塞尔曲线(终点重复)"),
        ["h"] = new(OperatorCategory.PathConstruction, "Close subpath", "关闭子路径"),
        ["re"] = new(OperatorCategory.PathConstruction, "Append rectangle", "添加矩形"),

        // Path Painting
        ["S"] = new(OperatorCategory.PathPainting, "Stroke path", "描边路径"),
        ["s"] = new(OperatorCategory.PathPainting, "Close and stroke path", "关闭并描边路径"),
        ["f"] = new(OperatorCategory.PathPainting, "Fill path (nonzero)", "填充路径(非零规则)"),
        ["F"] = new(OperatorCategory.PathPainting, "Fill path (nonzero, obsolete)", "填充路径(非零规则,已废弃)"),
        ["f*"] = new(OperatorCategory.PathPainting, "Fill path (even-odd)", "填充路径(奇偶规则)"),
        ["B"] = new(OperatorCategory.PathPainting, "Fill and stroke path (nonzero)", "填充并描边路径(非零规则)"),
        ["B*"] = new(OperatorCategory.PathPainting, "Fill and stroke path (even-odd)", "填充并描边路径(奇偶规则)"),
        ["b"] = new(OperatorCategory.PathPainting, "Close, fill and stroke (nonzero)", "关闭、填充并描边(非零规则)"),
        ["b*"] = new(OperatorCategory.PathPainting, "Close, fill and stroke (even-odd)", "关闭、填充并描边(奇偶规则)"),
        ["n"] = new(OperatorCategory.PathPainting, "End path (no fill, no stroke)", "结束路径(不填充不描边)"),

        // Clipping
        ["W"] = new(OperatorCategory.Clipping, "Set clipping path (nonzero)", "设置裁剪路径(非零规则)"),
        ["W*"] = new(OperatorCategory.Clipping, "Set clipping path (even-odd)", "设置裁剪路径(奇偶规则)"),

        // Color
        ["CS"] = new(OperatorCategory.Color, "Set stroke color space", "设置描边色彩空间"),
        ["cs"] = new(OperatorCategory.Color, "Set fill color space", "设置填充色彩空间"),
        ["SC"] = new(OperatorCategory.Color, "Set stroke color", "设置描边颜色"),
        ["SCN"] = new(OperatorCategory.Color, "Set stroke color (extended)", "设置描边颜色(扩展)"),
        ["sc"] = new(OperatorCategory.Color, "Set fill color", "设置填充颜色"),
        ["scn"] = new(OperatorCategory.Color, "Set fill color (extended)", "设置填充颜色(扩展)"),
        ["G"] = new(OperatorCategory.Color, "Set stroke gray", "设置描边灰度"),
        ["g"] = new(OperatorCategory.Color, "Set fill gray", "设置填充灰度"),
        ["RG"] = new(OperatorCategory.Color, "Set stroke RGB color", "设置描边RGB颜色"),
        ["rg"] = new(OperatorCategory.Color, "Set fill RGB color", "设置填充RGB颜色"),
        ["K"] = new(OperatorCategory.Color, "Set stroke CMYK color", "设置描边CMYK颜色"),
        ["k"] = new(OperatorCategory.Color, "Set fill CMYK color", "设置填充CMYK颜色"),

        // XObject
        ["Do"] = new(OperatorCategory.XObject, "Invoke XObject", "调用XObject"),

        // Inline Image
        ["BI"] = new(OperatorCategory.InlineImage, "Begin inline image", "开始内联图像"),
        ["ID"] = new(OperatorCategory.InlineImage, "Begin inline image data", "开始内联图像数据"),
        ["EI"] = new(OperatorCategory.InlineImage, "End inline image", "结束内联图像"),

        // Marked Content
        ["BMC"] = new(OperatorCategory.MarkedContent, "Begin marked content", "开始标记内容"),
        ["BDC"] = new(OperatorCategory.MarkedContent, "Begin marked content with properties", "开始带属性的标记内容"),
        ["EMC"] = new(OperatorCategory.MarkedContent, "End marked content", "结束标记内容"),
        ["MP"] = new(OperatorCategory.MarkedContent, "Define marked content point", "定义标记内容点"),
        ["DP"] = new(OperatorCategory.MarkedContent, "Define marked content point with properties", "定义带属性的标记内容点"),

        // Compatibility
        ["BX"] = new(OperatorCategory.Compatibility, "Begin compatibility section", "开始兼容性区段"),
        ["EX"] = new(OperatorCategory.Compatibility, "End compatibility section", "结束兼容性区段"),
    };

    public static OperatorInfo GetInfo(string operatorName)
    {
        return Definitions.TryGetValue(operatorName, out var info)
            ? info
            : new OperatorInfo(OperatorCategory.Unknown, $"Unknown operator: {operatorName}", $"未知操作符: {operatorName}");
    }

    public static IReadOnlyDictionary<string, OperatorInfo> All => Definitions;
}
