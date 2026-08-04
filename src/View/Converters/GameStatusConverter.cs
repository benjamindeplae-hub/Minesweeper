using Model.MineSweeper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Shapes;

namespace View.Converters
{
    public class GameStatusConverter : IValueConverter
    {
        public object Won { get; set; }
        public object Lost { get; set; }
        public object InProgress { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var gameStatus = (GameStatus)value;
            switch (gameStatus)
            {
                case GameStatus.Won:
                    return this.Won;
                case GameStatus.Lost:
                    return this.Lost;
                case GameStatus.InProgress:
                    return this.InProgress;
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
