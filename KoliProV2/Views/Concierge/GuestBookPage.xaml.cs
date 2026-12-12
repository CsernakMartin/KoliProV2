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
using KoliProV2.ViewModels.Concierge;
using Microsoft.Extensions.DependencyInjection;

namespace KoliProV2.Views.Concierge
{
    public sealed partial class GuestBookPage : Page
    {
        public GuestBookViewModel ViewModel { get; }

        public GuestBookPage()
        {
            this.InitializeComponent();

            this.ViewModel = App.Current.Services.GetService<GuestBookViewModel>();
            this.DataContext = ViewModel;
        }
        private void VisitsGrid_RightTapped(object sender, Microsoft.UI.Xaml.Input.RightTappedRoutedEventArgs e)
        {

            var clickedElement = e.OriginalSource as FrameworkElement;

            if (clickedElement?.DataContext is KoliProV2.Models.GuestVisit clickedVisit)
            {

                VisitsGrid.SelectedItem = clickedVisit;
            }
        }
    }
}