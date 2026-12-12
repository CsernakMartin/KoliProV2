using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using KoliProV2.Views.Admin; 
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.WinUI.Collections;


namespace KoliProV2.ViewModels.Admin
{
    public partial class ResidentsViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly IStorageService _storageService;
        private readonly IResidentService _residentService;
        private readonly IImageProcessorService _imageProcessor;
        private readonly IExcelExportService _excelService;

        [ObservableProperty]
        private bool _isLoading = false;

        [ObservableProperty]
        private string _searchText = string.Empty;

        private ObservableCollection<Resident> _allResidents = new();

        [ObservableProperty]
        private AdvancedCollectionView _residentsView;

        public ResidentsViewModel(
            IDialogService dialogService,
            IStorageService storageService,
            IResidentService residentService,
            IImageProcessorService imageProcessor,
            IExcelExportService excelService)
        {
            _dialogService = dialogService;
            _storageService = storageService;
            _residentService = residentService;
            _imageProcessor = imageProcessor;
            _excelService = excelService;

            ResidentsView = new AdvancedCollectionView(_allResidents, true);
            ApplyFilterLogic();

        }

        [RelayCommand]
        public async Task LoadResidentsAsync()
        {
            IsLoading = true;
            try
            {
                var data = await _residentService.GetAllResidentsAsync();

                _allResidents.Clear();
                foreach (var item in data)
                {
                    _allResidents.Add(item);
                }

                ResidentsView.Refresh();
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba", ex.Message, "OK");
            }
            finally { IsLoading = false; }
        }

        [RelayCommand]
        public async Task ExportToExcelAsync()
        {
            IsLoading = true;
            try
            {
                await _excelService.ExportResidentsAsync(_allResidents);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Hiba az exportáláskor: {ex.Message}");
            }
            finally { IsLoading = false; }
        }

        [RelayCommand]
        public async Task OpenAddResidentDialogAsync()
        {
            var form = new ResidentForm();
            var result = await _dialogService.ShowAsync("Új lakó felvétele", form, "Mentés");

            if (result == ContentDialogResult.Primary)
            {
                IsLoading = true;
                try
                {
                    var newResident = new Resident { Status = "Bentlakó", CreatedAt = DateTime.Now };

                    newResident.PhotoUrl = await ProcessAndUploadPhotoAsync(form.SelectedPhotoPath);

                    UpdateResidentFromForm(newResident, form);

                    await _residentService.AddResidentAsync(newResident);

                    await LoadResidentsAsync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Hiba mentéskor: {ex.Message}");
                }
                finally { IsLoading = false; }
            }
        }

        [RelayCommand]
        public async Task OpenEditResidentDialogAsync(Resident selectedResident)
        {
            if (selectedResident == null) return;

            var form = new ResidentForm();
            form.Populate(selectedResident);

            var result = await _dialogService.ShowAsync($"Szerkesztés: {selectedResident.FullName}", form, "Módosítás");

            if (result == ContentDialogResult.Primary)
            {
                IsLoading = true;
                try
                {
                    if (!string.IsNullOrEmpty(form.SelectedPhotoPath))
                    {
                        selectedResident.PhotoUrl = await ProcessAndUploadPhotoAsync(form.SelectedPhotoPath);
                    }

                    UpdateResidentFromForm(selectedResident, form);


                    await _residentService.UpdateResidentAsync(selectedResident);
                    await LoadResidentsAsync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Hiba szerkesztéskor: {ex.Message}");
                }
                finally { IsLoading = false; }
            }
        }
        [RelayCommand]
        public async Task ArchiveResidentAsync(Resident selectedResident)
        {
            if (selectedResident == null) return;

            bool isConfirmed = await _dialogService.ShowConfirmationAsync(
                "Kiköltöztetés megerősítése",
                $"Biztosan átállítod {selectedResident.FullName} státuszát 'Kiköltözött'-re?");

            if (isConfirmed)
            {
                IsLoading = true;
                try
                {
                    selectedResident.Status = "Kiköltözött";
                    await _residentService.UpdateResidentAsync(selectedResident);
                    await LoadResidentsAsync(); 
                }
                catch (Exception ex)
                {
                    await _dialogService.ShowAsync("Hiba a művelet során", ex.Message, "Rendben");
                }
                finally { IsLoading = false; }
            }
        }

        [RelayCommand]
        public async Task DeleteResidentAsync(Resident selectedResident)
        {
            if (selectedResident == null) return;

            bool isConfirmed = await _dialogService.ShowConfirmationAsync(
                "Végleges törlés",
                $"Biztosan törlöd {selectedResident.FullName} minden adatát? Ez a művelet nem vonható vissza!");

            if (isConfirmed)
            {
                IsLoading = true;
                try
                {
                    await _residentService.DeleteResidentAsync(selectedResident);
                    await LoadResidentsAsync();
                }
                catch (Exception ex)
                {
                    await _dialogService.ShowAsync("Hiba a művelet során", ex.Message, "Rendben");
                }
                finally { IsLoading = false; }
            }
        }

        private async Task<string?> ProcessAndUploadPhotoAsync(string? localFilePath)
        {
            if (string.IsNullOrEmpty(localFilePath)) return null;

            byte[] resizedBytes = await _imageProcessor.ProcessAvatarAsync(localFilePath);
            return await _storageService.UploadPhotoAsync("avatars", $"{Guid.NewGuid()}.jpg", resizedBytes);
        }

        private void UpdateResidentFromForm(Resident resident, ResidentForm form)
        {
            resident.FullName = form.FullName;
            resident.NeptunCode = form.NeptunCode;
            resident.RoomNumber = form.RoomNumber;
            resident.PhoneNumber = form.PhoneNumber;
            resident.Email = form.Email;
            resident.Address = form.Address;
            resident.BirthDate = form.BirthDate;
        }

        private void ApplyFilterLogic()
        {
            ResidentsView.Filter = item =>
            {
                var r = (Resident)item;
                var query = SearchText?.ToLower().Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(query)) return true;

                return (r.FullName != null && r.FullName.ToLower().Contains(query)) ||
                       (r.RoomNumber != null && r.RoomNumber.ToLower().Contains(query));
            };
        }


        partial void OnSearchTextChanged(string value)
        {
            if (ResidentsView != null)
            {
                ResidentsView.RefreshFilter();
            }
        }
    }
}