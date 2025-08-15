using FluentValidation;

namespace TaskScheduler.DTOs
{
    public class CreateScheduledTaskValidator : AbstractValidator<CreateScheduledTaskDto>
    {
        public CreateScheduledTaskValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");

            RuleFor(x => x.ScheduledTime)
                .Must(BeInFuture).WithMessage("Scheduled time must be in the future");
        }

        private bool BeInFuture(DateTime scheduledTime)
        {
            return scheduledTime > DateTime.UtcNow;
        }
    }
}
