using Cells;
using Model.Data;
using Model.MineSweeper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class RowViewModel
    {
        public IEnumerable<SquareViewModel> Squares { get; set; }
        public int RowIndex { get; set; }

        public RowViewModel(IEnumerable<SquareViewModel> squares, ICell<IGame> game, int rowIndex)
        {
            this.Squares = squares;
            this.RowIndex = rowIndex;
        }

        public void ShowMines(int y)
        {
            Squares.ElementAt(y).ShowMines();
        }
    }
}
