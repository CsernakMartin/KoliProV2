using System.Collections.Generic;
using System.Threading.Tasks;
using KoliProV2.Models;

namespace KoliProV2.Services.Data
{
    public interface IGuestService
    {
        Task<Guest> GetOrCreateGuestAsync(string name, string idCardNumber);

        Task RecordVisitAsync(GuestVisit visit);

        Task CheckoutGuestAsync(GuestVisit visit);
        Task<IEnumerable<GuestVisit>> GetActiveVisitsAsync();

        Task<IEnumerable<GuestVisit>> GetAllVisitsAsync();
    }
}