using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using LifeGame;

namespace LifeGame.Avalonia.Converters;

public class PatternToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is RlePattern)
            return new SolidColorBrush(Colors.White);
        return new SolidColorBrush(Colors.Black);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

