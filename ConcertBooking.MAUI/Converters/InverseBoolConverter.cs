using System.Globalization;

namespace ConcertBooking.MAUI.Converters;

public class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is bool isBusy && !isBusy;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is bool isEnabled && !isEnabled;
    }
}