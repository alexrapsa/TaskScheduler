using Microsoft.EntityFrameworkCore;
using TaskScheduler.Data;
using TaskScheduler.DTOs;
using TaskScheduler.Entities;

namespace TaskScheduler.Services
{
    public class ScheduledTaskService : IScheduledTaskService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ScheduledTaskService> _logger;

        public ScheduledTaskService(AppDbContext context, ILogger<ScheduledTaskService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<ScheduledTaskDto>> CreateAsync(CreateScheduledTaskDto createDto)
        {
            try
            {
                var task = new ScheduledTask
                {
                    Id = Guid.NewGuid(),
                    Title = createDto.Title,
                    Description = createDto.Description,
                    ScheduledTime = createDto.ScheduledTime,
                    IsExecuted = false
                };

                _context.ScheduledTasks.Add(task);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created scheduled task with ID: {TaskId}", task.Id);

                return new ApiResponse<ScheduledTaskDto>
                {
                    Success = true,
                    Message = "Task created successfully",
                    Data = MapToDto(task)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating scheduled task");
                return new ApiResponse<ScheduledTaskDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the task",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<List<ScheduledTaskDto>>> GetAllAsync()
        {
            try
            {
                var tasks = await _context.ScheduledTasks
                    .OrderBy(t => t.ScheduledTime)
                    .ToListAsync();

                return new ApiResponse<List<ScheduledTaskDto>>
                {
                    Success = true,
                    Message = "Tasks retrieved successfully",
                    Data = tasks.Select(MapToDto).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving scheduled tasks");
                return new ApiResponse<List<ScheduledTaskDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving tasks",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<ScheduledTaskDto>> GetByIdAsync(Guid id)
        {
            try
            {
                var task = await _context.ScheduledTasks.FindAsync(id);

                if (task == null)
                {
                    return new ApiResponse<ScheduledTaskDto>
                    {
                        Success = false,
                        Message = "Task not found"
                    };
                }

                return new ApiResponse<ScheduledTaskDto>
                {
                    Success = true,
                    Message = "Task retrieved successfully",
                    Data = MapToDto(task)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving scheduled task with ID: {TaskId}", id);
                return new ApiResponse<ScheduledTaskDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the task",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<ScheduledTaskDto>> UpdateAsync(Guid id, UpdateScheduledTaskDto updateDto)
        {
            try
            {
                var task = await _context.ScheduledTasks.FindAsync(id);

                if (task == null)
                {
                    return new ApiResponse<ScheduledTaskDto>
                    {
                        Success = false,
                        Message = "Task not found"
                    };
                }

                if (task.IsExecuted)
                {
                    return new ApiResponse<ScheduledTaskDto>
                    {
                        Success = false,
                        Message = "Cannot update an executed task"
                    };
                }

                task.Title = updateDto.Title;
                task.Description = updateDto.Description;
                task.ScheduledTime = updateDto.ScheduledTime;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated scheduled task with ID: {TaskId}", id);

                return new ApiResponse<ScheduledTaskDto>
                {
                    Success = true,
                    Message = "Task updated successfully",
                    Data = MapToDto(task)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating scheduled task with ID: {TaskId}", id);
                return new ApiResponse<ScheduledTaskDto>
                {
                    Success = false,
                    Message = "An error occurred while updating the task",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
        {
            try
            {
                var task = await _context.ScheduledTasks.FindAsync(id);

                if (task == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Task not found"
                    };
                }

                if (task.IsExecuted)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Cannot delete an executed task"
                    };
                }

                _context.ScheduledTasks.Remove(task);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted scheduled task with ID: {TaskId}", id);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Task deleted successfully",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting scheduled task with ID: {TaskId}", id);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while deleting the task",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<List<ScheduledTask>> GetDueTasksAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.ScheduledTasks
                .Where(t => !t.IsExecuted && t.ScheduledTime <= now)
                .ToListAsync();
        }

        public async Task MarkAsExecutedAsync(Guid id)
        {
            var task = await _context.ScheduledTasks.FindAsync(id);
            if (task != null && !task.IsExecuted)
            {
                task.IsExecuted = true;
                task.ExecutedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        private static ScheduledTaskDto MapToDto(ScheduledTask task)
        {
            return new ScheduledTaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                ScheduledTime = task.ScheduledTime,
                IsExecuted = task.IsExecuted,
                ExecutedAt = task.ExecutedAt,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
    }
}
