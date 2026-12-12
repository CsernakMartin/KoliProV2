using System;
using System.Threading.Tasks;

namespace KoliProV2.Services
{
    public class ExceptionHandlerService : IExceptionHandler
    {
        private readonly ILoggingService? _logger;
        private readonly IDialogService? _dialog;

        public ExceptionHandlerService(ILoggingService? logger = null, IDialogService? dialog = null)
        {
            _logger = logger;
            _dialog = dialog;
        }

        public async Task HandleExceptionAsync(Exception ex, string? userMessage = null)
        {
            try
            {
                // Log full exception detail
                await _logger?.LogErrorAsync(userMessage ?? "An error occurred", ex);
            }
            catch
            {
                // logging should never throw
            }

            try
            {
                // Show friendly message to the user
                var message = userMessage ?? "An unexpected error occurred. Please try again or contact support.";
                if (_dialog != null)
                {
                    await _dialog.ShowAsync("Hiba", message, "OK");
                }
            }
            catch
            {
                // ignore dialog failures
            }
        }
    }
}
