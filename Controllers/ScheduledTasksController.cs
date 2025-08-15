using Microsoft.AspNetCore.Mvc;
using TaskScheduler.DTOs;
using TaskScheduler.Services;

namespace TaskScheduler.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduledTasksController : ControllerBase
    {
        private readonly IScheduledTaskService _taskService;

        public ScheduledTasksController(IScheduledTaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// Creates a new scheduled task
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ScheduledTaskDto>>> CreateTask(CreateScheduledTaskDto createDto)
        {
            var result = await _taskService.CreateAsync(createDto);

            if (result.Success)
                return CreatedAtAction(nameof(GetTask), new { id = result.Data!.Id }, result);

            return BadRequest(result);
        }

        /// <summary>
        /// Gets all scheduled tasks
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ScheduledTaskDto>>>> GetTasks()
        {
            var result = await _taskService.GetAllAsync();
            return Ok(result);
        }

        /// <summary>
        /// Gets a specific scheduled task by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<ScheduledTaskDto>>> GetTask(Guid id)
        {
            var result = await _taskService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return NotFound(result);
        }

        /// <summary>
        /// Updates an existing scheduled task
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<ScheduledTaskDto>>> UpdateTask(Guid id, UpdateScheduledTaskDto updateDto)
        {
            var result = await _taskService.UpdateAsync(id, updateDto);

            if (result.Success)
                return Ok(result);

            if (result.Message == "Task not found")
                return NotFound(result);

            return BadRequest(result);
        }

        /// <summary>
        /// Deletes a scheduled task
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteTask(Guid id)
        {
            var result = await _taskService.DeleteAsync(id);

            if (result.Success)
                return Ok(result);

            if (result.Message == "Task not found")
                return NotFound(result);

            return BadRequest(result);
        }
    }
}
