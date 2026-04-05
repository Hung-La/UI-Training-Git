using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace IValueConverter_Test
{
    class ValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string comparison = value as string;
            if (comparison != null)
            {
                if (comparison == "Higher than (>)")
                {
                    return ">";
                }
                if (comparison == "Lower than (<)")
                {
                    return "<";
                }
            }
            else return "";

            return "";

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
