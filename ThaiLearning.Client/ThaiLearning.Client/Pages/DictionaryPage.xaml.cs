using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage.Streams;
using System.Runtime.InteropServices.WindowsRuntime;

namespace ThaiLearning.Client.Pages
{
    public sealed partial class DictionaryPage : Page
    {
        // Direct HTTP client with short timeout — NO SOAP
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        private static bool _isDialogOpen = false;
        private MediaPlayer _player = new MediaPlayer();

        public DictionaryPage()
        {
            this.InitializeComponent();
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchBox?.Text?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(query)) return;

            string dir = DirectionBox.SelectedIndex == 0 ? "en-th" : "th-en";
            var displayList = new ObservableCollection<DictDisplayItem>();

            try
            {
                // Call MyMemory Translation API directly — no SOAP, no middleware
                string langPair = dir == "en-th" ? "en|th" : "th|en";
                string apiUrl = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(query)}&langpair={Uri.EscapeDataString(langPair)}";

                string json = await _http.GetStringAsync(apiUrl);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                // Main translation result
                if (root.TryGetProperty("responseData", out var responseData) &&
                    responseData.TryGetProperty("translatedText", out var translatedProp))
                {
                    string translated = translatedProp.GetString() ?? "";
                    if (!string.IsNullOrEmpty(translated) &&
                        !translated.Equals(query, StringComparison.OrdinalIgnoreCase) &&
                        !translated.StartsWith("NO QUERY SPECIFIED", StringComparison.OrdinalIgnoreCase) &&
                        !translated.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                    {
                        displayList.Add(new DictDisplayItem
                        {
                            Word = dir == "en-th" ? translated : query,
                            Translation = dir == "en-th" ? query : translated,
                            Definitions = $"{query}  →  {translated}",
                            PartOfSpeech = "🌐 Translation"
                        });
                    }
                }

                // Additional translation matches from the matches array
                if (root.TryGetProperty("matches", out var matches))
                {
                    int count = 0;
                    foreach (var match in matches.EnumerateArray())
                    {
                        if (count >= 10) break;

                        string seg = "", trans = "";
                        if (match.TryGetProperty("segment", out var segProp))
                            seg = segProp.GetString() ?? "";
                        if (match.TryGetProperty("translation", out var transProp))
                            trans = transProp.GetString() ?? "";

                        // Skip empty, identical, or warning entries
                        if (string.IsNullOrEmpty(seg) || string.IsNullOrEmpty(trans)) continue;
                        if (trans.Equals(seg, StringComparison.OrdinalIgnoreCase)) continue;
                        if (trans.StartsWith("MYMEMORY", StringComparison.OrdinalIgnoreCase)) continue;

                        string defText = $"{seg}  →  {trans}";
                        if (displayList.Any(d => d.Definitions == defText)) continue; // skip dupes

                        string quality = "";
                        if (match.TryGetProperty("quality", out var qProp))
                        {
                            string qStr = qProp.ToString();
                            if (!string.IsNullOrEmpty(qStr) && qStr != "0")
                                quality = $"Quality: {qStr}";
                        }

                        displayList.Add(new DictDisplayItem
                        {
                            Word = dir == "en-th" ? trans : seg,
                            Translation = dir == "en-th" ? seg : trans,
                            Definitions = defText,
                            PartOfSpeech = string.IsNullOrEmpty(quality) ? "Translation Match" : quality
                        });
                        count++;
                    }
                }

                if (displayList.Count == 0)
                {
                    await ShowErrorAsync($"No translation found for '{query}'. Try a different word.");
                    return;
                }

                ResultsList.ItemsSource = displayList;

                // Track stats
                if (MainWindow.CurrentUser != null)
                    MainWindow.CurrentUser.WordsSearched++;
            }
            catch (TaskCanceledException)
            {
                await ShowErrorAsync("Translation timed out. Please check your internet connection and try again.");
            }
            catch (HttpRequestException ex)
            {
                await ShowErrorAsync($"Network error: {ex.Message}\n\nPlease check your internet connection.");
            }
            catch (Exception ex)
            {
                await ShowErrorAsync($"Error: {ex.Message}");
            }
        }

        private async Task ShowErrorAsync(string msg)
        {
            if (this.XamlRoot == null || _isDialogOpen) return;
            _isDialogOpen = true;
            try
            {
                await new ContentDialog
                {
                    Title = "📖 Dictionary",
                    Content = msg,
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                }.ShowAsync();
            }
            catch { }
            finally { _isDialogOpen = false; }
        }

        private async void PlayWord_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string word && !string.IsNullOrEmpty(word))
            {
                try
                {
                    btn.IsEnabled = false;
                    btn.Content = "⏳";
                    string ttsUrl = $"https://translate.google.com/translate_tts?ie=UTF-8&client=tw-ob&tl=th&q={Uri.EscapeDataString(word)}";
                    var audioBytes = await _http.GetByteArrayAsync(ttsUrl);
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
                    btn.IsEnabled = true;
                    btn.Content = "🔊";
                }
            }
        }
    }

    public class DictDisplayItem
    {
        public string Word { get; set; } = "";
        public string Translation { get; set; } = "";
        public string IPA { get; set; } = "";
        public string Definitions { get; set; } = "";
        public string PartOfSpeech { get; set; } = "";
    }
}