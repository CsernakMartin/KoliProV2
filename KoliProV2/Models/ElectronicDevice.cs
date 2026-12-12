using Postgrest.Attributes;
using Postgrest.Models;
using System;
using Newtonsoft.Json;

namespace KoliProV2.Models
{
    [Table("electronic_devices")]
    public class ElectronicDevice : BaseModel
    {
        [PrimaryKey("id", false)]
        public long Id { get; set; }

        [Column("resident_id")]
        public long ResidentId { get; set; }

        [Column("device_name")]
        public string DeviceName { get; set; }

        [Column("brand")]
        public string Brand { get; set; }

        [Column("color")]
        public string Color { get; set; }

        [Column("registered_at")]
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        [JsonIgnore]
        public Resident Owner { get; set; }
    }
}