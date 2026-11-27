using TaskManagementAPI.Entities;

namespace TaskManagementAPI.DTO
{
    public class TaskItemDTO
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public TaskItemStatus Status { get; set; }
    }
}
