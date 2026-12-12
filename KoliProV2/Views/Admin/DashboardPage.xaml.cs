using KoliProV2.ViewModels.Admin;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace KoliProV2.Views.Admin
{
    public sealed partial class DashboardPage : Page
    {
        public DashboardViewModel ViewModel { get; private set; }

        public DashboardPage()
        {
            this.InitializeComponent();

            if (Application.Current is App app && app.Services != null)
            {
                ViewModel = app.Services.GetService(typeof(DashboardViewModel)) as DashboardViewModel;
            }

            if (ViewModel == null)
            {
                throw new Exception("Kritikus Hiba: A DashboardViewModel nem lett regisztrálva az App.xaml.cs-ben!");
            }
        }
        private void UnbanMenuItem_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var menuItem = sender as MenuFlyoutItem;

            if (menuItem?.DataContext is KoliProV2.Models.Guest guest)
            {
                ViewModel.UnbanGuestCommand.Execute(guest);
            }
        }
        private void CheckoutMenuItem_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var menuItem = sender as MenuFlyoutItem;
            if (menuItem?.DataContext is KoliProV2.Models.GuestVisit visit)
            {
                ViewModel.CheckoutGuestCommand.Execute(visit);
            }
        }
    }
}