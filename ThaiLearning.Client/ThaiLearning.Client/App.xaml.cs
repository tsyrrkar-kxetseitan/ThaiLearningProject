using Microsoft.UI.Xaml;

namespace ThaiLearning.Client
{
    public partial class App : Application
    {
        private Window? m_window;

        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            m_window = new MainWindow();
            SettingsManager.Initialize();
            m_window.Activate();
        }
    }
}