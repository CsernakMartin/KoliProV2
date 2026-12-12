using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using KoliProV2.Services.Data;
using KoliProV2.Views.Concierge;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace KoliProV2.ViewModels.Concierge
{
    public partial class RoomCardItem : ObservableObject
    {
        public CommunalRoom Room { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(OccupantCount))]
        [NotifyPropertyChangedFor(nameof(IsOccupied))]
        [NotifyPropertyChangedFor(nameof(CapacityText))]
        [NotifyPropertyChangedFor(nameof(IsFull))]
        private ObservableCollection<RoomUsageLog> _currentOccupants = new();

        [ObservableProperty]
        private string _lastOccupantName = "Nincs adat";

        public int OccupantCount => CurrentOccupants.Count;

        public bool IsOccupied => OccupantCount > 0;

        public string CapacityText => $"{OccupantCount} / {Room.MaxCapacity}";

        public bool IsFull => OccupantCount >= Room.MaxCapacity;
    }

    public partial class RoomOccupancyViewModel : ObservableObject
    {
        private readonly IKeyService _keyService;
        private readonly IDialogService _dialogService;
        private readonly IAuthService _authService;
        private readonly IExceptionHandler _exceptionHandler;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private ObservableCollection<RoomCardItem> _roomCards = new();

        public RoomOccupancyViewModel(IKeyService keyService, IDialogService dialogService, IAuthService authService)
        {
            _keyService = keyService;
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
                var activeRooms = await _keyService.GetActiveRoomsAsync();
                var allLogs = await _keyService.GetAllLogsAsync();
                var newCards = new ObservableCollection<RoomCardItem>();

                foreach (var room in activeRooms)
                {
                    var occupants = await _keyService.GetCurrentlyPresentAsync(room.Id);
                    var lastLog = allLogs.FirstOrDefault(l => l.RoomId == room.Id);

                    newCards.Add(new RoomCardItem
                    {
                        Room = room,
                        CurrentOccupants = new ObservableCollection<RoomUsageLog>(occupants),
                        LastOccupantName = lastLog != null ? $"{lastLog.ResidentName} ({lastLog.ResidentRoomNumber}. szoba)" : "Még nem volt használva"
                    });
                }

                RoomCards = newCards;
            }
            catch (Exception ex)
            {
                await _exceptionHandler.HandleExceptionAsync(ex, "Hiba a teremfoglaltság betöltésekor. Kérlek próbáld újra.");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public async Task OpenRoomDetailsAsync(RoomCardItem selectedCard)
        {
            if (selectedCard == null) return;

            var dialogForm = new RoomDetailsForm(selectedCard, this);
            await _dialogService.ShowAsync($"{selectedCard.Room.Name} - Kezelés", dialogForm, "Bezárás");
        }

        public async Task AddPersonToRoomAsync(RoomCardItem card, string residentName, int roomNumber)
        {
            if (card.IsFull)
            {
                await _dialogService.ShowAsync("Terem megtelt!", $"A(z) {card.Room.Name} maximális férőhelye ({card.Room.MaxCapacity} fő) elérkezett! Nem lehet több embert hozzáadni.", "OK");
                return;
            }

            IsLoading = true;
            try
            {
                var log = new RoomUsageLog
                {
                    RoomId = card.Room.Id,
                    ResidentName = residentName,
                    ResidentRoomNumber = roomNumber,
                    EnteredAt = DateTime.Now,
                    RecordedBy = _authService.CurrentUser?.Username ?? "Ismeretlen portás"
                };

                await _keyService.EnterRoomAsync(log);

                var freshOccupants = await _keyService.GetCurrentlyPresentAsync(card.Room.Id);
                card.CurrentOccupants = new ObservableCollection<RoomUsageLog>(freshOccupants);
                card.LastOccupantName = $"{residentName} ({roomNumber}. szoba)";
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

        public async Task RemovePersonFromRoomAsync(RoomCardItem card, RoomUsageLog log)
        {
            IsLoading = true;
            try
            {
                await _keyService.LeaveRoomAsync(log.Id);

                var freshOccupants = await _keyService.GetCurrentlyPresentAsync(card.Room.Id);
                card.CurrentOccupants = new ObservableCollection<RoomUsageLog>(freshOccupants);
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