using System;

namespace KoliProV2.Models
{
    public class GlobalActivityItem
    {
        public DateTime Timestamp { get; set; }
        public string TimestampText => Timestamp.ToString("yyyy. MM. dd. HH:mm");
        public string Category { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string RecordedBy { get; set; }
        public bool IsActiveAlert { get; set; }
        public Guest RelatedGuest { get; set; }
    }
}