using System;
using Postgrest.Attributes;
using Postgrest.Models;
using Newtonsoft.Json;

namespace KoliProV2.Models
{
    [Table("issue_reports")] 
    public class IssueReport : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("reporter_name")]
        public string ReporterName { get; set; } 

        [Column("location")]
        public string Location { get; set; } 

        [Column("description")]
        public string Description { get; set; }

        [Column("reported_at")]
        public DateTime ReportedAt { get; set; } = DateTime.Now;

        [Column("recorded_by")]
        public string RecordedBy { get; set; } 

        [Column("is_resolved")]
        public bool IsResolved { get; set; } = false; 


        [JsonIgnore]
        public string ReportedAtFormatted => ReportedAt.ToString("yyyy. MM. dd. HH:mm");
    }
}