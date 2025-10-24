using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PhoneShop.Controls
{
    public class ZeroToEmptyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null) return string.Empty;

        switch (value)
        {
            case int intValue when intValue == 0:
                return string.Empty;
            case int nullableIntValue when nullableIntValue == 0:
                return string.Empty;
            case decimal decimalValue when decimalValue == 0:
                return string.Empty;
            case decimal nullableDecimalValue when nullableDecimalValue == 0:
                return string.Empty;
            default:
                return value?.ToString() ?? string.Empty;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var stringValue = value as string ?? string.Empty;

        var underlyingType = Nullable.GetUnderlyingType(targetType);
        var isNullable = underlyingType != null;
        var finalType = underlyingType ?? targetType;

        if (string.IsNullOrWhiteSpace(stringValue))
        {
            if (isNullable) return null;
            return targetType == typeof(int) ? (object)0 : (object)0.0m;
        }

        if (finalType == typeof(int))
        {
            if (int.TryParse(stringValue, NumberStyles.Any, culture, out var intValue))
                return intValue;
            return isNullable ? null : (object)0;
        }

        if (finalType == typeof(decimal))
        {
            if (decimal.TryParse(stringValue, NumberStyles.Any, culture, out var decimalValue))
                return decimalValue;
            return isNullable ? null : (object)0.0m;
        }

        throw new NotImplementedException($"Тип {targetType} не поддерживается");
    }
}
}
