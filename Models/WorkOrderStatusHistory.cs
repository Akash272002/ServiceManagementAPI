using Microsoft.AspNetCore.Components.Web;
using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.Models
{
    public class WorkOrderStatusHistory
    {
        public int id { get; set; }

        [Required]
        public int WorkOrderId { get; set; }

        [StringLength(20)]
        public string? OldStatus { get; set; }

        [Required]
        [StringLength(20)]
        public string NewStatus { get; set; }

        [Required]
        public int ChangedBy {  get; set; }
    
        public DateTime ChangedAt {  get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }

        public WorkOrder WorkOrder { get; set; }
        public User ChangedByUser { get; set; }
    }
}
