using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace KoliProV2.ViewModels.Admin
{
    public partial class EventCalendarViewModel : ObservableObject
    {
        private readonly ICalendarService _calendarService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private string _jsonEventsString = "[]";


        public List<CalendarEvent> CurrentEvents { get; private set; } = new();

        public event EventHandler EventsRefreshed;

        public EventCalendarViewModel(ICalendarService calendarService, IDialogService dialogService)
        {
            _calendarService = calendarService;
            _dialogService = dialogService;
        }

        [RelayCommand]
        public async Task LoadCalendarDataAsync()
        {
            IsLoading = true;
            try
            {
                var events = await _calendarService.GetAllEventsAsync();
                CurrentEvents = events.ToList();

                var cleanEventsForJs = CurrentEvents.Select(e => new
                {
                    id = e.Id.ToString(),
                    title = e.Title,
                    start = e.StartIso,
                    end = e.EndIso,
                    color = e.Color
                });

                JsonEventsString = JsonSerializer.Serialize(cleanEventsForJs);

                EventsRefreshed?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba", $"Naptár letöltése sikertelen: {ex.Message}", "Rendben");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task SaveNewEventAsync(CalendarEvent newEvent)
        {
            IsLoading = true;
            try
            {
                await _calendarService.AddEventAsync(newEvent);
                await LoadCalendarDataAsync(); 
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba", $"Mentés sikertelen: {ex.Message}", "Rendben");
            }
            finally { IsLoading = false; }
        }

        public async Task UpdateEventAsync(CalendarEvent updatedEvent)
        {
            IsLoading = true;
            try
            {
                await _calendarService.UpdateEventAsync(updatedEvent);
                await LoadCalendarDataAsync();
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba", $"Módosítás sikertelen: {ex.Message}", "Rendben");
            }
            finally { IsLoading = false; }
        }

        public async Task DeleteEventAsync(CalendarEvent eventToDelete)
        {
            IsLoading = true;
            try
            {
                await _calendarService.DeleteEventAsync(eventToDelete);
                await LoadCalendarDataAsync();
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAsync("Hiba", $"Törlés sikertelen: {ex.Message}", "Rendben");
            }
            finally { IsLoading = false; }
        }
    }
}