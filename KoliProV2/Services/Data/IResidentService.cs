using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoliProV2.Models;

namespace KoliProV2.Services
{
    public interface IResidentService
    {
        Task<IEnumerable<Resident>> GetAllResidentsAsync();
        Task AddResidentAsync(Resident resident);
        Task DeleteResidentAsync(Resident resident);
        Task UpdateResidentAsync(Resident resident);
    }
}
