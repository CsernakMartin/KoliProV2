using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Postgrest.Attributes;
using Postgrest.Models;

namespace KoliProV2.Models
{
    [Table("users")]
    public class User : BaseModel
    {
        [PrimaryKey("id" , false)]
        public long Id { get; set; }

        [Column("username")]
        public string Username { get; set; } = string.Empty;


        [Column("full_name")]
        public string? FullName { get; set; }

        [Column("role")]
        public string? Role { get; set; }

        [Column("phone_number")]
        public string? PhoneNumber { get; set; }
    }
}
