using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using KoliProV2.Services.Data;
using KoliProV2.Views.Admin;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace KoliProV2.ViewModels.Admin
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IKeyService _keyService;
        private readonly IIssueService _issueService;
        private readonly IGuestService _guestService;
        private readonly IAuthService _authService;
        private readonly IExcelExportService _excelService;
        private readonly IDialogService _dialogService;


        [ObservableProperty] private int _openIssuesCount;
        [ObservableProperty] private int _activeRoomsCount;
        [ObservableProperty] private int _activeGuestsCount;
        [ObservableProperty] private int _bannedGuestsCount;

        [ObservableProperty] private ObservableCollection<GuestVisit> _activeVisitsList = new();
        [ObservableProperty] private ObservableCollection<Guest> _bannedGuestsList = new();
        [ObservableProperty] private ObservableCollection<GlobalActivityItem> _recentActivities = new();

        [ObservableProperty] private bool _isLoading;

        public DashboardViewModel(
            IKeyService keyService,
            IIssueService issueService,
            IGuestService guestService,
            IAuthService authService,
            IExcelExportService excelService,
            IDialogService dialogService)
        {
            _keyService = keyService;
            _issueService = issueService;
            _guestService = guestService;
            _authService = authService;
            _excelService = excelService;
            _dialogService = dialogService;

            _ = LoadDashboardDataAsync();
        }

        [RelayCommand]
        public async Task LoadDashboardDataAsync()
        {
            IsLoading = true;
            try
            {

                var issuesTask = _issueService.GetAllIssuesAsync();
                var logsTask = _keyService.GetAllLogsAsync();
                var visitsTask = _guestService.GetAllVisitsAsync();
                var guestsTask = _authService.Db.Table<Guest>().Get();
                var roomsTask = _keyService.GetAllRoomsAsync();
                var residentsTask = _authService.Db.Table<Resident>().Get();

                await Task.WhenAll(issuesTask, logsTask, visitsTask, guestsTask, roomsTask, residentsTask);

                var allIssues = issuesTask.Result.ToList();
                var allLogs = logsTask.Result.ToList();
                var allVisits = visitsTask.Result.ToList();
                var rawGuests = guestsTask.Result.Models.ToList();
                var rooms = roomsTask.Result.ToList();
                var rawResidents = residentsTask.Result.Models.ToList();

                OpenIssuesCount = allIssues.Count(i => !i.IsResolved);
                ActiveRoomsCount = allLogs.Count(l => !l.LeftAt.HasValue);

                var activeVisits = allVisits.Where(v => !v.DepartureTime.HasValue).ToList();
                ActiveGuestsCount = activeVisits.Count;

                foreach (var v in activeVisits)
                {
                    if (v.Guest == null) v.Guest = rawGuests.FirstOrDefault(g => g.Id == v.GuestId);
                    if (v.Host == null) v.Host = rawResidents.FirstOrDefault(r => r.Id == v.HostResidentId);
                }
                ActiveVisitsList = new ObservableCollection<GuestVisit>(activeVisits);

                var bannedGuests = rawGuests.Where(g => g.IsBanned).ToList();
                BannedGuestsCount = bannedGuests.Count;
                BannedGuestsList = new ObservableCollection<Guest>(bannedGuests);

                var mixedList = new List<GlobalActivityItem>();

                foreach (var log in allLogs)
                {
                    var room = rooms.FirstOrDefault(r => r.Id == log.RoomId);
                    mixedList.Add(new GlobalActivityItem
                    {
                        Timestamp = log.EnteredAt,
                        Category = "Terem",
                        Description = $"{log.ResidentName} -> {room?.Name ?? "Ismeretlen"}"
                    });
                }

                foreach (var issue in allIssues)
                {
                    mixedList.Add(new GlobalActivityItem
                    {
                        Timestamp = issue.ReportedAt,
                        Category = "Hiba",
                        Description = $"{issue.Location}: {issue.Description}"
                    });
                }

                foreach (var visit in allVisits)
                {
                    var guest = rawGuests.FirstOrDefault(g => g.Id == visit.GuestId);
                    var host = rawResidents.FirstOrDefault(r => r.Id == visit.HostResidentId);

                    mixedList.Add(new GlobalActivityItem
                    {
                        Timestamp = visit.ArrivalTime,
                        Category = "Vendég",
                        Description = $"{guest?.FullName ?? "Valaki"} érkezett -> {host?.FullName ?? "Lakóhoz"}"
                    });
                }

                var top5Activities = mixedList.OrderByDescending(x => x.Timestamp).Take(5).ToList();
                RecentActivities = new ObservableCollection<GlobalActivityItem>(top5Activities);
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba az adatok betöltésekor", ex.Message, "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public async Task ExportMonthlyLogAsync()
        {
            IsLoading = true;
            try
            {
                var thirtyDaysAgo = DateTime.Now.AddDays(-30);

                var issuesTask = _issueService.GetAllIssuesAsync();
                var logsTask = _keyService.GetAllLogsAsync();
                var visitsTask = _guestService.GetAllVisitsAsync();
                var roomsTask = _keyService.GetAllRoomsAsync();
                var guestsTask = _authService.Db.Table<Guest>().Get();
                var residentsTask = _authService.Db.Table<Resident>().Get();

                await Task.WhenAll(issuesTask, logsTask, visitsTask, roomsTask, guestsTask, residentsTask);

                var allIssues = issuesTask.Result.ToList();
                var allLogs = logsTask.Result.ToList();
                var allVisits = visitsTask.Result.ToList();
                var rooms = roomsTask.Result.ToList();
                var rawGuests = guestsTask.Result.Models.ToList();
                var rawResidents = residentsTask.Result.Models.ToList();

                var exportList = new List<GlobalActivityItem>();

                foreach (var log in allLogs.Where(l => l.EnteredAt >= thirtyDaysAgo))
                {
                    var room = rooms.FirstOrDefault(r => r.Id == log.RoomId);
                    exportList.Add(new GlobalActivityItem
                    {
                        Timestamp = log.EnteredAt,
                        Category = "Terem",
                        Description = $"{log.ResidentName} -> {room?.Name ?? "Ismeretlen"}",
                        Status = log.LeftAt.HasValue ? "Távozott" : "Bent van",
                        RecordedBy = log.RecordedBy
                    });
                }

                foreach (var issue in allIssues.Where(i => i.ReportedAt >= thirtyDaysAgo))
                {
                    exportList.Add(new GlobalActivityItem
                    {
                        Timestamp = issue.ReportedAt,
                        Category = "Hiba",
                        Description = $"{issue.Location}: {issue.Description}",
                        Status = issue.IsResolved ? "Megoldva" : "Nyitott",
                        RecordedBy = issue.RecordedBy
                    });
                }

                foreach (var visit in allVisits.Where(v => v.ArrivalTime >= thirtyDaysAgo))
                {
                    var guest = rawGuests.FirstOrDefault(g => g.Id == visit.GuestId);
                    var host = rawResidents.FirstOrDefault(r => r.Id == visit.HostResidentId);
                    exportList.Add(new GlobalActivityItem
                    {
                        Timestamp = visit.ArrivalTime,
                        Category = "Vendég",
                        Description = $"{guest?.FullName ?? "Valaki"} -> {host?.FullName ?? "Lakóhoz"}",
                        Status = visit.DepartureTime.HasValue ? "Távozott" : "Bent van",
                        RecordedBy = visit.RecordedBy
                    });
                }

                var sortedExportList = exportList.OrderByDescending(x => x.Timestamp).ToList();
                await _excelService.ExportActivityLogAsync(sortedExportList);
            }
            catch (Exception ex) { await _dialogService.ShowAsync("Hiba az exportálás során", ex.Message, "OK"); }
            finally { IsLoading = false; }
        }

        [RelayCommand]
        public async Task UnbanGuestAsync(Guest guestToUnban)
        {
            if (guestToUnban == null) return;

            bool isConfirmed = await _dialogService.ShowConfirmationAsync("Megerősítés", $"Biztosan visszavonod {guestToUnban.FullName} kitiltását?");
            if (isConfirmed)
            {
                IsLoading = true;
                try
                {
                    guestToUnban.IsBanned = false;
                    await _authService.Db.Table<Guest>().Update(guestToUnban);

                    await LoadDashboardDataAsync();
                    await _dialogService.ShowAsync("Siker", "A személy újra beléphet a kollégiumba.", "OK");
                }
                catch (Exception ex) { await _dialogService.ShowAsync("Hiba", ex.Message, "OK"); }
                finally { IsLoading = false; }
            }
        }

        [RelayCommand]
        public async Task CheckoutGuestAsync(GuestVisit visitToCheckout)
        {
            if (visitToCheckout == null) return;

            bool isConfirmed = await _dialogService.ShowConfirmationAsync("Megerősítés", $"Biztosan rögzíted a következő vendég távozását: {visitToCheckout.Guest?.FullName ?? "Ismeretlen"}?");
            if (isConfirmed)
            {
                IsLoading = true;
                try
                {
                    visitToCheckout.DepartureTime = DateTime.Now;
                    await _authService.Db.Table<GuestVisit>().Update(visitToCheckout);

                    await LoadDashboardDataAsync();
                    await _dialogService.ShowAsync("Siker", "A vendég távozása sikeresen rögzítve.", "OK");
                }
                catch (Exception ex) { await _dialogService.ShowAsync("Hiba", ex.Message, "OK"); }
                finally { IsLoading = false; }
            }
        }

        [RelayCommand]
        public async Task OpenAddPorterDialogAsync()
        {
            IsLoading = true;
            try
            {
                var response = await _authService.Db.Table<User>()
                    .Filter("role", Postgrest.Constants.Operator.Equals, "concierge")
                    .Get();

                var currentPorters = response.Models;

                var form = new AddPorterForm();
                form.SetPorters(currentPorters);

                var result = await _dialogService.ShowAsync("Portás munkatársak kezelése", form, "Regisztráció");

                if (result == ContentDialogResult.Primary)
                {
                    if (string.IsNullOrWhiteSpace(form.PorterUsername) ||
                        string.IsNullOrWhiteSpace(form.PorterFullName))
                    {
                        await _dialogService.ShowAsync("Hiba", "Minden mezőt kötelező kitölteni!", "OK");
                        return;
                    }
                    var newUser = new User
                    {
                        Username = form.PorterUsername,
                        FullName = form.PorterFullName,
                        Role = "concierge"
                    };

                    await _authService.Db.Table<User>().Insert(newUser);
                    await _dialogService.ShowAsync("Siker", $"{newUser.FullName} profilja sikeresen hozzáadva!", "Remek");
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Adatbázis Hiba", ex.Message, "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}