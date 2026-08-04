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
    public class FlagSquareCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public ICell<IGame> Game;
        public Vector2D Position { get; set; }

        public FlagSquareCommand(ICell<IGame> game, Vector2D position)
        { 
            this.Game = game;
            this.Position = position;
        }
        public bool CanExecute(object? parameter)
        {
            bool coveredStatus = this.Game.Value.Board[Position].Status == SquareStatus.Covered;
            bool flaggedStatus = this.Game.Value.Board[Position].Status == SquareStatus.Flagged;
            bool gameStatus = this.Game.Value.Status == GameStatus.InProgress;
            return coveredStatus || flaggedStatus && gameStatus;

        }

        public void Execute(object? parameter)
        {
            this.Game.Value = this.Game.Value.ToggleFlag(Position);
        }
    }
}
