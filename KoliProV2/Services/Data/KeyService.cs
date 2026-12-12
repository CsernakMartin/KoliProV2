using KoliProV2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KoliProV2.Services.Data
{ 
    public class KeyService : IKeyService
    {
        private readonly Postgrest.Client _db;

        public KeyService(IAuthService authService) => _db = authService.Db;

        public async Task<IEnumerable<CommunalRoom>> GetActiveRoomsAsync()
        {
            var response = await _db.Table<CommunalRoom>()
                    .Filter("is_available", Postgrest.Constants.Operator.Equals, "true")
                    .Get();

            return response.Models;
        }

        public async Task<IEnumerable<RoomUsageLog>> GetCurrentlyPresentAsync(int roomId)
        {
            var response = await _db.Table<RoomUsageLog>()
                    .Filter("room_id", Postgrest.Constants.Operator.Equals, roomId)
                    .Filter("left_at", Postgrest.Constants.Operator.Is, "null")
                    .Get();

            return response.Models;
        }

        public async Task EnterRoomAsync(RoomUsageLog log)
        {
            await _db.Table<RoomUsageLog>().Insert(log);
        }

        public async Task LeaveRoomAsync(int logId)
        {

            var response = await _db.Table<RoomUsageLog>()
                .Where(x => x.Id == logId)
                .Get();

            var log = response.Models.FirstOrDefault();

            if (log != null)
            {
                log.LeftAt = DateTime.Now;

                await _db.Table<RoomUsageLog>().Update(log);
            }
        }
        public async Task<IEnumerable<RoomUsageLog>> GetAllLogsAsync()
        {
            var response = await _db.Table<RoomUsageLog>()
                .Order("entered_at", Postgrest.Constants.Ordering.Descending)
                .Get();

            return response.Models;
        }

        public async Task<IEnumerable<CommunalRoom>> GetAllRoomsAsync()
        {
            var response = await _db.Table<CommunalRoom>().Get();

            return response.Models;
        }
    }
}