using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using ServiceManagementAPI.Data;
using ServiceManagementAPI.DTOs.WorkOrder;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Repositories
{
    public class WorkOrderRepository: IWorkOrderRepository
    {

        private AppDbContext _context;

        public WorkOrderRepository(AppDbContext context){
            _context = context;
        }

        public async Task<int> GetNextWorkOrderNumberAsync()
        {
            var connection = _context.Database.GetDbConnection();

            await connection.OpenAsync();
            using var command = connection.CreateCommand();

            command.CommandText = "select next value for WorkOrderNumberSequence";

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<WorkOrder> AddAsync(WorkOrder workOrder)
        {
            _context.WorkOrders.Add(workOrder);
            await _context.SaveChangesAsync();
            return workOrder;
        }

        public async Task<bool> ExistsByServiceRequestIdAsync(int ServiceRequestId)
        {
           return await _context.WorkOrders.AnyAsync(wo => wo.ServiceRequestId == ServiceRequestId);
        }

        public async Task<WorkOrder?> getByidAsync(int id)
        {
            return await _context.WorkOrders.FirstOrDefaultAsync(wo => wo.Id == id);
        }

        public async Task<(List<WorkOrder> WorkOrders, int TotalCount)> GetAllAsync(WorkOrderQueryRequestDTO request)
        {
            var query = _context.WorkOrders.AsQueryable();

            //search
            if (!string.IsNullOrWhiteSpace(request.search))
            {
                query = query.Where(wo =>
                wo.WorkOrderNumber.Contains(request.search) ||
                wo.WorkDescription.Contains(request.search));
            }

            // priority filter

            if (!string.IsNullOrWhiteSpace(request.Priority))
            {
                query = query.Where(wo =>
                wo.Priority.Contains(request.Priority));
            }
            //fillter by status

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(wo =>
                wo.Status.Contains(request.Status));
            }
            //filter by assigned to user id
            if (request.AssignedToUserId.HasValue)
            {
                query = query.Where(wo =>
                wo.AssignedToUserId == request.AssignedToUserId.Value); // It need to be check by removing .Value when develope frontend 
            }
            //Due date filter
            if (request.DueDate.HasValue)
            {
                query = query.Where(wo =>
                wo.DueDate.Date == request.DueDate.Value.Date);
            }

            //Total record count 

            var totalcount = await query.CountAsync();

            //sorting

            if(request.SortBy == "DueDate")
            {
                query = request.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(wo => wo.DueDate)
                    : query.OrderBy(wo => wo.DueDate);
            }

            else if(request.SortBy == "Priority")
            {
                query = request.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(wo => wo.Priority)
                    : query.OrderBy(wo => wo.Priority);
            }
            else 
            {
                query = request.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(wo => wo.Id)
                    : query.OrderBy(wo => wo.Id);
            }

            //pagination

            var WorkOrders = await query
               .Include(wo=>wo.ServiceRequest)              
               .Include(wo=>wo.AssignedToUser)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize).ToListAsync();

            return (WorkOrders, totalcount);
        }

       public async Task<WorkOrder> UpdateAsync(WorkOrder workOrder)
        {
            _context.WorkOrders.Update(workOrder);
            await _context.SaveChangesAsync();
            return workOrder;
        }

        public async Task<WorkOrder> AddWithHistoryAsync(WorkOrder WorkOrder, WorkOrderStatusHistory history)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.WorkOrders.Add(WorkOrder);
                await _context.SaveChangesAsync();

                history.WorkOrderId = WorkOrder.Id;

                _context.WorkOrderStatusHistory.Add(history);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return WorkOrder;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<WorkOrder> UpdateStatusWithHistoryAsync(WorkOrder workOrder,WorkOrderStatusHistory history)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.WorkOrders.Update(workOrder);

                _context.WorkOrderStatusHistory.Add(history);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return workOrder;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<WorkOrder?>GetDetailsByIdAsync(int id)
        {
            return await _context.WorkOrders
                .Include(wo => wo.ServiceRequest)
                    .ThenInclude(sr => sr.Customer)
                .Include(wo => wo.AssignedToUser)
                .Include(wo => wo.CreatedByUser)
                .FirstOrDefaultAsync(wo => wo.Id == id);
        }
    }
}
