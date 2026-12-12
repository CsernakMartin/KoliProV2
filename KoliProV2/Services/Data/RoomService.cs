using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoliProV2.Models;
using Postgrest;

namespace KoliProV2.Services
{
    public class RoomService : IRoomService
    {
        private readonly Postgrest.Client _db;

        public RoomService(IAuthService authService)
        {
            _db = authService.Db;
        }

        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            var response = await _db.Table<Room>().Get();
            return response.Models;
        }
    }
}
