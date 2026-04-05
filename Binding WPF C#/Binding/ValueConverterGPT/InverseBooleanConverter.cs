using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows;

namespace ValueConverterGPT
{
    public class InverseBooleanConverter : IValueConverter
    {
        // UI -> ViewModel
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return !b;
            return DependencyProperty.UnsetValue;
        }

        // ViewModel -> UI
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return !b;
            return DependencyProperty.UnsetValue;
        }
    }
}
