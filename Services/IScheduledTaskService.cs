using TaskScheduler.DTOs;
using TaskScheduler.Entities;

namespace TaskScheduler.Services
{
    public interface IScheduledTaskService
    {
        Task<ApiResponse<ScheduledTaskDto>> CreateAsync(CreateScheduledTaskDto createDto);
        Task<ApiResponse<List<ScheduledTaskDto>>> GetAllAsync();
        Task<ApiResponse<ScheduledTaskDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<ScheduledTaskDto>> UpdateAsync(Guid id, UpdateScheduledTaskDto updateDto);
        Task<ApiResponse<bool>> DeleteAsync(Guid id);
        Task<List<ScheduledTask>> GetDueTasksAsync();
        Task MarkAsExecutedAsync(Guid id);
    }
}
