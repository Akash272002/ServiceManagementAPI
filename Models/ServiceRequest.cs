using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string RequestNumber { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [StringLength(30)]
        public string Category { get; set; }

        [Required]
        [StringLength(20)]
        public string Priority { get; set; }

        [Required]
        [StringLength(20)]
        public string Source { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        [StringLength(500)]
        public string? RejectedReason { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }
        public User CreatedByUser { get; set; }
    }
}
