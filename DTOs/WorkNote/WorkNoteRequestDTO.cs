using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.WorkNote
{
    public class WorkNoteRequestDTO
    {
        [Required]
        [StringLength(2000)]
        public string Note { get; set; }

        public IFormFile? Attachement { get; set; }
    }
}
