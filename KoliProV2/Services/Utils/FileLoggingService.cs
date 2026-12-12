using System;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace KoliProV2.Services
{
    public class FileLoggingService : ILoggingService
    {
        private readonly string _logFileName = "kolipro_log.txt";

        public async Task LogInfoAsync(string message)
        {
            await WriteLogAsync("INFO", message, null);
        }

        public async Task LogErrorAsync(string message, Exception? ex = null)
        {
            await WriteLogAsync("ERROR", message, ex);
        }

        private async Task WriteLogAsync(string level, string message, Exception? ex)
        {
            try
            {
                var folder = ApplicationData.Current.LocalFolder;
                var file = await folder.CreateFileAsync(_logFileName, CreationCollisionOption.OpenIfExists);

                var sb = new StringBuilder();
                sb.AppendLine($"[{DateTime.UtcNow:O}] {level}: {message}");
                if (ex != null)
                {
                    sb.AppendLine(ex.ToString());
                }

                await FileIO.AppendTextAsync(file, sb.ToString());
            }
            catch
            {
                // Swallow logging exceptions to avoid cascading failures
            }
        }
    }
}
