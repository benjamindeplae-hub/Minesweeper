using Cells;
using Model.Data;
using Model.MineSweeper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ViewModel;

namespace View
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //IGame game = IGame.Parse(new List<string>
            //{
            //    ".....",
            //    ".*...",
            //    ".....",
            //    "...*.",
            //    "**...",
            //});
            //IGame game = IGame.CreateRandom(15, 0.2, true);
            //game = game.UncoverSquare(new Vector2D(0, 0));
            //game = game.UncoverSquare(new Vector2D(3, 3));
            //game = game.ToggleFlag(new Vector2D(0, 4));
            this.DataContext = new MainViewModel()/*new GameViewModel(game)*/;
        }
    }
}
