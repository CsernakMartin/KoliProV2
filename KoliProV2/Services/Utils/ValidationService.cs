using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace KoliProV2.Services
{
    public class ValidationService : IValidationService
    {
        public (bool IsValid, string ErrorMessage) ValidateResidentData(
            string fullName, string neptunCode, string email,
            string phoneNumber, string roomNumber, string address)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(neptunCode))
                return (false, "A Név és a Neptun kód megadása kötelező!");

            if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return (false, "Kérlek, valós e-mail címet adj meg! (pl. pelda@email.com)");

            if (!string.IsNullOrWhiteSpace(phoneNumber) && !Regex.IsMatch(phoneNumber, @"^(\+36|06)[\s\-]?\d{1,2}[\s\-]?\d{3}[\s\-]?\d{3,4}$"))
                return (false, "A telefonszám formátuma hibás! (Helyes: +36 30 123 4567)");

            if (!string.IsNullOrWhiteSpace(roomNumber) && !Regex.IsMatch(roomNumber, @"^\d{3,4}[a-zA-Z]?$"))
                return (false, "A szobaszám formátuma hibás! (pl. 513 vagy 1012A)");

            if (!string.IsNullOrWhiteSpace(address) && !Regex.IsMatch(address, @"^\d{4}\s+[a-zA-ZáéíóöőúüűÁÉÍÓÖŐÚÜŰ\-\s]+,\s+[a-zA-ZáéíóöőúüűÁÉÍÓÖŐÚÜŰ\-\s]+\s+\d+.*$"))
                return (false, "A lakcím formátuma hibás! (Helyes pl: 2740 Abony, Kossuth utca 12.)");

            return (true, string.Empty);
        }
    }
}