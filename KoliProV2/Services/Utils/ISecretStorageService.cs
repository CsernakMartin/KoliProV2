using System.Threading.Tasks;

namespace KoliProV2.Services
{
    public interface ISecretStorageService
    {
        Task StoreSupabaseKeyAsync(string key);
        Task<string?> RetrieveSupabaseKeyAsync();
        Task RemoveSupabaseKeyAsync();
    }
}
