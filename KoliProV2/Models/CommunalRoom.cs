using Postgrest.Attributes;
using Postgrest.Models;

namespace KoliProV2.Models
{
    [Table("communal_rooms")]
    public class CommunalRoom : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("is_available")]
        public bool IsActive { get; set; } = true;

        [Column("max_capacity")]
        public int MaxCapacity { get; set; } = 999;
    }
}