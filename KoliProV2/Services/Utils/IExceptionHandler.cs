using System;
using System.Threading.Tasks;

namespace KoliProV2.Services
{
    public interface IExceptionHandler
    {
        Task HandleExceptionAsync(Exception ex, string? userMessage = null);
    }
}
