using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.ServiceRequest
{
    public class ServiceRequestUpdateRequestDTO
    {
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
    }
}
