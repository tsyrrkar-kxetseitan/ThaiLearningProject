using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ThaiLearning.Client
{
    public static class SettingsManager
    {
        private static readonly string SettingsFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ThaiLearning",
            "settings.json"
        );

        private static Dictionary<string, object> _settings = new();

        public static event EventHandler? SettingsChanged;

        static SettingsManager()
        {
            LoadSettings();
        }

        private static void LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json = File.ReadAllText(SettingsFile);
                    var loaded = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                    if (loaded != null)
                        _settings = loaded;
                }
            }
            catch { }
        }

        private static void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
                string json = JsonSerializer.Serialize(_settings);
                File.WriteAllText(SettingsFile, json);
            }
            catch { }
        }

        private static T GetValue<T>(string key, T defaultValue)
        {
            if (_settings.TryGetValue(key, out var val))
            {
                if (val is JsonElement je)
                {
                    if (typeof(T) == typeof(double)) return (T)(object)je.GetDouble();
                    if (typeof(T) == typeof(string)) return (T)(object)je.GetString()!;
                }
                return (T)Convert.ChangeType(val, typeof(T));
            }
            return defaultValue;
        }

        private static void SetValue<T>(string key, T value)
        {
            if (value == null) return;
            _settings[key] = value;
            SaveSettings();
        }

        public static string Theme
        {
            get => GetValue("AppTheme", "Dark");
            set
            {
                SetValue("AppTheme", value);
                ApplyTheme();
                SettingsChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static string ThaiFontFamily
        {
            get => GetValue("ThaiFontFamily", "Leelawadee UI");
            set
            {
                SetValue("ThaiFontFamily", value);
                ApplyFonts();
                SettingsChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static double ThaiFontSize
        {
            get => GetValue("ThaiFontSize", 18.0);
            set
            {
                SetValue("ThaiFontSize", value);
                ApplyFonts();
                SettingsChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static void Initialize()
        {
            ApplyTheme();
            ApplyFonts();
        }

        public static void ApplyTheme()
        {
            if (MainWindow.Instance != null && MainWindow.Instance.Content is FrameworkElement rootElement)
            {
                rootElement.RequestedTheme = Theme == "Light" ? ElementTheme.Light : ElementTheme.Dark;
            }
        }

        private static void ApplyFonts()
        {
            Application.Current.Resources["ThaiFontFamily"] = new FontFamily(ThaiFontFamily);
            Application.Current.Resources["ThaiFontSize"] = ThaiFontSize;
        }
    }
}
