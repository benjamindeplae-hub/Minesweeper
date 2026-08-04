using Cells;
using Model.MineSweeper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static System.Net.Mime.MediaTypeNames;

namespace ViewModel
{
    public class MenuScreenViewModel : ScreenViewModel
    {
        public ICommand SwitchToSettingsScreen { get; }
        public ICommand SwitchToPlayScreen { get; }
        public ICommand QuitGame { get; }
        public ICell<bool> DarkTheme { get; set; }

        public MenuScreenViewModel(ICell<ScreenViewModel> currentScreen, ICell<GameSettings> gameSettings) : base(currentScreen)
        {
            this.QuitGame = new ActionCommand(() => Environment.Exit(0));
            this.SwitchToSettingsScreen = new ActionCommand(() => this.CurrentScreen.Value = new SettingsScreenViewModel(this.CurrentScreen, gameSettings, this));
            this.SwitchToPlayScreen = new ActionCommand(() => this.CurrentScreen.Value = new PlayScreenViewModel(this.CurrentScreen, gameSettings));

            this.DarkTheme = gameSettings.Value.DarkTheme;
        }
    }
}
