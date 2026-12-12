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
    [Table("guest_visits")]
    public class GuestVisit : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("guest_id")]
        public int GuestId { get; set; }

        [Column("host_resident_id")]
        public int HostResidentId { get; set; }

        [Column("arrival_time")]
        public DateTime ArrivalTime { get; set; } = DateTime.Now;

        [Column("departure_time")]
        public DateTime? DepartureTime { get; set; }

        [Column("recorded_by")]
        public string RecordedBy { get; set; }



        [JsonIgnore]
        public string ArrivalTimeFormatted => ArrivalTime.ToString("yyyy. MM. dd. HH:mm");

        [JsonIgnore]
        public string DepartureTimeFormatted => DepartureTime?.ToString("yyyy. MM. dd. HH:mm") ?? "Még bent van";

        [JsonIgnore]
        public Guest Guest { get; set; }

        [JsonIgnore] 
        public Resident Host { get; set; }
    }
}