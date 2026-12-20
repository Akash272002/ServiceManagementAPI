using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.Data;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Repositories
{
    public class WorkNoteRepository:IWorkNoteRepository
    {
        private readonly AppDbContext _context;

        public WorkNoteRepository(AppDbContext context)
        {
            _context = context;
        }

       public async Task<WorkNote> AddAsync(WorkNote workNote)
        {
            _context.WorkNotes.Add(workNote);
            await _context.SaveChangesAsync();
            await _context.Entry(workNote) // load the User data in saved work noten for map the createdbyName in response dto and it mapped in service
                .Reference(wn => wn.CreatedByUser)
                .LoadAsync();
            return workNote;
        }

        public async Task<List<WorkNote>> GetByWorkOrderIdAsync(int workOrderId)
        {
            return await _context.WorkNotes
                .Include(wn => wn.CreatedByUser)
                .Where(wn => wn.WorkOrderId == workOrderId)
                .OrderBy(wn=>wn.CreatedAt)
                .ToListAsync();
        }

    }
}
