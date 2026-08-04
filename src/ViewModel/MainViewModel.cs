using Cells;


namespace ViewModel
{
    public class MainViewModel
    {
        public MainViewModel()
        {
            // Create empty cell
            this.CurrentScreen = Cell.Create<ScreenViewModel>(null);

            // Create screen A
            this.GameSettings = Cell.Create(new GameSettings(15, 0.20, true, true));
            this.PlayScreen = new PlayScreenViewModel(this.CurrentScreen, this.GameSettings);

            this.SettingsScreen = new SettingsScreenViewModel(this.CurrentScreen, this.GameSettings, this.PlayScreen);

            // Put first screen in CurrentScreen cell
            this.CurrentScreen.Value = new MenuScreenViewModel(this.CurrentScreen, this.GameSettings)/*this.PlayScreen*/;
        }

        public ICell<ScreenViewModel> CurrentScreen { get; set; }
        public ScreenViewModel PlayScreen { get; set; }
        public ScreenViewModel SettingsScreen { get; set; }
        public ICell<GameSettings> GameSettings { get; set; }
    }
}