using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SolarOps.Web.Models
{
    public class Asset : BaseEntity
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = null!; // 1

        [Required, StringLength(80)]
        public string Location { get; set; } = null!; // 2

        [Required, StringLength(60)]
        public string SerialNumber { get; set; } = null!; // 3

        [Required, StringLength(40)]
        public string AssetType { get; set; } = null!; // 4

        public DateTime CommissionedOn { get; set; } // 5 (sin valor por defecto)

        public ICollection<SensorReading>? Readings { get; set; }
        public ICollection<WorkOrder>? WorkOrders { get; set; }
        public ICollection<MaintenanceRule>? Rules { get; set; }
    }
}
