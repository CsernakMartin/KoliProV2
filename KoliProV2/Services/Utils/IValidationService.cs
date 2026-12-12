using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoliProV2.Services
{
    public interface IValidationService
    {
        (bool IsValid, string ErrorMessage) ValidateResidentData(
            string fullName, string neptunCode, string email,
            string phoneNumber, string roomNumber, string address);
    }
}
