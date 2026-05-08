using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace ThaiLearning.Client.Pages
{
    public sealed partial class WelcomePage : Page
    {
        public WelcomePage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (MainWindow.CurrentUser != null)
            {
                // Authenticated State
                UnauthPanel.Visibility = Visibility.Collapsed;
                AuthPanel.Visibility = Visibility.Visible;

                var user = MainWindow.CurrentUser;
                WelcomeGreeting.Text = $"Welcome, {user.Username}!";
                DashWords.Text = user.WordsSearched.ToString();
                DashTexts.Text = user.TextsRead.ToString();
                DashPatterns.Text = user.PatternsLearned.ToString();
            }
            else
            {
                // Unauthenticated State
                AuthPanel.Visibility = Visibility.Collapsed;
                UnauthPanel.Visibility = Visibility.Visible;
            }
        }

        private void SignUp_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(RegisterPage));
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(LoginPage));
        }
    }
}