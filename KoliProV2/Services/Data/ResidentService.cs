using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KoliProV2.Models;
using Postgrest;

namespace KoliProV2.Services
{
    public class ResidentService : IResidentService
    {
        private readonly Postgrest.Client _db;

        public ResidentService(IAuthService authService)
        {
            _db = authService.Db;
        }

        public async Task<IEnumerable<Resident>> GetAllResidentsAsync()
        {
            var response = await _db.Table<Resident>().Get();
            return response.Models;
        }

        public async Task AddResidentAsync(Resident resident)
        {
            await _db.Table<Resident>().Insert(resident);
        }

        public async Task DeleteResidentAsync(Resident resident)
        {
            await _db.Table<Resident>()
                     .Filter("id", Postgrest.Constants.Operator.Equals, resident.Id.ToString())
                     .Delete();
        }

        public async Task UpdateResidentAsync(Resident resident)
        {
            await _db.Table<Resident>()
                     .Filter("id", Postgrest.Constants.Operator.Equals, resident.Id)
                     .Update(resident);
        }
    }
}