using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.Models
{
    public class Customer
    {
       
        public int Id { get; set; }
        [StringLength(20)]
        public string CustomerCode { get; set; } = string.Empty;
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [StringLength(15)]
        public string MobileNo {  get; set; }   =string.Empty;
        [StringLength(150)]
        public string? Email {  get; set; }
        [StringLength(250)]
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}
