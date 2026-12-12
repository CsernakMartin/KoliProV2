using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using KoliProV2.Services.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace KoliProV2.ViewModels.Admin
{
    public partial class ActivityLogViewModel : ObservableObject
    {
        private readonly IKeyService _keyService;
        private readonly IIssueService _issueService;
        private readonly IDialogService _dialogService;
        private readonly IAuthService _authService;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private ObservableCollection<GlobalActivityItem> _logs = new();

        public ActivityLogViewModel(
            IKeyService keyService,
            IIssueService issueService,
            IDialogService dialogService,
            IAuthService authService)
        {
            _keyService = keyService;
            _issueService = issueService;
            _dialogService = dialogService;
            _authService = authService;
        }

        [RelayCommand]
        public async Task LoadLogsAsync()
        {
            IsLoading = true;
            try
            {

                var allRoomsTask = _keyService.GetAllRoomsAsync();
                var allLogsTask = _keyService.GetAllLogsAsync();
                var allIssuesTask = _issueService.GetAllIssuesAsync();


                var visitsTask = _authService.Db.Table<GuestVisit>().Get();
                var guestsTask = _authService.Db.Table<Guest>().Get();
                var residentsTask = _authService.Db.Table<Resident>().Get();

                await Task.WhenAll(allRoomsTask, allLogsTask, allIssuesTask, visitsTask, guestsTask, residentsTask);

                var rooms = allRoomsTask.Result.ToList();
                var rawLogs = allLogsTask.Result.ToList();
                var rawIssues = allIssuesTask.Result.ToList();
                var rawVisits = visitsTask.Result.Models;
                var rawGuests = guestsTask.Result.Models;
                var rawResidents = residentsTask.Result.Models;

                var mixedList = new List<GlobalActivityItem>();

                foreach (var log in rawLogs)
                {
                    var room = rooms.FirstOrDefault(r => r.Id == log.RoomId);
                    mixedList.Add(new GlobalActivityItem
                    {
                        Timestamp = log.EnteredAt,
                        Category = "Teremhasználat",
                        Description = $"{log.ResidentName} ({log.ResidentRoomNumber}. szoba) -> {room?.Name ?? "Ismeretlen"}",
                        Status = log.LeftAt.HasValue ? $"Távozott: {log.LeftAt.Value.ToString("HH:mm")}" : "Még a teremben",
                        IsActiveAlert = !log.LeftAt.HasValue,
                        RecordedBy = log.RecordedBy
                    });
                }

                foreach (var issue in rawIssues)
                {
                    mixedList.Add(new GlobalActivityItem
                    {
                        Timestamp = issue.ReportedAt,
                        Category = "Hibabejelentés",
                        Description = $"{issue.Location}: {issue.Description} (Bejelentő: {issue.ReporterName})",
                        Status = issue.IsResolved ? "Megoldva" : "Nyitott",
                        IsActiveAlert = !issue.IsResolved,
                        RecordedBy = issue.RecordedBy
                    });
                }

                foreach (var visit in rawVisits)
                {
                    var guest = rawGuests.FirstOrDefault(g => g.Id == visit.GuestId);
                    var host = rawResidents.FirstOrDefault(r => r.Id == visit.HostResidentId);

                    string guestName = guest?.FullName ?? "Ismeretlen vendég";
                    string guestIdCard = guest?.IdCardNumber ?? "?";

                    string hostName = host?.FullName ?? "Ismeretlen lakó";
                    string hostRoom = host?.RoomNumber ?? "?";

                    mixedList.Add(new GlobalActivityItem
                    {
                        Timestamp = visit.ArrivalTime,
                        Category = "Vendég",
                        Description = $"{guestName} ({guestIdCard}) -> Fogadja: {hostName} ({hostRoom}. szoba)",
                        Status = visit.DepartureTime.HasValue ? $"Távozott: {visit.DepartureTime.Value.ToString("HH:mm")}" : "Még az épületben",
                        IsActiveAlert = !visit.DepartureTime.HasValue,
                        RecordedBy = visit.RecordedBy ?? "Ismeretlen",

                        RelatedGuest = guest
                    });
                }

                var sortedList = mixedList.OrderByDescending(x => x.Timestamp).ToList();
                Logs = new ObservableCollection<GlobalActivityItem>(sortedList);
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba", ex.Message, "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public async Task ToggleBanGuestAsync(GlobalActivityItem selectedItem)
        {

            if (selectedItem?.RelatedGuest == null) return;

            bool currentlyBanned = selectedItem.RelatedGuest.IsBanned;
            string actionText = currentlyBanned ? "kitiltásának visszavonása (Újra beléphet)" : "kitiltása (Feketelistára tétel)";

            bool isConfirmed = await _dialogService.ShowConfirmationAsync(
                "Megerősítés",
                $"Biztosan végrehajtod a következő műveletet: {selectedItem.RelatedGuest.FullName} {actionText}?");

            if (isConfirmed)
            {
                IsLoading = true;
                try
                {
                    selectedItem.RelatedGuest.IsBanned = !currentlyBanned;

                    await _authService.Db.Table<Guest>().Update(selectedItem.RelatedGuest);
                    await LoadLogsAsync();
                    await _dialogService.ShowAsync("Siker", "A vendég feketelista állapota frissítve lett.", "OK");
                }
                catch (Exception ex)
                {
                    await _dialogService.ShowAsync("Hiba", ex.Message, "OK");
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }
    }
}