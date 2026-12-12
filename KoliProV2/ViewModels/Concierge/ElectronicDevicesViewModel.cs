using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using KoliProV2.Views.Concierge;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace KoliProV2.ViewModels.Concierge
{
    public partial class ElectronicDevicesViewModel : ObservableObject
    {
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private ObservableCollection<ElectronicDevice> _devices = new();

        [ObservableProperty]
        private ObservableCollection<ElectronicDevice> _filteredDevices = new();

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    ApplyFilter(); 
                }
            }
        }

        public ElectronicDevicesViewModel(IAuthService authService, IDialogService dialogService)
        {
            _authService = authService;
            _dialogService = dialogService;

            _ = LoadDevicesAsync();
        }

        [RelayCommand]
        public async Task LoadDevicesAsync()
        {
            IsLoading = true;
            try
            {
                var devicesTask = _authService.Db.Table<ElectronicDevice>().Get();
                var residentsTask = _authService.Db.Table<Resident>().Get();

                await Task.WhenAll(devicesTask, residentsTask);

                var allDevices = devicesTask.Result.Models;
                var allResidents = residentsTask.Result.Models;

                foreach (var device in allDevices)
                {
                    device.Owner = allResidents.FirstOrDefault(r => r.Id == device.ResidentId);
                }

                var sortedDevices = allDevices.OrderByDescending(d => d.RegisteredAt).ToList();

                Devices = new ObservableCollection<ElectronicDevice>(sortedDevices);
                FilteredDevices = new ObservableCollection<ElectronicDevice>(sortedDevices);
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba", ex.Message, "OK");
            }
            finally { IsLoading = false; }
        }

        private void ApplyFilter()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {

                FilteredDevices = new ObservableCollection<ElectronicDevice>(Devices);
                return;
            }

            var query = SearchText.ToLowerInvariant(); 

            var filteredList = Devices.Where(d =>
                (d.Owner?.FullName?.ToLowerInvariant().Contains(query) == true) ||
                (d.Owner?.RoomNumber.ToString().Contains(query) == true) ||
                (d.DeviceName?.ToLowerInvariant().Contains(query) == true) ||
                (d.Brand?.ToLowerInvariant().Contains(query) == true)
            ).ToList();

            FilteredDevices = new ObservableCollection<ElectronicDevice>(filteredList);
        }

        [RelayCommand]
        public async Task OpenAddDeviceDialogAsync()
        {
            IsLoading = true;
            try
            {
                var residentsResponse = await _authService.Db.Table<Resident>().Get();

                var form = new AddDeviceForm();
                form.SetResidents(residentsResponse.Models);

                var result = await _dialogService.ShowAsync("Új eszköz bejelentése", form, "Mentés");

                if (result == ContentDialogResult.Primary)
                {
                    if (form.SelectedResident == null)
                    {
                        await _dialogService.ShowAsync("Hiba", "Kötelező kiválasztani egy lakót!", "OK");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(form.DeviceName))
                    {
                        await _dialogService.ShowAsync("Hiba", "Az eszköz nevét kötelező megadni!", "OK");
                        return;
                    }

                    var newDevice = new ElectronicDevice
                    {
                        ResidentId = form.SelectedResident.Id,
                        DeviceName = form.DeviceName,
                        Brand = string.IsNullOrWhiteSpace(form.DeviceBrand) ? "Ismeretlen" : form.DeviceBrand,
                        Color = string.IsNullOrWhiteSpace(form.DeviceColor) ? "Ismeretlen" : form.DeviceColor
                    };

                    await _authService.Db.Table<ElectronicDevice>().Insert(newDevice);

                    await LoadDevicesAsync();
                    ApplyFilter();

                    await _dialogService.ShowAsync("Siker", "Az eszköz sikeresen regisztrálva!", "Remek");
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba történt", ex.Message, "OK");
            }
            finally { IsLoading = false; }
        }
    }
}