using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using LifeGame;

namespace LifeGame.Avalonia.Converters;

public class KeyToPatternConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int key && parameter is List<RlePattern> patterns)
        {
            if (key >= 0 && key < patterns.Count)
                return patterns[key];
        }
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is RlePattern pattern && parameter is List<RlePattern> patterns)
        {
            return patterns.FindIndex(p => p == pattern);
        }
        return null;
    }
}

