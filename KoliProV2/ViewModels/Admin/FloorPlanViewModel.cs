using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using System.Collections.ObjectModel;


namespace KoliProV2.ViewModels.Admin
{
    public partial class FloorPlanViewModel : ObservableObject
    {
        private readonly IRoomService _roomService;
        private readonly IResidentService _residentService;
        private readonly IDialogService _dialogService;

        private List<Room> _allRooms = new();

        [ObservableProperty]
        private bool _isLoading = false;

        [ObservableProperty]
        private ObservableCollection<int> _availableFloors = new();

        [ObservableProperty]
        private int _selectedFloor;

        [ObservableProperty]
        private ObservableCollection<Room> _upperRooms = new();

        [ObservableProperty]
        private ObservableCollection<Room> _lowerRooms = new();

        public FloorPlanViewModel(IRoomService roomService, IResidentService residentService, IDialogService dialogService)
        {
            _roomService = roomService;
            _residentService = residentService;
            _dialogService = dialogService;

            _ = LoadMapDataAsync();
        }

        [RelayCommand]
        public async Task LoadMapDataAsync()
        {
            IsLoading = true;
            try
            {
                var roomsTask = _roomService.GetAllRoomsAsync();
                var residentsTask = _residentService.GetAllResidentsAsync();

                await Task.WhenAll(roomsTask, residentsTask);

                _allRooms = roomsTask.Result.ToList();
                var allResidents = residentsTask.Result.ToList();

                if (!_allRooms.Any())
                {
                    await _dialogService.ShowAsync("Figyelmeztetés", "Nincsenek szobák az adatbázisban! Kérlek, vegyél fel párat", "Rendben");
                    return;
                }

                foreach (var room in _allRooms)
                {
                    var occupants = allResidents.Where(r => r.RoomNumber == room.RoomNumber).ToList();
                    room.Occupants = new ObservableCollection<Resident>(occupants);
                    room.CurrentOccupancy = occupants.Count;
                }

                var floors = _allRooms.Select(r => r.Floor).Distinct().OrderBy(f => f).ToList();
                AvailableFloors.Clear();
                foreach (var f in floors)
                {
                    AvailableFloors.Add(f);
                }

                if (AvailableFloors.Any() && SelectedFloor == 0)
                {
                    SelectedFloor = AvailableFloors.First();
                }
                else
                {
                    UpdateDisplayedRooms();
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba", $"Térkép betöltése sikertelen: {ex.Message}", "Rendben");
            }
            finally { IsLoading = false; }
        }

        partial void OnSelectedFloorChanged(int value)
        {
            UpdateDisplayedRooms();
        }

        private void UpdateDisplayedRooms()
        {
            var floorRooms = _allRooms.Where(r => r.Floor == SelectedFloor).ToList();

            UpperRooms.Clear();
            LowerRooms.Clear();

            for (int i = 27; i >= 21; i--)
            {
                string targetNumber = $"{SelectedFloor}{i:D2}";
                AddRoomIfExists(floorRooms, targetNumber, UpperRooms);
            }

            var bathroom = floorRooms.FirstOrDefault(r => r.RoomType == "Fürdő");
            if (bathroom != null) UpperRooms.Add(bathroom);

            var kitchen = floorRooms.FirstOrDefault(r => r.RoomType == "Konyha");
            if (kitchen != null) UpperRooms.Add(kitchen);

            for (int i = 20; i >= 16; i--)
            {
                string targetNumber = $"{SelectedFloor}{i:D2}";
                AddRoomIfExists(floorRooms, targetNumber, UpperRooms);
            }

            for (int i = 1; i <= 15; i++)
            {
                string targetNumber = $"{SelectedFloor}{i:D2}";
                AddRoomIfExists(floorRooms, targetNumber, LowerRooms);
            }
        }

        private void AddRoomIfExists(List<Room> sourceList, string targetRoomNumber, ObservableCollection<Room> targetCollection)
        {
            var room = sourceList.FirstOrDefault(r => r.RoomNumber == targetRoomNumber);
            if (room != null)
            {
                targetCollection.Add(room);
            }
        }

        [RelayCommand]
        public async Task RoomClickedAsync(Room clickedRoom)
        {
            if (clickedRoom == null) return;

            string dialogTitle = $"{clickedRoom.RoomNumber}. szoba részletei";
            string message = "";

            if (clickedRoom.RoomType != "Szoba")
            {
                message = $"Ez egy közösségi helyiség ({clickedRoom.RoomType}).\nNincsenek állandó lakói.";
            }
            else if (clickedRoom.CurrentOccupancy == 0)
            {
                message = "A szoba jelenleg üres.";
            }
            else
            {
                message = "Jelenlegi bentlakók:\n";

                var names = clickedRoom.Occupants.Select(r => $"• {r.FullName}");
                message += string.Join("\n", names);

                message += $"\n\nSzabad férőhely: {clickedRoom.Capacity - clickedRoom.CurrentOccupancy}";
            }

            await _dialogService.ShowAsync(dialogTitle, message, "Bezár");
        }
    }
}