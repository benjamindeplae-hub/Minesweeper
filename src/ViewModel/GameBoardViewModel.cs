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
    public class GameBoardViewModel
    {
        private readonly ICell<IGameBoard> GameBoard;

        public IEnumerable<RowViewModel> Rows { get; set; }

        public GameBoardViewModel(ICell<IGame> game)
        {
            this.GameBoard = game.Derive(g => g.Board);
            this.Rows = GetRows(game);
        }

        /*private static IEnumerable<Square> Row(IGameBoard board, int row)
        {
            for (int col = 0; col < board.Width; col++)
            {
                yield return board[new Vector2D(col, row)];
            }
        }

        private static IEnumerable<IEnumerable<Square>> GetRows(IGameBoard board)
        {
            for (int row = 0; row < board.Height; row++)
            {
                yield return Row(board, row).ToList();
            }
        }*/

        public IEnumerable<SquareViewModel> Row(ICell<IGame> game, int row)
        {
            var squareList = new List<SquareViewModel>();
            for (var i = 0; i < game.Value.Board.Width; i++)
            {
                squareList.Add(new SquareViewModel(game, new Vector2D(i, row)));
            }
            return squareList;
        }

        public IEnumerable<RowViewModel> GetRows(ICell<IGame> game)
        {
            var list = new List<RowViewModel>();
            for (var i = 0; i < game.Value.Board.Height; i++)
            {
                list.Add(new RowViewModel(Row(game, i), game, i));
            }
            return list;
        }

        public void ShowMines(ISet<Vector2D> mines)
        {
            foreach (var mine in mines)
            {
                this.Rows.ElementAt(mine.Y).ShowMines(mine.X);
            }
        }
    }
}
