using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace HorseTransport.WPFApp.Converters;

public class StatusColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string status = (value?.ToString() ?? "").ToLower();

        return status switch
        {
            "approved" => new SolidColorBrush(Color.FromRgb(40, 167, 69)),       // Xanh lá
            "requested" => new SolidColorBrush(Color.FromRgb(0, 123, 255)),      // Xanh dương
            "submitted" => new SolidColorBrush(Color.FromRgb(23, 162, 184)),     // Cyan
            "change_requested" => new SolidColorBrush(Color.FromRgb(255, 136, 0)), // Cam
            "rejected" => new SolidColorBrush(Color.FromRgb(220, 53, 69)),       // Đỏ
            "expired" => new SolidColorBrush(Color.FromRgb(108, 117, 125)),      // Xám
            "cancelled" => new SolidColorBrush(Color.FromRgb(108, 117, 125)),    // Xám
            _ => new SolidColorBrush(Colors.Black)
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
