using Cells;
using Model.Data;
using Model.MineSweeper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    public class UncoverSquareCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public ICell<IGame> Game;
        public Vector2D Position { get; set; }

        public UncoverSquareCommand(ICell<IGame> game, Vector2D position)
        {
            this.Game = game;
            this.Position = position;
        }

        public void Execute(object? parameter)
        {
            this.Game.Value = this.Game.Value.UncoverSquare(Position);
        }

        public bool CanExecute(object? parameter)
        {
            bool squareStatus = this.Game.Value.Board[Position].Status == SquareStatus.Covered;
            bool gameStatus = this.Game.Value.Status == GameStatus.InProgress;
            return squareStatus && gameStatus;
        }
    }
}
