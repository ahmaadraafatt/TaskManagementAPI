using System.ComponentModel.DataAnnotations;
using TaskManagementAPI.Entities;

namespace TaskManagementAPI.DTO
{
    public class TaskItemDTO
    {
        [Required, MaxLength(150)]
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        [EnumDataType(typeof(TaskItemStatus))]
        public TaskItemStatus Status { get; set; }
    }
}
