using KoliProV2.ViewModels.Concierge;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;

namespace KoliProV2.Views.Concierge
{
    public sealed partial class ElectronicDevicesPage : Page
    {
        public ElectronicDevicesViewModel ViewModel { get; }

        public ElectronicDevicesPage()
        {
            this.InitializeComponent();

            ViewModel = App.Current.Services.GetService<ElectronicDevicesViewModel>();
        }
    }
}