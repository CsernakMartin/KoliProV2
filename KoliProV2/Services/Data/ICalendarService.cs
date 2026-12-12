using KoliProV2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoliProV2.Services
{
    public interface ICalendarService
    {
        Task<IEnumerable<CalendarEvent>> GetAllEventsAsync();
        Task AddEventAsync(CalendarEvent calendarEvent);
        Task UpdateEventAsync(CalendarEvent calendarEvent);
        Task DeleteEventAsync(CalendarEvent calendarEvent);
    }
}
