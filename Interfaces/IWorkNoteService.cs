using ServiceManagementAPI.DTOs.WorkNote;

namespace ServiceManagementAPI.Interfaces
{
    public interface IWorkNoteService
    {
        Task<WorkNoteResponseDTO> AddWorkNoteAsync(int workOrderId,WorkNoteRequestDTO request,int createdBy);

        Task<List<WorkNoteResponseDTO>> GetWorkNotesAsync(int workOrderId);
    }
}
