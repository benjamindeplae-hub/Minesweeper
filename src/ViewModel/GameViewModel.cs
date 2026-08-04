using Model.Data;
using Model.MineSweeper;
using Cells;
using System.Windows.Input;
using System.Diagnostics;

namespace ViewModel
{
    public class GameViewModel
    {
        public ICell<IGame> Game { get; }

        public GameBoardViewModel GameBoardViewModel { get; }
        public ICommand RestartGame { get; }

        public ICell<GameStatus> gameStatus { get; }

        public GameViewModel(IGame game)
        {
            this.Game = Cell.Create(game);
            this.GameBoardViewModel = new GameBoardViewModel(this.Game);
            this.gameStatus = this.Game.Derive(g => g.Status);
            this.Game.ValueChanged += CheckGameState;
        }

        public void CheckGameState()
        {
            if (this.Game.Value.Status == GameStatus.Lost || this.Game.Value.Status == GameStatus.Won)
            {
                this.GameLost();
            }
        }

        private void GameLost()
        {
            this.GameBoardViewModel.ShowMines(this.Game.Value.Mines);
        }
    }
}