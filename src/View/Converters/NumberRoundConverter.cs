using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace View.Converters
{
    public class NumberRoundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var result = (double)value;

            return result.ToString("0.##");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var stringValue = value as string;
            if (string.IsNullOrEmpty(stringValue))
            {
                return 0; // or any other default value you want to use
            }

            double result;
            if (double.TryParse(stringValue, out result))
            {
                return result;
            }

            return DependencyProperty.UnsetValue;
        }
    }
}
