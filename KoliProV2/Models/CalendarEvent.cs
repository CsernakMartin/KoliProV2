using System;
using System.Text.Json.Serialization;
using Postgrest.Models;
using Pg = Postgrest.Attributes;

namespace KoliProV2.Models
{
    [Pg.Table("calendar_events")]
    public class CalendarEvent : BaseModel
    {
        [Pg.PrimaryKey("id", false)]
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [Pg.Column("title")]
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [Pg.Column("start_time")]
        [JsonIgnore]
        public DateTime StartTime { get; set; }

        [Pg.Column("end_time")]
        [JsonIgnore]
        public DateTime EndTime { get; set; }

        [Pg.Column("color")]
        [JsonPropertyName("color")]
        public string Color { get; set; } = "#0078D7";

        [Newtonsoft.Json.JsonIgnore]
        [JsonPropertyName("start")]
        public string StartIso => StartTime.ToString("yyyy-MM-ddTHH:mm:ss");

        [Newtonsoft.Json.JsonIgnore]
        [JsonPropertyName("end")]
        public string EndIso => EndTime.ToString("yyyy-MM-ddTHH:mm:ss");
    }
}