using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;
using WoodCalculator.ViewModels;

namespace WoodCalculator.Converters;

/// <summary>Background brush per RowKind.</summary>
public class RowKindToBackgroundConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            RowKind.CategorySubTotal => new SolidColorBrush(Color.Parse("#F5EDE0")),
            RowKind.GrandTotal       => new SolidColorBrush(Color.Parse("#3D2510")),
            _                        => new SolidColorBrush(Colors.White)
        };
    }
    public object? ConvertBack(object? v, Type t, object? p, CultureInfo c) => throw new NotImplementedException();
}

/// <summary>Foreground brush per RowKind.</summary>
public class RowKindToForegroundConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            RowKind.CategorySubTotal => new SolidColorBrush(Color.Parse("#6B4226")),
            RowKind.GrandTotal       => new SolidColorBrush(Colors.White),
            _                        => new SolidColorBrush(Color.Parse("#2C1A0E"))
        };
    }
    public object? ConvertBack(object? v, Type t, object? p, CultureInfo c) => throw new NotImplementedException();
}

/// <summary>FontWeight per RowKind.</summary>
public class RowKindToFontWeightConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            RowKind.CategorySubTotal => FontWeight.Bold,
            RowKind.GrandTotal       => FontWeight.ExtraBold,
            _                        => FontWeight.Normal
        };
    }
    public object? ConvertBack(object? v, Type t, object? p, CultureInfo c) => throw new NotImplementedException();
}

/// <summary>FontSize per RowKind.</summary>
public class RowKindToFontSizeConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            RowKind.GrandTotal => 14.0,
            RowKind.CategorySubTotal => 12.5,
            _ => 12.0
        };
    }
    public object? ConvertBack(object? v, Type t, object? p, CultureInfo c) => throw new NotImplementedException();
}
