using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using KoliProV2.Models;
using KoliProV2.ViewModels.Admin;
using Microsoft.Extensions.DependencyInjection;

namespace KoliProV2.Views.Admin
{
    public sealed partial class FloorPlanPage : Page
    {
        public FloorPlanViewModel ViewModel { get; }

        public FloorPlanPage()
        {
            this.InitializeComponent();
            this.ViewModel = App.Current.Services.GetService<FloorPlanViewModel>();
            this.DataContext = ViewModel;
        }

        private void Room_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is Room clickedRoom)
            {
                ViewModel.RoomClickedCommand.Execute(clickedRoom);
            }
        }
    }
}