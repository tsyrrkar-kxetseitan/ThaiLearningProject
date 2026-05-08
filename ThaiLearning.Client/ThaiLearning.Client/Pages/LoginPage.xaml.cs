using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;
using System.Xml.Linq;

namespace ThaiLearning.Client.Pages
{
    public sealed partial class LoginPage : Page
    {
        private const string UserServiceUrl = "https://localhost:44324/UserService.asmx";
        private static readonly XNamespace ns = "http://thai-learning.local/";

        public LoginPage()
        {
            this.InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var body = new XElement(XName.Get("Login", ns.NamespaceName),
                    new XElement(ns + "email", EmailBox.Text),
                    new XElement(ns + "password", PasswordBox.Password)
                );

                var doc = await SoapClient.CallAsync(UserServiceUrl,
                    "http://thai-learning.local/Login", body);

                var result = doc.Descendants(ns + "LoginResult").FirstOrDefault();
                if (result != null && !result.IsEmpty)
                {
                    var user = new UserProfile();
                    user.Id = int.Parse(result.Element(ns + "Id")?.Value ?? "0");
                    user.Username = result.Element(ns + "Username")?.Value ?? "";
                    user.Email = result.Element(ns + "Email")?.Value ?? "";
                    user.CreatedAt = DateTime.TryParse(result.Element(ns + "CreatedAt")?.Value, out var dt) ? dt : DateTime.Now;
                    user.WordsSearched = int.Parse(result.Element(ns + "WordsSearched")?.Value ?? "0");
                    user.TextsRead = int.Parse(result.Element(ns + "TextsRead")?.Value ?? "0");
                    user.PatternsLearned = int.Parse(result.Element(ns + "PatternsLearned")?.Value ?? "0");
                    MainWindow.CurrentUser = user;

                    Frame.Navigate(typeof(WelcomePage));
                }
                else
                {
                    MessageText.Text = "Invalid email or password.";
                }
            }
            catch (Exception ex)
            {
                MessageText.Text = "Error: " + ex.Message;
            }
        }

        private void GoToRegister_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(RegisterPage));
        }
    }
}