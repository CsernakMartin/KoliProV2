using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls;
using System;
using Windows.Storage;

namespace KoliProV2.Views.Setup
{
    public sealed partial class SupabaseSetupPage : Page
    {
        private Services.ISecretStorageService? _secretService;

        public SupabaseSetupPage()
        {
            this.InitializeComponent();

            if (Application.Current is App app && app.Services != null)
            {
                _secretService = app.Services.GetService(typeof(Services.ISecretStorageService)) as Services.ISecretStorageService;
            }
        }

        private async void Page_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (ApplicationData.Current.LocalSettings.Values.TryGetValue("SupabaseUrl", out var url))
            {
                UrlBox.Text = url as string ?? string.Empty;
            }

            if (_secretService != null)
            {
                var key = await _secretService.RetrieveSupabaseKeyAsync();
                // keep key hidden; could update UI status if desired
            }
        }

        private async void SaveButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var url = UrlBox.Text?.Trim() ?? string.Empty;
            var key = KeyBox.Password ?? string.Empty;

            if (!string.IsNullOrEmpty(url))
            {
                ApplicationData.Current.LocalSettings.Values["SupabaseUrl"] = url;
            }

            if (!string.IsNullOrEmpty(key) && _secretService != null)
            {
                await _secretService.StoreSupabaseKeyAsync(key);
            }

            this.Frame?.Navigate(typeof(KoliProV2.Views.Auth.Login.LoginPage));
        }

        private void CancelButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            string message = "Supabase configuration is required to use this application.";
            this.Frame?.Navigate(typeof(KoliProV2.Views.Common.ErrorPage), message);
        }
    }
}
