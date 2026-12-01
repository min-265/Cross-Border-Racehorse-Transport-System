using System.Globalization;
using System.Windows.Data;

namespace HorseTransport.WPFApp.Converters;

public class CurrencyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is decimal d)
        {
            return d.ToString("#,##0", culture) + " VNĐ";
        }
        if (value is double db)
        {
            return db.ToString("#,##0", culture) + " VNĐ";
        }
        return "0 VNĐ";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
