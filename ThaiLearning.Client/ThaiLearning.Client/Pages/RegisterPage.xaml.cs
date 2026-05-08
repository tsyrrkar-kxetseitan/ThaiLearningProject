using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;
using System.Xml.Linq;

namespace ThaiLearning.Client.Pages
{
    public sealed partial class RegisterPage : Page
    {
        private const string UserServiceUrl = "https://localhost:44324/UserService.asmx";
        private static readonly XNamespace ns = "http://thai-learning.local/";

        public RegisterPage()
        {
            this.InitializeComponent();
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var body = new XElement(XName.Get("Register", ns.NamespaceName),
                    new XElement(ns + "username", UsernameBox.Text),
                    new XElement(ns + "email", EmailBox.Text),
                    new XElement(ns + "password", PasswordBox.Password)
                );

                var doc = await SoapClient.CallAsync(UserServiceUrl,
                    "http://thai-learning.local/Register", body);

                var result = doc.Descendants(ns + "RegisterResult").FirstOrDefault()?.Value;
                MessageText.Text = result ?? "Unexpected response";
                if (result == "User registered successfully.")
                {
                    Frame.Navigate(typeof(LoginPage));
                }
            }
            catch (Exception ex)
            {
                MessageText.Text = "Error: " + ex.Message;
            }
        }

        private void GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(LoginPage));
        }
    }
}