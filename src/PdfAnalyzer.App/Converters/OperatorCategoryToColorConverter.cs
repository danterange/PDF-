using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.App.Converters;

public class OperatorCategoryToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is OperatorCategory category)
        {
            return category switch
            {
                OperatorCategory.TextState => new SolidColorBrush(Color.FromRgb(66, 133, 244)),
                OperatorCategory.TextPositioning => new SolidColorBrush(Color.FromRgb(52, 168, 83)),
                OperatorCategory.TextShowing => new SolidColorBrush(Color.FromRgb(234, 67, 53)),
                OperatorCategory.TextObject => new SolidColorBrush(Color.FromRgb(251, 188, 4)),
                OperatorCategory.GraphicsState => new SolidColorBrush(Color.FromRgb(128, 0, 128)),
                OperatorCategory.PathConstruction => new SolidColorBrush(Color.FromRgb(0, 128, 128)),
                OperatorCategory.PathPainting => new SolidColorBrush(Color.FromRgb(255, 140, 0)),
                OperatorCategory.Color => new SolidColorBrush(Color.FromRgb(220, 20, 60)),
                OperatorCategory.XObject => new SolidColorBrush(Color.FromRgb(75, 0, 130)),
                OperatorCategory.MarkedContent => new SolidColorBrush(Color.FromRgb(0, 100, 0)),
                OperatorCategory.InlineImage => new SolidColorBrush(Color.FromRgb(139, 69, 19)),
                _ => new SolidColorBrush(Color.FromRgb(128, 128, 128)),
            };
        }
        return new SolidColorBrush(Color.FromRgb(128, 128, 128));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
