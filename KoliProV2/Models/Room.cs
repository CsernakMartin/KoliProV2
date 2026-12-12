using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Postgrest.Attributes;
using Postgrest.Models;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;

namespace KoliProV2.Models
{
    [Table("rooms")]
    public class Room : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("room_number")]
        public string RoomNumber { get; set; }

        [Column("floor")]
        public int Floor { get; set; }

        [Column("capacity")]
        public int Capacity { get; set; }

        [Column("room_type")]
        public string RoomType { get; set; }

        [JsonIgnore]
        public double UiWidth => RoomType == "Fürdő" ? 240 : 110;

        [JsonIgnore]
        public Visibility OccupancyVisibility => RoomType == "Szoba" ? Visibility.Visible : Visibility.Collapsed;

        [JsonIgnore]
        public string DisplayType => RoomType == "Szoba" ? "" : RoomType;


        [JsonIgnore]
        public int CurrentOccupancy { get; set; }

        [JsonIgnore]
        public ObservableCollection<Resident> Occupants { get; set; } = new();

        [JsonIgnore]
        public string StatusColor => CalculateColor();

        private string CalculateColor()
        {
            if (RoomType != "Szoba") return "#7F8C8D";

            return CurrentOccupancy switch
            {
                0 => "#2ECC71",
                1 => "#F1C40F",
                2 => "#E67E22", 
                _ => "#E74C3C"  
            };
        }
    }
}