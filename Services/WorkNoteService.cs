using AutoMapper;
using ServiceManagementAPI.DTOs.WorkNote;
using ServiceManagementAPI.Helpers;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Services
{
    public class WorkNoteService : IWorkNoteService
    {
        private readonly IWorkNoteRepository _Noterepository;
        private readonly IWorkOrderRepository _Orderrepository;
        private readonly IWebHostEnvironment _environment;
        private readonly IMapper _mapper;

        public WorkNoteService(IWorkNoteRepository Noterepository, IMapper mapper,IWorkOrderRepository orderRepository, IWebHostEnvironment environment)
        {
            _Noterepository = Noterepository;
            _mapper = mapper;
            _Orderrepository = orderRepository;
            _environment = environment;
        }


        public async Task<WorkNoteResponseDTO> AddWorkNoteAsync(int workOrderId, WorkNoteRequestDTO request, int createdBy)
        {
            string? filePath = null;
            var WorkOrder = await _Orderrepository.getByidAsync(workOrderId);
            if(WorkOrder == null)
            {
                throw new Exception("Work order not found.");
            }

            if (request.Attachement != null)
            {
                WorkNoteFileHelper.ValidateFile(request.Attachement);
                filePath = await WorkNoteFileHelper.SaveFileAsync(request.Attachement, _environment.WebRootPath);
            }
            var workNote = _mapper.Map<WorkNote>(request);

            workNote.FileName = request.Attachement?.FileName;
            workNote.FilePath = filePath;
            workNote.WorkOrderId = workOrderId;
            workNote.CreatedBy = createdBy;
            workNote.CreatedAt = DateTime.Now;

           WorkNote savedWorkNote;
            try
            {
                savedWorkNote = await _Noterepository.AddAsync(workNote);
            }
            catch
            {
                if(filePath != null)
                {
                    WorkNoteFileHelper.DeleteFile(filePath, _environment.WebRootPath);
                }
                throw;
            }
            return _mapper.Map<WorkNoteResponseDTO>(savedWorkNote);
        }

        public async Task<List<WorkNoteResponseDTO?>> GetWorkNotesAsync(int workOrderId)
        {
            var WorkNotes = await _Noterepository.GetByWorkOrderIdAsync(workOrderId);
            if(WorkNotes == null)
            {
                throw new Exception("Work notes not found.");
            }

            return _mapper.Map<List<WorkNoteResponseDTO>>(WorkNotes);
        }

    }
}
