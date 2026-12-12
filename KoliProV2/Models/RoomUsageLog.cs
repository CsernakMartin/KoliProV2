using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Postgrest.Attributes;
using Postgrest.Models;
using Newtonsoft.Json;

namespace KoliProV2.Models
{
    [Table("room_usage_logs")]
    public class RoomUsageLog : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("room_id")]
        public int RoomId { get; set; }

        [Column("resident_name")]
        public string ResidentName { get; set; }

        [Column("resident_room_number")]
        public int ResidentRoomNumber { get; set; }

        [Column("entered_at")]
        public DateTime EnteredAt { get; set; }

        [Column("left_at")]
        public DateTime? LeftAt { get; set; }

        [Column("recorded_by")]
        public string RecordedBy { get; set; }

        [JsonIgnore]
        public string EnteredAtFormatted => EnteredAt.ToString("HH:mm");
    }
}
