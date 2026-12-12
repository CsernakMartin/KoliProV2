using Microsoft.UI.Xaml.Controls;
using Microsoft.Extensions.DependencyInjection;
using KoliProV2.ViewModels.Admin;
using KoliProV2.Views.Auth.Login;
using KoliProV2.Models;
using System.Windows;
using System;
using Microsoft.UI.Xaml;

namespace KoliProV2.Views.Admin
{
    public sealed partial class AdminShellPage : Page
    {
        public AdminShellViewModel ViewModel { get; }

        public AdminShellPage()
        {
            this.InitializeComponent();

            this.ViewModel = App.Current.Services.GetService<AdminShellViewModel>();


            this.Loaded += AdminShellPage_Loaded;
        }

        private void AdminShellPage_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            KoliProV2.Services.DialogService.MainXamlRoot = this.XamlRoot;

            if (ContentFrame.Content == null)
            {

                AdminNav.SelectedItem = AdminNav.MenuItems[0];

                ContentFrame.Navigate(typeof(DashboardPage));
            }
        }


        private void AdminNav_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.IsSettingsInvoked)
            {
                ViewModel.UpdateHeader("settings");
                // ContentFrame.Navigate(typeof(SettingsPage));
                return;
            }

            var tag = args.InvokedItemContainer.Tag?.ToString();
            if (string.IsNullOrEmpty(tag)) return;


            ViewModel.UpdateHeader(tag);

            switch (tag)
            {
                case "dashboard":
                    ContentFrame.Navigate(typeof(DashboardPage));
                    break;
                case "users":
                    ContentFrame.Navigate(typeof(ResidentsPage));
                    break;
                case "rooms":
                    ContentFrame.Navigate(typeof(FloorPlanPage));
                    break;
                case "activity_log":
                    ContentFrame.Navigate(typeof(Views.Admin.ActivityLogPage));
                    break;
                case "settings":
                    ContentFrame.Navigate(typeof(Views.SettingsPage));
                    break;
                case "calendar":
                    ContentFrame.Navigate(typeof(Views.Admin.EventCalendarPage));
                    break;
                case "finance":
                    ContentFrame.Navigate(typeof(FinancePage));
                    break;
                case "logout":
                    this.Frame.Navigate(typeof(LoginPage));
                    break;
            }
        }
    }
}