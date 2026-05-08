using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ThaiLearning.Client.Pages
{
    public sealed partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            this.InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (MainWindow.CurrentUser != null)
            {
                var u = MainWindow.CurrentUser;
                ProfileUsername.Text = u.Username;
                ProfileEmail.Text = u.Email;
                ProfileCreated.Text = $"Account created: {u.CreatedAt.ToShortDateString()}";
                StatWords.Text = u.WordsSearched.ToString();
                StatTexts.Text = u.TextsRead.ToString();
                StatPatterns.Text = u.PatternsLearned.ToString();
            }
            else
            {
                Frame.Navigate(typeof(LoginPage));
            }
        }

        private void LogOut_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.CurrentUser = null;
            Frame.Navigate(typeof(WelcomePage));
        }

        private void CancelDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteConfirmFlyout.Hide();
        }

        private async void ConfirmDeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            DeleteConfirmFlyout.Hide();
            if (MainWindow.CurrentUser == null) return;

            try
            {
                System.Xml.Linq.XNamespace ns = "http://thai-learning.local/";
                var body = new System.Xml.Linq.XElement(ns + "DeleteUser",
                    new System.Xml.Linq.XElement(ns + "userId", MainWindow.CurrentUser.Id)
                );

                await SoapClient.CallAsync("https://localhost:44324/UserService.asmx",
                    "http://thai-learning.local/DeleteUser", body);
            }
            catch (System.Exception)
            {
                // In a real app we'd show a message dialog here.
                // For now, we swallow the exception to ensure the logout flow proceeds.
            }
            finally
            {
                MainWindow.CurrentUser = null;
                Frame.Navigate(typeof(WelcomePage));
            }
        }
    }
}