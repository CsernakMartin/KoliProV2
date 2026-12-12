using KoliProV2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Postgrest.Constants;

namespace KoliProV2.Services.Data
{
    public class GuestService : IGuestService
    {
        private readonly Postgrest.Client _db;

        public GuestService(IAuthService authService)
        {
            _db = authService.Db;
        }

        public async Task<Guest> GetOrCreateGuestAsync(string name, string idCardNumber)
        {
            var response = await _db.Table<Guest>()
                .Filter("id_card_number", Operator.Equals, idCardNumber)
                .Get();

            var existingGuest = response.Models.FirstOrDefault();

            if (existingGuest != null)
            {
                return existingGuest;
            }

            var newGuest = new Guest
            {
                FullName = name,
                IdCardNumber = idCardNumber
            };

            var insertResponse = await _db.Table<Guest>().Insert(newGuest);
            return insertResponse.Models.First();
        }


        public async Task RecordVisitAsync(GuestVisit visit)
        {
            await _db.Table<GuestVisit>().Insert(visit);
        }

        public async Task CheckoutGuestAsync(GuestVisit visit)
        {
            visit.DepartureTime = DateTime.Now;

            await _db.Table<GuestVisit>()
                .Filter("id", Operator.Equals, visit.Id)
                .Update(visit);
        }

        public async Task<IEnumerable<GuestVisit>> GetActiveVisitsAsync()
        {

            var visitsResponse = await _db.Table<GuestVisit>()
                .Filter("departure_time", Operator.Is, "null")
                .Get();

            var activeVisits = visitsResponse.Models;

            foreach (var visit in activeVisits)
            {
                var guestResp = await _db.Table<Guest>().Filter("id", Operator.Equals, visit.GuestId).Get();
                visit.Guest = guestResp.Models.FirstOrDefault();

                var hostResp = await _db.Table<Resident>().Filter("id", Operator.Equals, visit.HostResidentId).Get();
                visit.Host = hostResp.Models.FirstOrDefault();
            }

            return activeVisits;
        }

        public async Task<IEnumerable<GuestVisit>> GetAllVisitsAsync()
        {
            var visitsResponse = await _db.Table<GuestVisit>().Get();
            var allVisits = visitsResponse.Models;

            foreach (var visit in allVisits)
            {
                var guestResp = await _db.Table<Guest>().Filter("id", Operator.Equals, visit.GuestId).Get();
                visit.Guest = guestResp.Models.FirstOrDefault();

                var hostResp = await _db.Table<Resident>().Filter("id", Operator.Equals, visit.HostResidentId).Get();
                visit.Host = hostResp.Models.FirstOrDefault();
            }

            return allVisits;
        }
    }
}