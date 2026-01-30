using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SataStockManagement.Converters
{
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool flag = false;
            if (value is bool b)
            {
                flag = b;
            }
            // Invert: true -> Collapsed, false -> Visible
            return flag ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility v)
            {
                // Invert back: Visible -> false, Collapsed/Hidden -> true
                return v != Visibility.Visible;
            }
            return false;
        }
    }
}