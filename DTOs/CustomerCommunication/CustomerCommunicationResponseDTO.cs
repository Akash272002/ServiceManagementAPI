namespace ServiceManagementAPI.DTOs.CustomerCommunication
{
    public class CustomerCommunicationResponseDTO
    {
        public int Id { get; set; }

        public int ServiceRequestId { get; set; }

        public string CommunicationType { get; set; }

        public string Notes { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
