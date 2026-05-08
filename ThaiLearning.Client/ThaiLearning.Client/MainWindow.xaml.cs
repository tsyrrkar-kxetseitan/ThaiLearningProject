using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ThaiLearning.Client.Pages;
using System;

namespace ThaiLearning.Client
{
    public sealed partial class MainWindow : Window
    {
        public static MainWindow? Instance { get; private set; }
        public static UserProfile? CurrentUser { get; set; }

        public MainWindow()
        {
            Instance = this;
            this.InitializeComponent();
            ContentFrame.Navigate(typeof(WelcomePage));
        }

        private void MainNav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.IsSettingsSelected)
            {
                ContentFrame.Navigate(typeof(SettingsPage));
                return;
            }

            if (args.SelectedItem is NavigationViewItem item && item.Tag is string tag)
            {
                Type pageType = tag switch
                {
                    "welcome" => typeof(WelcomePage),
                    "script" => typeof(ScriptHubPage),
                    "dictionary" => typeof(DictionaryPage),
                    "grammar" => typeof(GrammarPage),
                    "courses" => typeof(CoursesPage),
                    "culture" => typeof(CulturePage),
                    "profile" => typeof(ProfilePage),
                    _ => typeof(WelcomePage)
                };
                ContentFrame.Navigate(pageType);
            }
        }
    }

    public class UserProfile
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public int WordsSearched { get; set; }
        public int TextsRead { get; set; }
        public int PatternsLearned { get; set; }
    }
}