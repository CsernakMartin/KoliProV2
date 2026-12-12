using KoliProV2.Models;
using KoliProV2.ViewModels.Concierge;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace KoliProV2.Views.Concierge
{
    public sealed partial class RoomDetailsForm : UserControl
    {
        public RoomCardItem Card { get; }
        private readonly RoomOccupancyViewModel _viewModel;

        public RoomDetailsForm(RoomCardItem card, RoomOccupancyViewModel viewModel)
        {
            this.InitializeComponent();
            Card = card;
            _viewModel = viewModel;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Visibility = Visibility.Collapsed;

            string name = NewNameTextBox.Text?.Trim();
            string roomStr = NewRoomTextBox.Text?.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(roomStr) || !int.TryParse(roomStr, out int roomNumber))
            {
                ErrorText.Text = "Kérlek add meg a nevet és egy érvényes (számos) szobaszámot!";
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            ((Button)sender).IsEnabled = false;

            await _viewModel.AddPersonToRoomAsync(Card, name, roomNumber);

            NewNameTextBox.Text = string.Empty;
            NewRoomTextBox.Text = string.Empty;
            ((Button)sender).IsEnabled = true;
        }

        private async void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is RoomUsageLog logToRemove)
            {
                btn.IsEnabled = false; 
                await _viewModel.RemovePersonFromRoomAsync(Card, logToRemove);
            }
        }
    }
}