using KoliProV2.Views.Auth.Login;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
 using KoliProV2.Services;

namespace KoliProV2.Views.Concierge
{
    public sealed partial class ConciergeShellPage : Page
    {
        public ConciergeShellPage()
        {
            this.InitializeComponent();
            this.Loaded += ConciergeShellPage_Loaded;

            ConciergeNavView.SelectedItem = ConciergeNavView.MenuItems[1];

            ContentFrame.Navigate(typeof(GuestBookPage));
        }

        private void ConciergeShellPage_Loaded(object sender, RoutedEventArgs e)
        {
            KoliProV2.Services.DialogService.MainXamlRoot = this.XamlRoot;

            SetCurrentUserName();
        }

        private void SetCurrentUserName()
        {
            if (Application.Current is App app)
            {

                var authService = app.Services?.GetService(typeof(KoliProV2.Services.IAuthService)) as KoliProV2.Services.IAuthService;

                if (authService != null && authService.CurrentUser != null)
                {
                    CurrentUserName.Text = authService.CurrentUser.Username;
                }
                else
                {
                    CurrentUserName.Text = "Ismeretlen portás";
                }
            }
        }

        private void ConciergeNavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.InvokedItemContainer != null)
            {
                string tag = args.InvokedItemContainer.Tag?.ToString();

                switch (tag)
                {
                    case "keys":
                         ContentFrame.Navigate(typeof(RoomOccupancyPage));
                        break;

                    case "guests":
                        ContentFrame.Navigate(typeof(GuestBookPage));
                        break;

                    case "maintenance":
                        ContentFrame.Navigate(typeof(IssueReportPage));
                        break;

                    case "settings":
                        ContentFrame.Navigate(typeof(SettingsPage));
                        break;
                    case "devices":
                        ContentFrame.Navigate(typeof(ElectronicDevicesPage));
                        break;

                    case "logout":
                        this.Frame.Navigate(typeof(LoginPage));
                        break;
                }
            }
        }
    }
}