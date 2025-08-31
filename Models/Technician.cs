using System.ComponentModel.DataAnnotations;

namespace SolarOps.Web.Models
{
    public class Technician : BaseEntity
    {
        [Required, StringLength(120)]
        public string FullName { get; set; } = null!; // 1

        [Required, EmailAddress, StringLength(160)]
        public string Email { get; set; } = null!; // 2

        [Phone, StringLength(30)]
        public string? Phone { get; set; } // 3

        [Required, StringLength(20)]
        public string SkillLevel { get; set; } = null!; // 4

        [Required, StringLength(20)]
        public string BadgeId { get; set; } = null!; // 5

        public ICollection<WorkOrder>? WorkOrders { get; set; }
    }
}
