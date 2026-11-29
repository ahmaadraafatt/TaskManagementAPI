using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        [Required, MaxLength(150)]
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DueDate { get; set; }
        public TaskItemStatus Status { get; set; } = TaskItemStatus.NotStarted;

    }
}
