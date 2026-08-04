using Cells;
using Model.Data;
using Model.MineSweeper;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    public class SquareViewModel
    {
        public ICell<Square> Square { get; set; }
        public ICommand Uncover { get; }
        public ICommand Flag { get; }
        public Vector2D Position { get; set; }

        public ICell<bool> MinesVisible { get; }

        public SquareViewModel(ICell<IGame> game, Vector2D position)
        {
            this.Position = position;
            this.Square = game.Derive(g => g.Board[Position]);
            this.Uncover = new UncoverSquareCommand(game, position);
            this.Flag = new FlagSquareCommand(game, position);
            this.MinesVisible = Cell.Create(false);
        }
        public void ShowMines()
        {
            this.MinesVisible.Value = true;
        }
    }
}
