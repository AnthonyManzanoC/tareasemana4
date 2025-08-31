using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarOps.Web.Models
{
    public class SensorReading : BaseEntity
    {
        public int AssetId { get; set; } // 1
        public Asset? Asset { get; set; }

        [Required, StringLength(40)]
        public string Metric { get; set; } = null!; // 2

        [Column(TypeName = "decimal(18,2)")]
        public decimal Value { get; set; } // 3

        [Required, StringLength(20)]
        public string Unit { get; set; } = null!; // 4

        public DateTime ReadingTime { get; set; } // 5
    }
}
