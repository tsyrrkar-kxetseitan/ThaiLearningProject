using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Xml.Linq;
using System.Threading.Tasks;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage.Streams;
using System.Runtime.InteropServices.WindowsRuntime;

namespace ThaiLearning.Client.Pages
{
    public sealed partial class GrammarPage : Page
    {
        private const string GrammarServiceUrl = "https://localhost:44324/GrammarService.asmx";
        private static readonly XNamespace ns = "http://thai-learning.local/";
        private static readonly HttpClient _httpClient = new HttpClient();
        private MediaPlayer _player = new MediaPlayer();
        private string _currentThaiText = "";

        public GrammarPage()
        {
            this.InitializeComponent();
            this.Loaded += GrammarPage_Loaded;
        }

        private async void GrammarPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadPatternsAsync();
        }

        private async Task LoadPatternsAsync(string level = "", string category = "")
        {
            try
            {
                XElement body;
                string soapAction;
                if (string.IsNullOrEmpty(level) && string.IsNullOrEmpty(category))
                {
                    body = new XElement(XName.Get("GetAllPatterns", ns.NamespaceName));
                    soapAction = "http://thai-learning.local/GetAllPatterns";
                }
                else
                {
                    body = new XElement(XName.Get("GetFilteredPatterns", ns.NamespaceName),
                        new XElement(ns + "level", level),
                        new XElement(ns + "category", category));
                    soapAction = "http://thai-learning.local/GetFilteredPatterns";
                }

                var doc = await SoapClient.CallAsync(GrammarServiceUrl, soapAction, body);

                var patterns = doc.Descendants(ns + "GrammarPattern")
                    .Select(p => new GrammarDisplay
                    {
                        Title = p.Element(ns + "Title")?.Value,
                        Structure = p.Element(ns + "Structure")?.Value,
                        Description = p.Element(ns + "Description")?.Value,
                        Level = p.Element(ns + "Level")?.Value,
                        Category = p.Element(ns + "Category")?.Value,
                        ExampleThai = p.Element(ns + "ExampleThai")?.Value,
                        ExampleTrans = p.Element(ns + "ExampleTrans")?.Value,
                        ExampleIPA = p.Element(ns + "ExampleIPA")?.Value
                    }).ToList();
                GrammarList.ItemsSource = patterns;
            }
            catch (Exception ex)
            {
                await ShowErrorAsync("Error: " + ex.Message);
            }
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            string level = (LevelFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";
            string category = (CategoryFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";
            _ = LoadPatternsAsync(level, category);
        }

        private void GrammarList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count == 0) { DetailBorder.Visibility = Visibility.Collapsed; return; }
            if (e.AddedItems[0] is GrammarDisplay p)
            {
                DetailTitle.Text = p.Title;
                DetailStructure.Text = p.Structure;
                DetailDesc.Text = p.Description;
                DetailThai.Text = p.ExampleThai;
                DetailTrans.Text = p.ExampleTrans;
                DetailIPA.Text = p.ExampleIPA;
                _currentThaiText = p.ExampleThai ?? "";
                UnderstoodCheckBox.IsChecked = false;
                DetailBorder.Visibility = Visibility.Visible;
            }
        }

        private async void PlayGrammar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentThaiText)) return;
            try
            {
                PlayGrammarBtn.IsEnabled = false;
                PlayGrammarBtn.Content = "🔊 ...";
                string ttsUrl = $"https://translate.google.com/translate_tts?ie=UTF-8&client=tw-ob&tl=th&q={Uri.EscapeDataString(_currentThaiText)}";
                var audioBytes = await _httpClient.GetByteArrayAsync(ttsUrl);
                var stream = new InMemoryRandomAccessStream();
                await stream.WriteAsync(audioBytes.AsBuffer());
                stream.Seek(0);
                _player.Source = MediaSource.CreateFromStream(stream, "audio/mpeg");
                _player.Play();
                await Task.Delay(1500);
            }
            catch { }
            finally
            {
                PlayGrammarBtn.IsEnabled = true;
                PlayGrammarBtn.Content = "🔊 Play";
            }
        }

        private void Understood_Checked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.CurrentUser != null)
                MainWindow.CurrentUser.PatternsLearned++;
        }

        private static bool _isDialogOpen = false;
        private async Task ShowErrorAsync(string msg)
        {
            if (this.XamlRoot == null || _isDialogOpen) return;
            _isDialogOpen = true;
            try
            {
                var dlg = new ContentDialog { Title = "Error", Content = msg, CloseButtonText = "OK", XamlRoot = this.XamlRoot };
                await dlg.ShowAsync();
            }
            catch { }
            finally { _isDialogOpen = false; }
        }
    }

    public class GrammarDisplay
    {
        public string? Title { get; set; }
        public string? Structure { get; set; }
        public string? Description { get; set; }
        public string? Level { get; set; }
        public string? Category { get; set; }
        public string? ExampleThai { get; set; }
        public string? ExampleTrans { get; set; }
        public string? ExampleIPA { get; set; }
    }
}