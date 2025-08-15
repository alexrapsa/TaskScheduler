namespace TaskScheduler.Services
{
    public class TaskExecutionService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<TaskExecutionService> _logger;
        private readonly IConfiguration _configuration;
        private readonly TimeSpan _interval;

        public TaskExecutionService(IServiceProvider serviceProvider, ILogger<TaskExecutionService> logger, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _configuration = configuration;
            _interval = TimeSpan.FromMinutes(int.Parse(_configuration.GetSection("TimeInterval").Value));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Task execution service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessDueTasks();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing due tasks");
                }

                await Task.Delay(_interval, stoppingToken);
            }

            _logger.LogInformation("Task execution service stopped");
        }

        private async Task ProcessDueTasks()
        {
            using var scope = _serviceProvider.CreateScope();
            var taskService = scope.ServiceProvider.GetRequiredService<IScheduledTaskService>();

            var dueTasks = await taskService.GetDueTasksAsync();

            if (dueTasks.Any())
            {
                _logger.LogInformation("Processing {Count} due tasks", dueTasks.Count);

                foreach (var task in dueTasks)
                {
                    try
                    {
                        // Simulate task execution - in production, this would be the actual task logic
                        await ExecuteTask(task);
                        await taskService.MarkAsExecutedAsync(task.Id);
                    
                        _logger.LogInformation("Executed task: {TaskId} - {Title}", task.Id, task.Title);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to execute task: {TaskId} - {Title}", task.Id, task.Title);
                    }
                }
            }
        }

        private async Task ExecuteTask(Entities.ScheduledTask task)
        {
            // Simulate task execution by writing to a log file
            var logMessage = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] Executed Task: {task.Title} | Description: {task.Description ?? "No description"} | Scheduled: {task.ScheduledTime:yyyy-MM-dd HH:mm:ss}";
        
            var logPath = Path.Combine(Directory.GetCurrentDirectory(), "ExecutedTasks", "executed-tasks.log");
            
            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
            }
            await File.AppendAllTextAsync(logPath, logMessage + Environment.NewLine);
        
            _logger.LogInformation("Task execution logged: {TaskTitle}", task.Title);
        }
    }
}
