
using System;
using System.ComponentModel.DataAnnotations;

namespace SolarOps.Web.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }
}
