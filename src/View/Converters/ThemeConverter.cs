using System;
using System.Globalization;
using System.Windows.Data;

namespace View.Converters
{
    class ThemeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value.Equals(true)) return Dark;
            else return Light;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        public object Light
        {
            get;
            set;
        }

        public object Dark
        {
            get;
            set;
        }
    }
}
