using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarOps.Web.Models
{
    public class MaintenanceRule : BaseEntity
    {
        public int AssetId { get; set; } // 1
        public Asset? Asset { get; set; }

        [Required, StringLength(40)]
        public string Metric { get; set; } = null!; // 2

        [Column(TypeName = "decimal(18,2)")]
        public decimal Threshold { get; set; } // 3

        [Required, StringLength(2)]
        public string Comparison { get; set; } = null!; // 4

        public bool AutoCreateWorkOrder { get; set; } // 5 (deja que DB/usuario lo defina)
    }
}
