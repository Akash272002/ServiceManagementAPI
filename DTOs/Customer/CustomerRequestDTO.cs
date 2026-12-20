using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.Customer
{
    public class CustomerRequestDTO
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [Required]
        [StringLength(100)]
        public string MobileNo { get; set; }
        [StringLength(150)]
        public string? Email { get; set; }
        [StringLength(250)]
        public string Address { get; set; }
    }
}
