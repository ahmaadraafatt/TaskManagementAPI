using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTO;
using TaskManagementAPI.Entities;

namespace TaskManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public TasksController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks([FromQuery] TaskItemStatus? taskItemStatus)
        {
            var query = _dbContext.TaskItems.AsNoTracking();
            if (taskItemStatus.HasValue)
            {
                query = query.Where(task => task.Status == taskItemStatus.Value);
            }
            var results = await query.ToListAsync();
            return Ok(results);
        }
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] TaskItemDTO taskItemDto)
        {
            var task = new TaskItem
            {
                Title = taskItemDto.Title,
                Description = taskItemDto.Description,
                DueDate = taskItemDto.DueDate,
                Status = taskItemDto.Status
            };
            _dbContext.TaskItems.Add(task);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await _dbContext.TaskItems.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> EditTask(int id, [FromBody] TaskItemDTO taskitemDto)
        {
            var task = await _dbContext.TaskItems.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            task.Title = taskitemDto.Title;
            task.Description = taskitemDto.Description;
            task.Status = taskitemDto.Status;
            task.DueDate = taskitemDto.DueDate;
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _dbContext.TaskItems.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            _dbContext.TaskItems.Remove(task);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
