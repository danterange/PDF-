using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.App.Converters;

public class DiffChangeTypeToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is DiffChangeType changeType)
        {
            return changeType switch
            {
                DiffChangeType.Added => new SolidColorBrush(Color.FromRgb(200, 255, 200)),
                DiffChangeType.Removed => new SolidColorBrush(Color.FromRgb(255, 200, 200)),
                DiffChangeType.Modified => new SolidColorBrush(Color.FromRgb(255, 255, 200)),
                DiffChangeType.Imaginary => new SolidColorBrush(Color.FromRgb(240, 240, 240)),
                _ => Brushes.Transparent,
            };
        }
        return Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
