using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.Models
{
    public class CustomerCommunication
    {
        public int Id { get; set; }
        [Required]
        public int ServiceRequestId { get; set; }

        [Required, StringLength(20)]
        public string CommunicationType { get; set; }

        [Required, StringLength(1000)]
        public string Notes { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }
        public ServiceRequest ServiceRequest { get; set; }

        public User CreatedByUser { get; set; }

    }
}
