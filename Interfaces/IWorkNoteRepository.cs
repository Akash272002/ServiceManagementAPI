using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Interfaces
{
    public interface IWorkNoteRepository
    {
        Task<WorkNote> AddAsync(WorkNote workNote);
        Task<List<WorkNote>> GetByWorkOrderIdAsync(int workOrderId);
    }
}
