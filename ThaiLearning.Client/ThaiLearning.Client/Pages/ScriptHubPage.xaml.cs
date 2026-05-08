using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Threading.Tasks;
using System.Net.Http;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage.Streams;
using System.Runtime.InteropServices.WindowsRuntime;

namespace ThaiLearning.Client.Pages
{
    public sealed partial class ScriptHubPage : Page
    {
        private const string ScriptServiceUrl = "https://localhost:44324/ScriptService.asmx";
        private string _currentCategory = "cons";
        private ScriptDisplayItem? _selectedItem;
        private MediaPlayer _player;
        private static readonly HttpClient _httpClient = new HttpClient();

        // Color brushes for consonant classes
        private static readonly SolidColorBrush MidBrush = new(Windows.UI.Color.FromArgb(255, 45, 95, 138));
        private static readonly SolidColorBrush HighBrush = new(Windows.UI.Color.FromArgb(255, 45, 138, 95));
        private static readonly SolidColorBrush LowBrush = new(Windows.UI.Color.FromArgb(255, 138, 95, 45));
        private static readonly SolidColorBrush DefaultBrush = new(Windows.UI.Color.FromArgb(255, 60, 60, 80));
        private static readonly SolidColorBrush ToneMarkBrush = new(Windows.UI.Color.FromArgb(255, 100, 60, 120));

        // Thai names for vowels (for TTS pronunciation)
        private static readonly Dictionary<string, string> VowelThaiNames = new()
        {
            { "Sara A", "สระอะ" }, { "Sara Aa", "สระอา" },
            { "Sara I", "สระอิ" }, { "Sara Ii", "สระอี" },
            { "Sara Ue", "สระอึ" }, { "Sara Uue", "สระอือ" },
            { "Sara U", "สระอุ" }, { "Sara Uu", "สระอู" },
            { "Sara E", "สระเอ" }, { "Sara Ae", "สระแอ" },
            { "Sara O", "สระโอ" },
            { "Sara Ai Maimuan", "สระใอ" }, { "Sara Ai Maimalai", "สระไอ" },
            { "Sara Am", "สระอำ" },
            { "Sara Ia", "สระเอีย" }, { "Sara Uea", "สระเอือ" }, { "Sara Ua", "สระอัว" },
            { "Rue", "ฤ" }, { "Ruue", "ฤๅ" },
        };

        // Thai names for tone marks
        private static readonly Dictionary<string, string> ToneMarkThaiNames = new()
        {
            { "Mai Ek", "ไม้เอก" }, { "Mai Tho", "ไม้โท" },
            { "Mai Tri", "ไม้ตรี" }, { "Mai Chattawa", "ไม้จัตวา" },
        };

        public ScriptHubPage()
        {
            this.InitializeComponent();
            this.Loaded += ScriptHubPage_Loaded;
            _player = new MediaPlayer();
        }

        private async void ScriptHubPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private async void Category_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb)
            {
                string tag = rb.Tag?.ToString() ?? "cons";
                _currentCategory = tag;
                if (ClassLegend != null)
                    ClassLegend.Visibility = (tag == "cons") ? Visibility.Visible : Visibility.Collapsed;

                // Show tone rules image instead of grid
                if (ToneRulesPanel != null && ItemsGrid != null)
                {
                    if (tag == "toner")
                    {
                        ToneRulesPanel.Visibility = Visibility.Visible;
                        ItemsGrid.Visibility = Visibility.Collapsed;
                        if (DetailPanel != null) DetailPanel.Visibility = Visibility.Collapsed;
                        return; // Don't load data for tone rules
                    }
                    else
                    {
                        ToneRulesPanel.Visibility = Visibility.Collapsed;
                        ItemsGrid.Visibility = Visibility.Visible;
                    }
                }

                if (this.XamlRoot != null && ItemsGrid != null)
                    await LoadDataAsync();
            }
        }

        private async Task LoadDataAsync()
        {
            string methodName;
            XElement body;
            string nsStr = "http://thai-learning.local/";
            switch (_currentCategory)
            {
                case "cons": methodName = "GetConsonants"; break;
                case "vow": methodName = "GetVowels"; break;
                case "tonem": methodName = "GetToneMarks"; break;
                default: return;
            }
            body = new XElement(XName.Get(methodName, nsStr));

            try
            {
                var doc = await SoapClient.CallAsync(ScriptServiceUrl,
                    $"http://thai-learning.local/{methodName}", body);

                var items = new List<ScriptDisplayItem>();
                switch (_currentCategory)
                {
                    case "cons":
                        items = doc.Descendants(XName.Get("Consonant", nsStr))
                            .Select(c => new ScriptDisplayItem
                            {
                                Symbol = c.Element(XName.Get("Symbol", nsStr))?.Value ?? "",
                                Name = c.Element(XName.Get("Name", nsStr))?.Value ?? "",
                                Class = c.Element(XName.Get("Class", nsStr))?.Value ?? "",
                                Sound = c.Element(XName.Get("Sound", nsStr))?.Value ?? "",
                                IPA = c.Element(XName.Get("IPA", nsStr))?.Value ?? "",
                                Meaning = c.Element(XName.Get("Meaning", nsStr))?.Value ?? "",
                                SubLabel = c.Element(XName.Get("Class", nsStr))?.Value ?? "",
                                ThaiTTSText = c.Element(XName.Get("Name", nsStr))?.Value ?? "",
                                ClassBrush = GetClassBrush(c.Element(XName.Get("Class", nsStr))?.Value)
                            }).ToList();
                        break;
                    case "vow":
                        items = doc.Descendants(XName.Get("Vowel", nsStr))
                            .Select(v =>
                            {
                                string name = v.Element(XName.Get("Name", nsStr))?.Value ?? "";
                                string symbol = v.Element(XName.Get("Symbol", nsStr))?.Value ?? "";
                                // Get Thai name for TTS
                                string thaiTts = symbol; // fallback to symbol
                                if (VowelThaiNames.TryGetValue(name, out string? thaiName))
                                    thaiTts = thaiName;

                                return new ScriptDisplayItem
                                {
                                    Symbol = symbol,
                                    Name = name,
                                    Sound = v.Element(XName.Get("IPA", nsStr))?.Value ?? "",
                                    IPA = v.Element(XName.Get("IPA", nsStr))?.Value ?? "",
                                    Class = v.Element(XName.Get("Type", nsStr))?.Value ?? "",
                                    SubLabel = v.Element(XName.Get("Length", nsStr))?.Value ?? "",
                                    Meaning = v.Element(XName.Get("Type", nsStr))?.Value + " / " +
                                              v.Element(XName.Get("Length", nsStr))?.Value,
                                    ThaiTTSText = thaiTts,
                                    ClassBrush = DefaultBrush
                                };
                            }).ToList();
                        break;
                    case "tonem":
                        items = doc.Descendants(XName.Get("ToneMark", nsStr))
                            .Select(m =>
                            {
                                string name = m.Element(XName.Get("Name", nsStr))?.Value ?? "";
                                string thaiTts = name;
                                if (ToneMarkThaiNames.TryGetValue(name, out string? thaiName))
                                    thaiTts = thaiName;

                                return new ScriptDisplayItem
                                {
                                    Symbol = m.Element(XName.Get("Symbol", nsStr))?.Value ?? "",
                                    Name = name,
                                    Sound = m.Element(XName.Get("ToneName", nsStr))?.Value ?? "",
                                    IPA = "",
                                    SubLabel = m.Element(XName.Get("ToneName", nsStr))?.Value ?? "",
                                    Meaning = "Tone: " + (m.Element(XName.Get("ToneName", nsStr))?.Value ?? ""),
                                    ThaiTTSText = thaiTts,
                                    ClassBrush = ToneMarkBrush
                                };
                            }).ToList();
                        break;
                }
                ItemsGrid.ItemsSource = items;
                DetailPanel.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                if (this.XamlRoot != null)
                {
                    try
                    {
                        await new ContentDialog { Title = "Connection Error",
                            Content = "Could not load data. Make sure the Web Service is running.\n\n" + ex.Message,
                            CloseButtonText = "OK", XamlRoot = this.XamlRoot }.ShowAsync();
                    }
                    catch { }
                }
            }
        }

        private static SolidColorBrush GetClassBrush(string? cls) => cls switch
        {
            "Mid" => MidBrush, "High" => HighBrush, "Low" => LowBrush, _ => DefaultBrush
        };

        private void Item_Click(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is ScriptDisplayItem item)
            {
                _selectedItem = item;
                DetailSymbol.Text = item.Symbol;
                DetailName.Text = item.Name;
                DetailIPA.Text = string.IsNullOrEmpty(item.IPA) ? "" : $"/{item.IPA}/";
                DetailExtra.Text = item.Meaning;
                DetailPanel.Visibility = Visibility.Visible;
            }
        }

        private async void PlaySound_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null) return;
            try
            {
                PlaySoundBtn.IsEnabled = false;
                PlaySoundBtn.Content = "🔊 ...";

                // Use the ThaiTTSText which is proper Thai for all categories
                string text = _selectedItem.ThaiTTSText;
                if (string.IsNullOrWhiteSpace(text))
                    text = _selectedItem.Symbol;

                string ttsUrl = $"https://translate.google.com/translate_tts?ie=UTF-8&client=tw-ob&tl=th&q={Uri.EscapeDataString(text)}";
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
                PlaySoundBtn.IsEnabled = true;
                PlaySoundBtn.Content = "🔊 Play";
            }
        }

        private void Card_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border)
            {
                border.Opacity = 0.8;
                border.Translation = new System.Numerics.Vector3(0, -2, 0);
            }
        }

        private void Card_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border)
            {
                border.Opacity = 1.0;
                border.Translation = new System.Numerics.Vector3(0, 0, 0);
            }
        }
    }

    public class ScriptDisplayItem
    {
        public string Symbol { get; set; } = "";
        public string Name { get; set; } = "";
        public string Class { get; set; } = "";
        public string Sound { get; set; } = "";
        public string IPA { get; set; } = "";
        public string Meaning { get; set; } = "";
        public string SubLabel { get; set; } = "";
        public string ThaiTTSText { get; set; } = ""; // Always Thai text for Google TTS
        public SolidColorBrush ClassBrush { get; set; } = new(Windows.UI.Color.FromArgb(255, 60, 60, 80));
    }
}