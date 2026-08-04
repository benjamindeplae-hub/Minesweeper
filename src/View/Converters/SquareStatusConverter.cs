using Model.MineSweeper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace View.Converters
{
    public class SquareStatusConverter : IValueConverter
    {
        public object Uncovered { get; set; }
        public object Covered { get; set; }
        public object Flagged { get; set; }
        public object Mine { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch (value)
            {
                case SquareStatus.Flagged:
                    return this.Flagged;
                case SquareStatus.Covered:
                    return this.Covered;
                case SquareStatus.Mine:
                    return this.Mine;
                case SquareStatus.Uncovered:    
                    return this.Uncovered;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported SquareStatus value");
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
