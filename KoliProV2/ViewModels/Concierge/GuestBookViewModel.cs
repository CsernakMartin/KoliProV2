using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using KoliProV2.Services.Data;
using KoliProV2.Views.Concierge;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace KoliProV2.ViewModels.Concierge
{
    public partial class GuestBookViewModel : ObservableObject
    {

        private readonly IGuestService _guestService;
        private readonly IResidentService _residentService;
        private readonly IDialogService _dialogService;
        private readonly IAuthService _authService;
        private readonly IExceptionHandler _exceptionHandler;



        [ObservableProperty]
        private bool _isLoading; 

        [ObservableProperty]
        private string _searchText = string.Empty; 

        [ObservableProperty]
        private bool _showOnlyActive = true;

        [ObservableProperty]
        private ObservableCollection<GuestVisit> _visitsView = new(); 



        private List<GuestVisit> _allVisits = new(); 
        private List<Resident> _allResidents = new(); 
        private int _searchToken = 0; 

        public GuestBookViewModel(
            IGuestService guestService,
            IResidentService residentService,
            IDialogService dialogService,
            IAuthService authService)
        {
            _guestService = guestService;
            _residentService = residentService;
            _dialogService = dialogService;
            _authService = authService;

            _ = LoadDataAsync();
        }

        [RelayCommand]
        public async Task LoadDataAsync()
        {
            IsLoading = true;
            try
            {
                var visitsTask = _guestService.GetAllVisitsAsync();
                var residentsTask = _residentService.GetAllResidentsAsync();

                await Task.WhenAll(visitsTask, residentsTask);
                _allVisits = visitsTask.Result.OrderByDescending(v => v.ArrivalTime).ToList();
                _allResidents = residentsTask.Result.ToList();
                ApplyFilterLogic();
            }
            catch (Exception ex)
            {
                await _exceptionHandler.HandleExceptionAsync(ex, "Hiba a vendégkönyv betöltésekor. Kérlek próbáld újra.");
            }
            finally { IsLoading = false; }
        }


        [RelayCommand]
        public async Task OpenAddGuestDialogAsync()
        {
            var form = new GuestVisitForm();
            form.SetResidents(_allResidents);

            var result = await _dialogService.ShowAsync("Új vendég érkezése", form, "Beléptetés");

            if (result == ContentDialogResult.Primary)
            {
                if (form.SelectedHost == null || string.IsNullOrWhiteSpace(form.GuestName))
                {
                    await _dialogService.ShowAsync("Hiba", "Kérlek, tölts ki minden mezőt és válassz lakót!", "Rendben");
                    return;
                }

                IsLoading = true;
                try
                {
                    var guest = await _guestService.GetOrCreateGuestAsync(form.GuestName, form.IdCardNumber);

                    if (guest.IsBanned)
                    {
                        await _dialogService.ShowAsync(
                            "🚨 FIGYELEM: KITILTOTT VENDÉG!",
                            $"Ezt a vendéget ({guest.FullName}) korábban kitiltották a kollégiumból! A beléptetés a rendszer által megtagadva.",
                            "Megértettem");
                        return;
                    }

                    var visit = new GuestVisit
                    {
                        GuestId = guest.Id,
                        HostResidentId = (int)form.SelectedHost.Id,
                        ArrivalTime = DateTime.Now,
                        RecordedBy = _authService.CurrentUser?.Username ?? "Rendszer"
                    };

                    await _guestService.RecordVisitAsync(visit);
                    await LoadDataAsync();
                }
                catch (Exception ex) { await _dialogService.ShowAsync("Hiba", ex.Message, "OK"); }
                finally { IsLoading = false; }
            }
        }

        [RelayCommand]
        public async Task CheckoutGuestAsync(GuestVisit selectedVisit)
        {

            if (selectedVisit == null || selectedVisit.DepartureTime != null) return;

            bool isConfirmed = await _dialogService.ShowConfirmationAsync(
                "Kijelentkeztetés",
                $"Biztosan kijelentkezteted a vendéget: {selectedVisit.Guest?.FullName}?");

            if (isConfirmed)
            {
                IsLoading = true;
                try
                {
                    await _guestService.CheckoutGuestAsync(selectedVisit);
                    await LoadDataAsync();
                }
                catch (Exception ex) { await _dialogService.ShowAsync("Hiba", ex.Message, "OK"); }
                finally { IsLoading = false; }
            }
        }

        [RelayCommand]
        public async Task ReEntryGuestAsync(GuestVisit selectedVisit)
        {
            if (selectedVisit == null || selectedVisit.DepartureTime == null) return;

            var form = new GuestVisitForm();
            form.SetResidents(_allResidents);
            form.Populate(selectedVisit);

            var result = await _dialogService.ShowAsync("Vendég visszajelentkeztetése", form, "Beléptetés");

            if (result == ContentDialogResult.Primary)
            {
                if (form.SelectedHost == null || string.IsNullOrWhiteSpace(form.GuestName))
                {
                    await _dialogService.ShowAsync("Hiba", "Kérlek, tölts ki minden mezőt és válassz lakót!", "Rendben");
                    return;
                }

                IsLoading = true;
                try
                {
                    var guest = await _guestService.GetOrCreateGuestAsync(form.GuestName, form.IdCardNumber);

                    if (guest.IsBanned)
                    {
                        await _dialogService.ShowAsync(
                            "🚨 FIGYELEM: KITILTOTT VENDÉG!",
                            $"Ezt a vendéget ({guest.FullName}) korábban kitiltották a kollégiumból! A beléptetés a rendszer által megtagadva.",
                            "Megértettem");
                        return;
                    }

 
                    var newVisit = new GuestVisit
                    {
                        GuestId = guest.Id,
                        HostResidentId = (int)form.SelectedHost.Id,
                        ArrivalTime = DateTime.Now,
                        RecordedBy = _authService.CurrentUser?.Username ?? "Rendszer"
                    };

                    await _guestService.RecordVisitAsync(newVisit);
                    await LoadDataAsync();
                }
                catch (Exception ex) { await _dialogService.ShowAsync("Hiba", ex.Message, "OK"); }
                finally { IsLoading = false; }
            }
        }


        [RelayCommand]
        public async Task ToggleBanGuestAsync(GuestVisit selectedVisit)
        {
            if (selectedVisit?.Guest == null) return;

            bool currentlyBanned = selectedVisit.Guest.IsBanned;
            string actionText = currentlyBanned ? "kitiltásának visszavonása (Újra beléphet)" : "kitiltása (Feketelistára tétel)";

            bool isConfirmed = await _dialogService.ShowConfirmationAsync(
                "Megerősítés",
                $"Biztosan végrehajtod a következő műveletet: {selectedVisit.Guest.FullName} {actionText}?");

            if (isConfirmed)
            {
                IsLoading = true;
                try
                {
                    selectedVisit.Guest.IsBanned = !currentlyBanned;

                    await _authService.Db.Table<Guest>().Update(selectedVisit.Guest);

                    await LoadDataAsync();
                    await _dialogService.ShowAsync("Siker", "A vendég feketelista állapota frissítve lett.", "OK");
                }
                catch (Exception ex) { await _dialogService.ShowAsync("Hiba", ex.Message, "OK"); }
                finally { IsLoading = false; }
            }
        }

        partial void OnShowOnlyActiveChanged(bool value)
        {
            ApplyFilterLogic();
        }

        partial void OnSearchTextChanged(string value)
        {
            ExecuteSearchWithDelayAsync();
        }

        private async void ExecuteSearchWithDelayAsync()
        {
            int currentToken = ++_searchToken;
            await Task.Delay(250);

            if (currentToken == _searchToken)
            {
                ApplyFilterLogic();
            }
        }

        private void ApplyFilterLogic()
        {
            var query = SearchText?.ToLower().Trim() ?? string.Empty;

            IEnumerable<GuestVisit> filtered = _allVisits;

            if (ShowOnlyActive)
            {
                filtered = filtered.Where(v => v.DepartureTime == null);
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                filtered = filtered.Where(v =>
                    v.Guest?.FullName?.ToLower().Contains(query) == true);
            }

            VisitsView = new ObservableCollection<GuestVisit>(filtered.ToList());
        }
    }
}