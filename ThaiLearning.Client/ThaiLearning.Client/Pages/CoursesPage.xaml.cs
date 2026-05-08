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
    public sealed partial class CoursesPage : Page
    {
        private const string CoursesServiceUrl = "https://localhost:44324/CoursesService.asmx";
        private static readonly XNamespace ns = "http://thai-learning.local/";
        private static readonly HttpClient _httpClient = new HttpClient();
        private MediaPlayer _player = new MediaPlayer();
        private string _currentThaiText = "";

        public CoursesPage()
        {
            this.InitializeComponent();
            this.Loaded += CoursesPage_Loaded;
        }

        private async void CoursesPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadCoursesAsync();
        }

        private async Task LoadCoursesAsync(string level = "", string topic = "")
        {
            try
            {
                XElement body;
                string soapAction;
                if (string.IsNullOrEmpty(level) && string.IsNullOrEmpty(topic))
                {
                    body = new XElement(XName.Get("GetAllCourses", ns.NamespaceName));
                    soapAction = "http://thai-learning.local/GetAllCourses";
                }
                else
                {
                    body = new XElement(XName.Get("GetFilteredCourses", ns.NamespaceName),
                        new XElement(ns + "level", level),
                        new XElement(ns + "topic", topic));
                    soapAction = "http://thai-learning.local/GetFilteredCourses";
                }

                var doc = await SoapClient.CallAsync(CoursesServiceUrl, soapAction, body);

                var courses = doc.Descendants(ns + "Course")
                    .Select(c => new CourseDisplay
                    {
                        Title = c.Element(ns + "Title")?.Value,
                        Level = c.Element(ns + "Level")?.Value,
                        Topic = c.Element(ns + "Topic")?.Value,
                        ThaiText = c.Element(ns + "ThaiText")?.Value,
                        EnglishText = c.Element(ns + "EnglishText")?.Value,
                        Vocabulary = c.Element(ns + "Vocabulary")?.Value
                    }).ToList();
                CourseList.ItemsSource = courses;
            }
            catch (Exception ex)
            {
                await ShowErrorAsync("Error: " + ex.Message);
            }
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            string level = (LevelFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";
            string topic = (TopicFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";
            _ = LoadCoursesAsync(level, topic);
        }

        private void CourseList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count == 0) { DetailBorder.Visibility = Visibility.Collapsed; return; }
            if (e.AddedItems[0] is CourseDisplay c)
            {
                DetailTitle.Text = c.Title;
                DetailThaiText.Text = c.ThaiText;
                DetailEnglishText.Text = c.EnglishText;
                DetailVocabulary.Text = c.Vocabulary ?? "";
                _currentThaiText = c.ThaiText ?? "";
                DetailBorder.Visibility = Visibility.Visible;
                if (MainWindow.CurrentUser != null) MainWindow.CurrentUser.TextsRead++;
            }
        }

        private async void PlayCourse_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentThaiText)) return;
            try
            {
                PlayCourseBtn.IsEnabled = false;
                PlayCourseBtn.Content = "🔊 Playing...";

                // Google TTS has a ~200 char limit, so take first sentence
                string text = _currentThaiText;
                if (text.Length > 180)
                    text = text.Substring(0, 180);

                string ttsUrl = $"https://translate.google.com/translate_tts?ie=UTF-8&client=tw-ob&tl=th&q={Uri.EscapeDataString(text)}";
                var audioBytes = await _httpClient.GetByteArrayAsync(ttsUrl);
                var stream = new InMemoryRandomAccessStream();
                await stream.WriteAsync(audioBytes.AsBuffer());
                stream.Seek(0);
                _player.Source = MediaSource.CreateFromStream(stream, "audio/mpeg");
                _player.Play();
                await Task.Delay(3000);
            }
            catch { }
            finally
            {
                PlayCourseBtn.IsEnabled = true;
                PlayCourseBtn.Content = "🔊 Play Thai";
            }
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

    public class CourseDisplay
    {
        public string? Title { get; set; }
        public string? Level { get; set; }
        public string? Topic { get; set; }
        public string? ThaiText { get; set; }
        public string? EnglishText { get; set; }
        public string? Vocabulary { get; set; }
    }
}