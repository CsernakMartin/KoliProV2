using KoliProV2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KoliProV2.Services.Data
{
    public class IssueService : IIssueService
    {
        private readonly Postgrest.Client _db;

        public IssueService(IAuthService authService)
        {
            _db = authService.Db;
        }

        public async Task<IEnumerable<IssueReport>> GetAllIssuesAsync()
        {
            var response = await _db.Table<IssueReport>().Get();
            return response.Models;
        }

        public async Task RecordIssueAsync(IssueReport issue)
        {
            await _db.Table<IssueReport>().Insert(issue);
        }

        public async Task UpdateIssueAsync(IssueReport issue)
        {
            await _db.Table<IssueReport>()
                .Filter("id", Postgrest.Constants.Operator.Equals, issue.Id)
                .Update(issue);
        }
    }
}