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
        public async Task<IActionResult> GetTasks()
        {
            var results = await _dbContext.TaskItems.AsNoTracking().ToListAsync();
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
            return CreatedAtAction(nameof(GetTasks), task);
        }
    }
}
