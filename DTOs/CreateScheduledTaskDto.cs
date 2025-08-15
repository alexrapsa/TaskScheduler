using System.ComponentModel.DataAnnotations;

namespace TaskScheduler.DTOs
{
    public class CreateScheduledTaskDto
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateTime ScheduledTime { get; set; }
    }
}
