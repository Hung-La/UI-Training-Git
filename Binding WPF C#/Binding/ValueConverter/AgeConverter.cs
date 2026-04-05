using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace ValueConverter
{
    public class AgeConverter : IValueConverter
    {
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            DateTime? selectedDate = value as DateTime?; 
            if (selectedDate == null)
            {
                return null;
            }
            else
            {
                return selectedDate.Value.Year;
            }
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
            int year = int.Parse(value as string);
            return new DateTime(year, 1, 1);
        }
    }
}
