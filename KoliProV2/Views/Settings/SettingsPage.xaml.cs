using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;
using Windows.Storage;

namespace KoliProV2.Views
{
    public sealed partial class SettingsPage : Page
    {
        public ViewModels.SettingsViewModel ViewModel { get; private set; }

        private bool _isInitializing = false;
        private Services.ISecretStorageService? _secretService;

        public SettingsPage()
        {
            this.InitializeComponent();

            if (Application.Current is App app && app.Services != null)
            {
                ViewModel = app.Services.GetService(typeof(ViewModels.SettingsViewModel)) as ViewModels.SettingsViewModel;
                _secretService = app.Services.GetService(typeof(Services.ISecretStorageService)) as Services.ISecretStorageService;
            }

            if (ViewModel == null)
            {
                throw new Exception("A SettingsViewModel nem lett regisztrálva!");
            }

            ViewModel.PropertyChanged += ViewModel_PropertyChanged;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            _isInitializing = true;

            ApplyTheme();
            ApplyFontSize();
            ApplyCompactMode();

            if (Application.Current is App app)
            {
                HighContrastToggle.IsOn = app.HighContrastDict != null;
            }

            // Load saved Supabase URL and key presence
            if (_secretService != null)
            {
                var key = await _secretService.RetrieveSupabaseKeyAsync();
                SupabaseStatusText.Text = string.IsNullOrEmpty(key) ? "Nincs beállítva" : "Kulcs beállítva";
            }

            if (ApplicationData.Current.LocalSettings.Values.TryGetValue("SupabaseUrl", out var url))
            {
                SupabaseUrlTextBox.Text = url as string ?? string.Empty;
            }

            _isInitializing = false;
        }

        private async void SaveSupabase_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var url = SupabaseUrlTextBox.Text?.Trim() ?? string.Empty;
                var key = SupabaseKeyBox.Password ?? string.Empty;

                if (!string.IsNullOrEmpty(url))
                {
                    ApplicationData.Current.LocalSettings.Values["SupabaseUrl"] = url;
                }

                if (!string.IsNullOrEmpty(key) && _secretService != null)
                {
                    await _secretService.StoreSupabaseKeyAsync(key);
                    SupabaseKeyBox.Password = string.Empty;
                    SupabaseStatusText.Text = "Kulcs beállítva";
                    // After saving the key, navigate to the login page so user can continue
                    this.Frame?.Navigate(typeof(KoliProV2.Views.Auth.Login.LoginPage));
                }
            }
            catch (Exception ex)
            {
                _ = (Application.Current as App)?.Services?.GetService(typeof(Services.ILoggingService)) is Services.ILoggingService logger
                    ? logger.LogErrorAsync("Failed saving Supabase config", ex)
                    : Task.CompletedTask;
            }
        }

        private async void RemoveSupabase_Click(object sender, RoutedEventArgs e)
        {
            if (_secretService != null)
            {
                await _secretService.RemoveSupabaseKeyAsync();
                SupabaseStatusText.Text = "Nincs beállítva";
            }
            ApplicationData.Current.LocalSettings.Values.Remove("SupabaseUrl");
            SupabaseUrlTextBox.Text = string.Empty;
        }

        private void RadioButtons_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyTheme();
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModel.FontSizeScale))
            {
                ApplyFontSize();
            }
            else if (e.PropertyName == nameof(ViewModel.IsCompactMode))
            {
                ApplyCompactMode();
            }
        }

        private void ApplyTheme()
        {
            if (this.XamlRoot?.Content is FrameworkElement rootElement)
            {
                rootElement.RequestedTheme = ViewModel.ThemeIndex switch
                {
                    1 => ElementTheme.Light,
                    2 => ElementTheme.Dark,
                    _ => ElementTheme.Default,
                };
            }
        }

        private void ApplyFontSize()
        {
            if (ViewModel == null) return;

            double scale = ViewModel.FontSizeScale / 14.0;

            Application.Current.Resources["CaptionTextBlockFontSize"] = 12.0 * scale;
            Application.Current.Resources["BodyTextBlockFontSize"] = 14.0 * scale;
            Application.Current.Resources["BodyStrongTextBlockFontSize"] = 14.0 * scale;
            Application.Current.Resources["SubtitleTextBlockFontSize"] = 20.0 * scale;
            Application.Current.Resources["TitleTextBlockFontSize"] = 28.0 * scale;
            Application.Current.Resources["ControlContentThemeFontSize"] = 14.0 * scale;

            if (this.XamlRoot?.Content is Frame rootFrame)
            {
                rootFrame.FontSize = ViewModel.FontSizeScale;
                var currentTheme = rootFrame.RequestedTheme;

                rootFrame.RequestedTheme = currentTheme == ElementTheme.Light ? ElementTheme.Dark : ElementTheme.Light;
                rootFrame.RequestedTheme = currentTheme;
            }
        }

        private void ApplyCompactMode()
        {
            if (ViewModel.IsCompactMode)
            {
                Application.Current.Resources["ListViewItemMinHeight"] = 24.0;
            }
            else
            {
                Application.Current.Resources["ListViewItemMinHeight"] = 40.0;
            }
        }

        private void HighContrastToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (_isInitializing) return;

            if (sender is ToggleSwitch ts && Application.Current is App app)
            {
                app.ToggleHighContrastMode(ts.IsOn);
            }
        }
    }
}
