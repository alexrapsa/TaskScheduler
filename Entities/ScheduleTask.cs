
using System.ComponentModel.DataAnnotations;

namespace TaskScheduler.Entities
{
    public class ScheduledTask
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        public DateTime ScheduledTime { get; set; }

        public bool IsExecuted { get; set; }

        public DateTime? ExecutedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
