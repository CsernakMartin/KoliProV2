using System;
using System.Threading.Tasks;

namespace KoliProV2.Services
{
    public interface ILoggingService
    {
        Task LogInfoAsync(string message);
        Task LogErrorAsync(string message, Exception? ex = null);
    }
}
