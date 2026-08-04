using Cells;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class GameSettings
    {
        public ICell<int> BoardSize { get; set; }
        public ICell<double> MineProbability { get; set; }
        public ICell<bool> Flooding { get; set; }
        public ICell<bool> DarkTheme { get; set; }

        public GameSettings(int boardsize, double mineprob, bool flooding, bool darkTheme)
        {
            this.BoardSize = Cell.Create(boardsize);
            this.MineProbability = Cell.Create(mineprob);
            this.Flooding = Cell.Create(flooding);
            this.DarkTheme = Cell.Create(darkTheme);
        }
    }
}
