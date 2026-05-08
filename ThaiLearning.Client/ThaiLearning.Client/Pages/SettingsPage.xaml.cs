using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace ThaiLearning.Client.Pages
{
    public sealed partial class SettingsPage : Page
    {
        private bool _isInitializing = true;

        public SettingsPage()
        {
            this.InitializeComponent();
            LoadCurrentSettings();
            _isInitializing = false;
        }

        private void LoadCurrentSettings()
        {
            // Theme
            ThemeSwitch.IsOn = SettingsManager.Theme == "Light";

            // Font Family
            string currentFont = SettingsManager.ThaiFontFamily;
            for (int i = 0; i < FontFamilyCombo.Items.Count; i++)
            {
                if (FontFamilyCombo.Items[i] is ComboBoxItem item && 
                    item.Content.ToString().StartsWith(currentFont.Split(' ')[0]))
                {
                    FontFamilyCombo.SelectedIndex = i;
                    break;
                }
            }
            if (FontFamilyCombo.SelectedIndex == -1) FontFamilyCombo.SelectedIndex = 0;

            // Font Size
            FontSizeSlider.Value = SettingsManager.ThaiFontSize;
            FontSizeDisplay.Text = $"{SettingsManager.ThaiFontSize} px";
        }

        private void ThemeSwitch_Toggled(object sender, RoutedEventArgs e)
        {
            if (_isInitializing) return;
            SettingsManager.Theme = ThemeSwitch.IsOn ? "Light" : "Dark";
        }

        private void FontFamilyCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing) return;
            if (FontFamilyCombo.SelectedItem is ComboBoxItem item)
            {
                string fontName = item.Content.ToString() ?? "Leelawadee UI";
                if (fontName.Contains("(")) fontName = fontName.Substring(0, fontName.IndexOf("(")).Trim();
                SettingsManager.ThaiFontFamily = fontName;
            }
        }

        private void FontSizeSlider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            if (FontSizeDisplay != null)
                FontSizeDisplay.Text = $"{e.NewValue} px";

            if (_isInitializing) return;
            SettingsManager.ThaiFontSize = e.NewValue;
        }
    }
}
