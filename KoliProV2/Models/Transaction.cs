using Postgrest.Attributes;
using Postgrest.Models;
using System;
using Newtonsoft.Json;

namespace KoliProV2.Models
{
    [Table("transactions")]
    public class Transaction : BaseModel
    {
        [PrimaryKey("id", false)]
        public long Id { get; set; }

        [Column("type")]
        public string Type { get; set; }

        [Column("amount")]
        public long Amount { get; set; }

        [Column("category")]
        public string Category { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("resident_id")]
        public long? ResidentId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [JsonIgnore]
        public Resident Payer { get; set; }
    }
}