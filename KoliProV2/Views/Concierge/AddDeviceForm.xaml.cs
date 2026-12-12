using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using System.Linq;
using KoliProV2.Models;

namespace KoliProV2.Views.Concierge
{
    public sealed partial class AddDeviceForm : UserControl
    {

        public Resident SelectedResident => ResidentComboBox.SelectedItem as Resident;
        public string DeviceName => DeviceNameBox.Text?.Trim();
        public string DeviceBrand => BrandBox.Text?.Trim();
        public string DeviceColor => ColorBox.Text?.Trim();

        public AddDeviceForm()
        {
            this.InitializeComponent();
        }


        public void SetResidents(IEnumerable<Resident> residents)
        {
            ResidentComboBox.ItemsSource = residents.OrderBy(r => r.FullName).ToList();
        }
    }
}