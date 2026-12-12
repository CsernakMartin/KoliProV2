using KoliProV2.Models;
using KoliProV2.ViewModels.Admin;
using Microsoft.Extensions.DependencyInjection;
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
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

namespace KoliProV2.Views.Admin
{

    public sealed partial class ResidentsPage : Page
    {
        public ResidentsViewModel ViewModel { get; }

        public ResidentsPage()
        {
            InitializeComponent();

            this.ViewModel = App.Current.Services.GetService<ResidentsViewModel>();

            this.DataContext = ViewModel;
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (ViewModel != null) { 
                await ViewModel.LoadResidentsAsync();
            }

        }

        private void ResidentsGrid_DoubleTapped(object sender, Microsoft.UI.Xaml.Input.DoubleTappedRoutedEventArgs e)
        {
            if (ResidentsGrid.SelectedItem is Resident selectedResident)
            {
                ViewModel.OpenEditResidentDialogCommand.Execute(selectedResident);
            }
        }
        private void ResidentsGrid_RightTapped(object sender, Microsoft.UI.Xaml.Input.RightTappedRoutedEventArgs e)
        {
            if ((e.OriginalSource as FrameworkElement)?.DataContext is Resident clickedResident)
            {
                ResidentsGrid.SelectedItem = clickedResident;
            }
        }

    }
}
