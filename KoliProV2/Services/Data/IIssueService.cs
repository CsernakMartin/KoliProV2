using KoliProV2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KoliProV2.Services
{
    public interface IIssueService
    {
        Task<IEnumerable<IssueReport>> GetAllIssuesAsync();
        Task RecordIssueAsync(IssueReport issue);
        Task UpdateIssueAsync(IssueReport issue); 
    }
}