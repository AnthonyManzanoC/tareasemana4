using System.ComponentModel.DataAnnotations;

namespace SolarOps.Web.Models
{
    public class WorkOrder : BaseEntity
    {
        public int AssetId { get; set; } // 1
        public Asset? Asset { get; set; }

        public int? TechnicianId { get; set; } // 2
        public Technician? Technician { get; set; }

        [Required, StringLength(140)]
        public string Title { get; set; } = null!; // 3 (sin valor por defecto)

        [Required, StringLength(20)]
        public string Status { get; set; } = null!; // 4

        [Required, StringLength(10)]
        public string Priority { get; set; } = null!; // 5
    }
}
