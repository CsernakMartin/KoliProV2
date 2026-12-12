using KoliProV2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KoliProV2.Services.Data
{
    public interface IKeyService
    {
        Task<IEnumerable<CommunalRoom>> GetActiveRoomsAsync();
        Task<IEnumerable<RoomUsageLog>> GetCurrentlyPresentAsync(int roomId);
        Task<IEnumerable<RoomUsageLog>> GetAllLogsAsync();
        Task<IEnumerable<CommunalRoom>> GetAllRoomsAsync();
        Task EnterRoomAsync(RoomUsageLog log);
        Task LeaveRoomAsync(int logId);
    }
}