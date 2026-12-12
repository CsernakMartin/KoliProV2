using Postgrest.Attributes;
using Postgrest.Models;
using System;

namespace KoliProV2.Models
{
    [Table("porters")]
    public class Porter : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("username")]
        public string Username { get; set; }

        [Column("full_name")]
        public string FullName { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}