using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Postgrest.Attributes;
using Postgrest.Models;

namespace KoliProV2.Models
{
    [Table("guests")]
    public class Guest : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("full_name")]
        public string FullName { get; set; }

        [Column("id_card_number")]
        public string IdCardNumber { get; set; }

        [Column("is_banned")]
        public bool IsBanned { get; set; } = false;
    }
}