using Lab_3_mobile.Models;
using System.Globalization;

namespace Lab_3_mobile.Converters;

public class StatusToUkrainianConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is AircraftStatus status)
        {
            return status switch
            {
                AircraftStatus.Active => "✅ Активний",
                AircraftStatus.Maintenance => "🔧 На обслуговуванні",
                AircraftStatus.Retired => "🚫 Виведений",
                _ => value.ToString()
            };
        }
        return value?.ToString();
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class StatusToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is AircraftStatus status)
        {
            return status switch
            {
                AircraftStatus.Active => Color.FromArgb("#2ECC71"),
                AircraftStatus.Maintenance => Color.FromArgb("#F39C12"),
                AircraftStatus.Retired => Color.FromArgb("#E74C3C"),
                _ => Colors.Gray
            };
        }
        return Colors.Gray;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class BoolToEditLabelConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? "✏️ Редагувати" : "💾 Зберегти";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class InverseBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : value;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : value;
}
