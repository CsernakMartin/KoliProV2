using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Supabase.Gotrue;
using Postgrest;
using KoliProV2.Models;
using System.Threading.Tasks;
using User = KoliProV2.Models.User;
using Windows.Storage;

namespace KoliProV2.Services
{
    public class AuthService : IAuthService
    {
        private readonly ISecretStorageService? _secretService;
        private readonly ILoggingService? _logger;

        private string _url = "https://rntgjhkofmqrkospccsu.supabase.co";
        private string? _key;

        private Supabase.Gotrue.Client? _auth;
        private Postgrest.Client? _db;

        public Postgrest.Client? Db => _db;

        public User? CurrentUser { get; private set; }

        public AuthService(ISecretStorageService? secretService = null, ILoggingService? logger = null)
        {
            _secretService = secretService;
            _logger = logger;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            try
            {
                var ready = await EnsureInitializedAsync();
                if (!ready)
                    throw new Exception("Supabase configuration (URL or API key) is missing.");

                var session = await _auth!.SignIn(email, password);

                if (session?.User != null && !string.IsNullOrEmpty(session.AccessToken))
                {
                    if (_db.Options.Headers.ContainsKey("Authorization"))
                    {
                        _db.Options.Headers["Authorization"] = $"Bearer {session.AccessToken}";
                    }
                    else
                    {
                        _db.Options.Headers.Add("Authorization", $"Bearer {session.AccessToken}");
                    }

                    var response = await _db.Table<User>()
                        .Where(x => x.Username == email)
                        .Get();

                    var userProfile = response.Models.FirstOrDefault();

                    if (userProfile != null)
                    {
                        CurrentUser = userProfile;
                        return userProfile;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Hiba történt a bejelentkezés során: " + ex.Message);
            }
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

                if (_auth == null || _db == null || url != _url || key != _key)
                {
                    _url = url ?? _url;
                    _key = key;

                    var headers = new Dictionary<string, string>
                    {
                        { "apikey", _key },
                        { "Authorization", $"Bearer {_key}" }
                    };

                    var authOptions = new Supabase.Gotrue.ClientOptions
                    {
                        Url = _url + "/auth/v1",
                        Headers = headers
                    };
                    _auth = new Supabase.Gotrue.Client(authOptions);

                    var dbOptions = new Postgrest.ClientOptions
                    {
                        Headers = headers
                    };
                    _db = new Postgrest.Client(_url + "/rest/v1", dbOptions);
                }

                return true;
            }
            catch (Exception ex)
            {
                _ = _logger?.LogErrorAsync("Failed to initialize AuthService", ex);
                return false;
            }
        }
    }
}