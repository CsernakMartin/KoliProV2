using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoliProV2.Models;

namespace KoliProV2.Services
{
    public interface IExcelExportService
    {
        Task ExportResidentsAsync(IEnumerable<Resident> residents);
        Task ExportActivityLogAsync(IEnumerable<GlobalActivityItem> activities);
    }
}