using System.Collections.Generic;
using System.Threading.Tasks;
using KoliProV2.Models;

namespace KoliProV2.Services
{

    public class CalendarService : ICalendarService
    {
        private readonly Postgrest.Client _db;

        public CalendarService(IAuthService authService)
        {
            _db = authService.Db;
        }

        public async Task<IEnumerable<CalendarEvent>> GetAllEventsAsync()
        {
            var response = await _db.Table<CalendarEvent>().Get();
            return response.Models;
        }

        public async Task AddEventAsync(CalendarEvent calendarEvent)
        {
            await _db.Table<CalendarEvent>().Insert(calendarEvent);
        }

        public async Task UpdateEventAsync(CalendarEvent calendarEvent)
        {
            await _db.Table<CalendarEvent>()
                     .Filter("id", Postgrest.Constants.Operator.Equals, calendarEvent.Id.ToString())
                     .Update(calendarEvent);
        }

        public async Task DeleteEventAsync(CalendarEvent calendarEvent)
        {
            await _db.Table<CalendarEvent>()
                     .Filter("id", Postgrest.Constants.Operator.Equals, calendarEvent.Id.ToString())
                     .Delete();
        }
    }
}