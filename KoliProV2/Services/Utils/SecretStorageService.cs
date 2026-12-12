using System;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Storage;

namespace KoliProV2.Services
{
    public class SecretStorageService : ISecretStorageService
    {
        private const string FileName = "supabase_key.dat";

        public async Task StoreSupabaseKeyAsync(string key)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));

            try
            {
                var data = Encoding.UTF8.GetBytes(key);
                var protectedData = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);

                var folder = ApplicationData.Current.LocalFolder;
                var file = await folder.CreateFileAsync(FileName, CreationCollisionOption.ReplaceExisting);
                await FileIO.WriteBytesAsync(file, protectedData);
            }
            catch
            {
                // swallow - callers may show error
            }
        }

        public async Task<string?> RetrieveSupabaseKeyAsync()
        {
            try
            {
                var folder = ApplicationData.Current.LocalFolder;
                var file = await folder.GetFileAsync(FileName);
                var buffer = await FileIO.ReadBufferAsync(file);
                var data = buffer.ToArray();
                var unprotected = ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(unprotected);
            }
            catch
            {
                return null;
            }
        }

        public async Task RemoveSupabaseKeyAsync()
        {
            try
            {
                var folder = ApplicationData.Current.LocalFolder;
                var file = await folder.GetFileAsync(FileName);
                await file.DeleteAsync();
            }
            catch
            {
                // ignore
            }
        }
    }
}
