using Supabase.Storage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.Storage;

namespace KoliProV2.Services
{
    public class StorageService : IStorageService
    {
        private readonly ISecretStorageService? _secretService;
        private readonly ILoggingService? _logger;

        private string _url = "https://rntgjhkofmqrkospccsu.supabase.co";
        private string? _key;

        private Supabase.Storage.Client? _storageClient;

        public StorageService(ISecretStorageService? secretService = null, ILoggingService? logger = null)
        {
            _secretService = secretService;
            _logger = logger;
        }

        private async Task<bool> EnsureInitializedAsync()
        {
            try
            {
                var envUrl = Environment.GetEnvironmentVariable("KOLIPRO_SUPABASE_URL");
                var envKey = Environment.GetEnvironmentVariable("KOLIPRO_SUPABASE_KEY");

                var local = ApplicationData.Current.LocalSettings.Values;

                var url = envUrl ?? (local.ContainsKey("SupabaseUrl") ? local["SupabaseUrl"] as string : _url);
                string? key = envKey ?? (local.ContainsKey("SupabaseKey") ? local["SupabaseKey"] as string : null);

                if (string.IsNullOrEmpty(key) && _secretService != null)
                {
                    key = await _secretService.RetrieveSupabaseKeyAsync();
                }

                if (string.IsNullOrEmpty(key))
                {
                    return false;
                }

                if (_storageClient == null || url != _url || key != _key)
                {
                    _url = url ?? _url;
                    _key = key;

                    var headers = new Dictionary<string, string>
                    {
                        { "apikey", _key },
                        { "Authorization", $"Bearer {_key}" }
                    };

                    _storageClient = new Supabase.Storage.Client($"{_url}/storage/v1", headers);
                }

                return true;
            }
            catch (Exception ex)
            {
                _ = _logger?.LogErrorAsync("Failed to initialize StorageService", ex);
                return false;
            }
        }

        public async Task<string> UploadPhotoAsync(string bucketName, string fileName, byte[] imageData)
        {
            try
            {
                var ready = await EnsureInitializedAsync();
                if (!ready || _storageClient == null)
                    throw new Exception("Supabase storage not configured (missing API key).");

                var bucket = _storageClient.From(bucketName);

                await bucket.Upload(imageData, fileName);

                return bucket.GetPublicUrl(fileName);
            }
            catch (Exception ex)
            {
                throw new Exception($"Hiba a kép feltöltése során a Storage-ba: {ex.Message}");
            }
        }
    }
}