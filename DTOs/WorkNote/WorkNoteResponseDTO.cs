namespace ServiceManagementAPI.DTOs.WorkNote
{
    public class WorkNoteResponseDTO
    {
        public int Id { get; set; }

        public int WorkOrderId { get; set; }

        public string Note { get; set; }

        public string? FileName { get; set; }

        public string? FilePath { get; set; }

        public int CreatedBy { get; set; }

        public string CreatedByName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
