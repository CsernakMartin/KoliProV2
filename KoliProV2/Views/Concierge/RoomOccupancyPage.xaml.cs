using KoliProV2.ViewModels.Concierge;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System; 

namespace KoliProV2.Views.Concierge
{
    public sealed partial class RoomOccupancyPage : Page
    {
        public RoomOccupancyViewModel ViewModel { get; private set; }

        public RoomOccupancyPage()
        {
            this.InitializeComponent();

            if (Application.Current is App app && app.Services != null)
            {
                ViewModel = app.Services.GetService(typeof(RoomOccupancyViewModel)) as RoomOccupancyViewModel;
            }

            if (ViewModel == null)
            {
                throw new Exception("Kritikus Hiba: A RoomOccupancyViewModel nem lett regisztrálva az App.xaml.cs-ben!");
            }
        }

        private void Page_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            ViewModel.LoadDataCommand.Execute(null);
        }

        private void RoomsGridView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is RoomCardItem clickedCard)
            {
                ViewModel.OpenRoomDetailsCommand.Execute(clickedCard);
            }
        }
    }
}