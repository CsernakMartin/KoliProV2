using Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Postgrest.Attributes;
using Postgrest.Models;

namespace KoliProV2.Models
{
    [Table("residents")]

    public class Resident : BaseModel
    {
        [PrimaryKey("id", false)]
        public long Id { get; set; }

        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Column("email")]
        public string? Email { get; set; }

        [Column("neptun_code")]
        public string? NeptunCode { get; set; }

        [Column("room_number")]
        public string? RoomNumber { get; set; }

        [Column("phone_number")]
        public string? PhoneNumber { get; set; }

        [Column("photo_url")]
        public string? PhotoUrl { get; set; }

        [Column("address")]
        public string? Address { get; set; }

        [Column("is_active_student")]
        public bool IsActiveStudent { get; set; } = true;

        [Column("birth_date")]
        public DateTime? BirthDate { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public string FormattedBirthDate => BirthDate?.ToString("yyyy.MM.dd") ?? "Nincs megadva";

        [Column("status")]
        public string Status { get; set; } = "Bentlakó";

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
