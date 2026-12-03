using System.Globalization;
using Microsoft.Maui.Graphics;

namespace HabitTracker.Converters;

/// <summary>hex → Color только в приложении (ТЗ 5.2).</summary>
public sealed class HexToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is string hex && !string.IsNullOrWhiteSpace(hex) ? Color.FromArgb(hex) : Colors.Transparent;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}