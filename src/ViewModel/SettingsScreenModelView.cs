using Cells;
using System.Diagnostics;
using System.Windows.Input;
using ViewModel;

namespace ViewModel
{
    public class SettingsScreenViewModel : ScreenViewModel
    {
        public ICell<int> BoardSize { get; }
        public ICell<bool> Flooding { get; }
        public ICell<double> MineProbability { get; }
        public ICell<bool> DarkTheme { get; set; }

        public SettingsScreenViewModel(ICell<ScreenViewModel> currentScreen, ICell<GameSettings> gameSettings, ScreenViewModel playScreen) : base(currentScreen)
        {
            this.BoardSize = gameSettings.Value.BoardSize;
            this.Flooding = gameSettings.Value.Flooding;
            this.MineProbability = gameSettings.Value.MineProbability;

            this.Back = new ActionCommand(() => {
                playScreen.StartTimer();
                this.CurrentScreen.Value = playScreen;
            });
            this.SwitchToPlayScreen = new ActionCommand(() => this.CurrentScreen.Value = new PlayScreenViewModel(this.CurrentScreen, gameSettings));

            this.DarkTheme = gameSettings.Value.DarkTheme;
        }

        public ICommand SwitchToPlayScreen { get; }
        public ICommand Back { get; }
    }
}