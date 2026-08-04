using Cells;
using Model.MineSweeper;
using System.Windows.Input;
using ViewModel;
using System;
using System.Timers;
using System.ComponentModel;


namespace ViewModel
{
    public class PlayScreenViewModel : ScreenViewModel, INotifyPropertyChanged
    {
        public GameViewModel GameViewModel { get; set; }
        public ICommand RestartGame { get; }
        public ICommand SwitchToSettingsScreen { get; }
        public ICell<bool> DarkTheme { get; set; }

        public readonly System.Timers.Timer Timer;
        public int ElapsedSeconds { get; set; }

        public PlayScreenViewModel(ICell<ScreenViewModel> currentScreen, ICell<GameSettings> gameSettings) : base(currentScreen)
        {
            var boardSize = gameSettings.Value.BoardSize.Value;
            var mineProbability = gameSettings.Value.MineProbability.Value;
            var flooding = gameSettings.Value.Flooding.Value;
            this.GameViewModel = new GameViewModel(IGame.CreateRandom(boardSize, mineProbability, flooding));

            this.SwitchToSettingsScreen = new ActionCommand(() => {
                Timer.Stop();
                this.CurrentScreen.Value = new SettingsScreenViewModel(this.CurrentScreen, gameSettings, this); 
            });
            this.RestartGame = new ActionCommand(() => this.CurrentScreen.Value = new PlayScreenViewModel(currentScreen, gameSettings));

            this.DarkTheme = gameSettings.Value.DarkTheme;

            Timer = new System.Timers.Timer(1000);
            Timer.Elapsed += Timer_Elapsed;
            Timer.Start();
        }
        public event PropertyChangedEventHandler PropertyChanged;

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (GameViewModel.gameStatus.Value == GameStatus.InProgress)
            {
                ElapsedSeconds++;
                OnPropertyChanged(nameof(ElapsedSeconds));
            } else
            {
                this.Timer.Stop();
            }
        }

        public override void StartTimer()
        {
            this.Timer.Start();
        }
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
