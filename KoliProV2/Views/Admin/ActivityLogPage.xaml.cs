using KoliProV2.ViewModels.Admin;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace KoliProV2.Views.Admin
{
    public sealed partial class ActivityLogPage : Page
    {
        public ActivityLogViewModel ViewModel { get; private set; }

        public ActivityLogPage()
        {
            this.InitializeComponent();

            if (Application.Current is App app && app.Services != null)
            {
                ViewModel = app.Services.GetService(typeof(ActivityLogViewModel)) as ActivityLogViewModel;
            }

            if (ViewModel == null)
            {
                throw new Exception("Kritikus Hiba: Az ActivityLogViewModel nem lett regisztrálva!");
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ViewModel.LoadLogsCommand.Execute(null);
        }

        private void LogsGrid_RightTapped(object sender, Microsoft.UI.Xaml.Input.RightTappedRoutedEventArgs e)
        {
            var clickedElement = e.OriginalSource as FrameworkElement;

            if (clickedElement?.DataContext is KoliProV2.Models.GlobalActivityItem clickedItem)
            {
                LogsGrid.SelectedItem = clickedItem;
            }
        }
    }
}