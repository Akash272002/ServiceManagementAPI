using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.CustomerCommunication
{
    public class CustomerCommunicationRequestDTO
    {

        [Required]
        [StringLength(20)]
        public string CommunicationType { get; set; }

        [Required]
        [StringLength(1000)]
        public string Notes { get; set; }
    }
}
