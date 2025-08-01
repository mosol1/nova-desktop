using System.Diagnostics;
using System.Text.Json;
using Microsoft.Win32.TaskScheduler;
using Microsoft.AspNetCore.WebUtilities;
using WinTask = Microsoft.Win32.TaskScheduler.Task;
using AsyncTask = System.Threading.Tasks.Task;
using System.Runtime.Versioning;

namespace Nova.Cleaner.Services
{
    [SupportedOSPlatform("windows")]
    public class SchedulingService : ISchedulingService
    {
        private readonly string _dataPath;
        private readonly ILogger<SchedulingService> _logger;
        private readonly ICleanupService _cleanupService;
        private readonly INovaHubCommunicationService _novaHubService;

        public SchedulingService(
            ILogger<SchedulingService> logger,
            ICleanupService cleanupService,
            INovaHubCommunicationService novaHubService)
        {
            _logger = logger;
            _cleanupService = cleanupService;
            _novaHubService = novaHubService;
            _dataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Nova", "Cleaner", "Schedules");
            Directory.CreateDirectory(_dataPath);
        }

        public async Task<bool> CreateScheduledCleanupAsync(ScheduleConfig config)
        {
            try
            {
                _logger.LogInformation($"Creating scheduled cleanup: {config.Name}");

                // Validate configuration
                if (string.IsNullOrEmpty(config.Name))
                {
                    throw new ArgumentException("Schedule name cannot be empty");
                }

                // Calculate next execution time
                config.NextExecution = CalculateNextExecution(config);
                config.CreatedAt = DateTime.UtcNow;
                config.LastModified = DateTime.UtcNow;

                // Save schedule configuration
                await SaveScheduleConfigAsync(config);

                // Register with Windows Task Scheduler
                var taskRegistered = await RegisterWindowsTaskAsync(config);
                if (!taskRegistered)
                {
                    _logger.LogWarning($"Failed to register Windows task for schedule {config.Name}");
                }

                // Notify Nova Hub about new schedule
                var notification = new NovaNotification
                {
                    Title = "Cleanup Schedule Created",
                    Message = $"Scheduled cleanup '{config.Name}' has been created for {config.TimeOfDay:hh\\:mm} {config.Frequency.ToString().ToLower()}.",
                    Type = NotificationType.Information,
                    Priority = NotificationPriority.Normal,
                    Actions = new Dictionary<string, string>
                    {
                        {"view", $"nova-cleaner://schedule?id={config.Id}"},
                        {"test", $"nova-cleaner://schedule?id={config.Id}&action=test"}
                    }
                };

                await _novaHubService.SendNotificationAsync(notification);

                _logger.LogInformation($"Successfully created schedule {config.Name} with ID {config.Id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to create scheduled cleanup: {config.Name}");
                return false;
            }
        }

        public async Task<bool> UpdateScheduledCleanupAsync(Guid scheduleId, ScheduleConfig config)
        {
            try
            {
                var existingConfig = await GetScheduleAsync(scheduleId);
                if (existingConfig == null)
                {
                    _logger.LogWarning($"Schedule {scheduleId} not found for update");
                    return false;
                }

                config.Id = scheduleId;
                config.CreatedAt = existingConfig.CreatedAt;
                config.LastModified = DateTime.UtcNow;
                config.TotalExecutions = existingConfig.TotalExecutions;
                config.SuccessfulExecutions = existingConfig.SuccessfulExecutions;
                config.TotalBytesFreed = existingConfig.TotalBytesFreed;
                config.TotalExecutionTime = existingConfig.TotalExecutionTime;

                // Recalculate next execution
                config.NextExecution = CalculateNextExecution(config);

                await SaveScheduleConfigAsync(config);
                await UpdateWindowsTaskAsync(config);

                _logger.LogInformation($"Updated schedule {config.Name}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to update schedule {scheduleId}");
                return false;
            }
        }

        public async Task<bool> DeleteScheduledCleanupAsync(Guid scheduleId)
        {
            try
            {
                var config = await GetScheduleAsync(scheduleId);
                if (config == null)
                {
                    return false;
                }

                // Unregister from Windows Task Scheduler
                await UnregisterWindowsTaskAsync(scheduleId);

                // Delete schedule file
                var scheduleFile = Path.Combine(_dataPath, $"{scheduleId}.json");
                if (File.Exists(scheduleFile))
                {
                    File.Delete(scheduleFile);
                }

                _logger.LogInformation($"Deleted schedule {config.Name}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete schedule {scheduleId}");
                return false;
            }
        }

        public async Task<List<ScheduleConfig>> GetAllSchedulesAsync()
        {
            var schedules = new List<ScheduleConfig>();

            try
            {
                foreach (var file in Directory.GetFiles(_dataPath, "*.json"))
                {
                    try
                    {
                        var json = await File.ReadAllTextAsync(file);
                        var schedule = JsonSerializer.Deserialize<ScheduleConfig>(json);
                        if (schedule != null)
                        {
                            schedules.Add(schedule);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, $"Failed to load schedule from {file}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load schedules");
            }

            return schedules.OrderBy(s => s.CreatedAt).ToList();
        }

        public async Task<ScheduleConfig?> GetScheduleAsync(Guid scheduleId)
        {
            try
            {
                var scheduleFile = Path.Combine(_dataPath, $"{scheduleId}.json");
                if (!File.Exists(scheduleFile))
                {
                    return null;
                }

                var json = await File.ReadAllTextAsync(scheduleFile);
                return JsonSerializer.Deserialize<ScheduleConfig>(json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to load schedule {scheduleId}");
                return null;
            }
        }

        public async Task<bool> EnableScheduleAsync(Guid scheduleId)
        {
            var config = await GetScheduleAsync(scheduleId);
            if (config == null)
                return false;

            config.IsEnabled = true;
            config.LastModified = DateTime.UtcNow;
            config.NextExecution = CalculateNextExecution(config);

            await SaveScheduleConfigAsync(config);
            await UpdateWindowsTaskAsync(config);

            return true;
        }

        public async Task<bool> DisableScheduleAsync(Guid scheduleId)
        {
            var config = await GetScheduleAsync(scheduleId);
            if (config == null)
                return false;

            config.IsEnabled = false;
            config.LastModified = DateTime.UtcNow;
            config.NextExecution = null;

            await SaveScheduleConfigAsync(config);
            await UpdateWindowsTaskAsync(config);

            return true;
        }

        public async Task<ScheduleExecutionResult> ExecuteScheduledCleanupAsync(Guid scheduleId)
        {
            var result = new ScheduleExecutionResult
            {
                ScheduleId = scheduleId,
                StartTime = DateTime.UtcNow,
                Reason = ScheduleExecutionReason.Scheduled
            };

            try
            {
                var config = await GetScheduleAsync(scheduleId);
                if (config == null)
                {
                    result.Success = false;
                    result.Errors.Add("Schedule not found");
                    result.EndTime = DateTime.UtcNow;
                    return result;
                }

                _logger.LogInformation($"Executing scheduled cleanup: {config.Name}");

                // Update product status
                await _novaHubService.UpdateProductStatusAsync(ProductStatus.Cleaning);

                // Perform cleanup
                var cleanupResult = await _cleanupService.PerformCleanupAsync(config.CleanupSettings);
                result.CleanupResult = cleanupResult;
                result.Success = cleanupResult.Success;

                if (!cleanupResult.Success)
                {
                    result.Errors.AddRange(cleanupResult.Errors);
                }

                result.EndTime = DateTime.UtcNow;

                // Update schedule statistics
                config.TotalExecutions++;
                if (result.Success)
                {
                    config.SuccessfulExecutions++;
                    config.TotalBytesFreed += cleanupResult.TotalBytesFreed;
                }
                config.TotalExecutionTime += result.Duration;
                config.LastExecution = result.StartTime;
                config.NextExecution = CalculateNextExecution(config);

                await SaveScheduleConfigAsync(config);

                // Save execution history
                await SaveExecutionHistoryAsync(result);

                // Send completion notification
                if (config.NotifyOnCompletion && result.Success)
                {
                    var notification = new NovaNotification
                    {
                        Title = "Scheduled Cleanup Completed",
                        Message = $"'{config.Name}' completed successfully. Freed {cleanupResult.FormattedSize}.",
                        Type = NotificationType.Success,
                        Priority = NotificationPriority.Normal,
                        Actions = new Dictionary<string, string>
                        {
                            {"view", "nova-cleaner://history"},
                            {"schedule", "nova-cleaner://schedule/manage"}
                        }
                    };

                    await _novaHubService.SendNotificationAsync(notification);
                }
                else if (config.NotifyOnFailure && !result.Success)
                {
                    var notification = new NovaNotification
                    {
                        Title = "Scheduled Cleanup Failed",
                        Message = $"'{config.Name}' failed to complete. Check logs for details.",
                        Type = NotificationType.Error,
                        Priority = NotificationPriority.High,
                        Actions = new Dictionary<string, string>
                        {
                            {"retry", $"nova-cleaner://schedule?id={scheduleId}&action=execute"},
                            {"logs", "nova-cleaner://logs"}
                        }
                    };

                    await _novaHubService.SendNotificationAsync(notification);
                }

                // Update product status back to idle
                await _novaHubService.UpdateProductStatusAsync(ProductStatus.Idle);

                _logger.LogInformation($"Scheduled cleanup {config.Name} completed. Success: {result.Success}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to execute scheduled cleanup {scheduleId}");
                result.Success = false;
                result.EndTime = DateTime.UtcNow;
                result.Errors.Add($"Execution failed: {ex.Message}");

                await _novaHubService.UpdateProductStatusAsync(ProductStatus.Error);
                return result;
            }
        }

        public async Task<List<ScheduleExecutionHistory>> GetExecutionHistoryAsync(Guid scheduleId, int limit = 50)
        {
            var historyFile = Path.Combine(_dataPath, "execution_history.json");
            if (!File.Exists(historyFile))
                return new List<ScheduleExecutionHistory>();

            try
            {
                var json = await File.ReadAllTextAsync(historyFile);
                var allHistory = JsonSerializer.Deserialize<List<ScheduleExecutionHistory>>(json) ?? new List<ScheduleExecutionHistory>();
                
                return allHistory
                    .Where(h => h.ScheduleId == scheduleId)
                    .OrderByDescending(h => h.ExecutionTime)
                    .Take(limit)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load execution history");
                return new List<ScheduleExecutionHistory>();
            }
        }

        public async Task<DateTime?> GetNextExecutionTimeAsync(Guid scheduleId)
        {
            var config = await GetScheduleAsync(scheduleId);
            return config?.NextExecution;
        }

        public async Task<bool> RegisterWindowsTaskAsync(ScheduleConfig config)
        {
            try
            {
                using var taskService = new TaskService();
                
                // Remove existing task if it exists
                await UnregisterWindowsTaskAsync(config.Id);

                var taskName = $"Nova.Cleaner.{config.Id}";
                var taskDefinition = taskService.NewTask();

                // Set task properties
                taskDefinition.RegistrationInfo.Description = $"Nova Cleaner scheduled cleanup: {config.Name}";
                taskDefinition.RegistrationInfo.Author = "Nova Cleaner";
                taskDefinition.Settings.DisallowStartIfOnBatteries = false;
                taskDefinition.Settings.StopIfGoingOnBatteries = false;
                taskDefinition.Settings.RunOnlyIfIdle = config.RunOnlyWhenIdle;
                taskDefinition.Settings.ExecutionTimeLimit = TimeSpan.FromMinutes(config.MaxExecutionTimeMinutes);

                // Create trigger based on frequency
                switch (config.Frequency)
                {
                    case ScheduleFrequency.Daily:
                        var dailyTrigger = new DailyTrigger
                        {
                            StartBoundary = DateTime.Today.Add(config.TimeOfDay),
                            DaysInterval = 1
                        };
                        if (config.EndDate.HasValue)
                            dailyTrigger.EndBoundary = config.EndDate.Value;
                        taskDefinition.Triggers.Add(dailyTrigger);
                        break;

                    case ScheduleFrequency.Weekly:
                        var weeklyTrigger = new WeeklyTrigger
                        {
                            StartBoundary = DateTime.Today.Add(config.TimeOfDay),
                            DaysOfWeek = config.DayOfWeek.HasValue ? GetDaysOfWeekFlag(config.DayOfWeek.Value) : DaysOfTheWeek.Monday,
                            WeeksInterval = 1
                        };
                        if (config.EndDate.HasValue)
                            weeklyTrigger.EndBoundary = config.EndDate.Value;
                        taskDefinition.Triggers.Add(weeklyTrigger);
                        break;

                    case ScheduleFrequency.Monthly:
                        var monthlyTrigger = new MonthlyTrigger
                        {
                            StartBoundary = DateTime.Today.Add(config.TimeOfDay),
                            DaysOfMonth = config.DayOfMonth.HasValue ? new[] { config.DayOfMonth.Value } : new[] { 1 },
                            MonthsOfYear = MonthsOfTheYear.AllMonths
                        };
                        if (config.EndDate.HasValue)
                            monthlyTrigger.EndBoundary = config.EndDate.Value;
                        taskDefinition.Triggers.Add(monthlyTrigger);
                        break;

                    case ScheduleFrequency.OnSystemStartup:
                        taskDefinition.Triggers.Add(new BootTrigger());
                        break;

                    case ScheduleFrequency.OnSystemIdle:
                        var idleTrigger = new IdleTrigger();
                        taskDefinition.Triggers.Add(idleTrigger);
                        break;
                }

                // Create action to launch Nova Cleaner with schedule execution
                var executablePath = Environment.ProcessPath ?? "nova-cleaner.exe";
                var arguments = $"--schedule-execute {config.Id}";

                taskDefinition.Actions.Add(new ExecAction(executablePath, arguments));

                // Register the task
                taskService.RootFolder.RegisterTaskDefinition(
                    taskName,
                    taskDefinition,
                    TaskCreation.CreateOrUpdate,
                    null,
                    null,
                    TaskLogonType.InteractiveToken);

                _logger.LogInformation($"Registered Windows task for schedule {config.Name}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to register Windows task for schedule {config.Name}");
                return false;
            }
        }

        public async Task<bool> UnregisterWindowsTaskAsync(Guid scheduleId)
        {
            try
            {
                using var taskService = new TaskService();
                var taskName = $"Nova.Cleaner.{scheduleId}";
                
                            WinTask task = taskService.FindTask(taskName);
            if (task != null)
                {
                    taskService.RootFolder.DeleteTask(taskName);
                    _logger.LogInformation($"Unregistered Windows task for schedule {scheduleId}");
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to unregister Windows task for schedule {scheduleId}");
                return false;
            }
        }

        public async Task<bool> UpdateWindowsTaskAsync(ScheduleConfig config)
        {
            // For simplicity, we'll delete and recreate the task
            await UnregisterWindowsTaskAsync(config.Id);
            return config.IsEnabled ? await RegisterWindowsTaskAsync(config) : true;
        }

        public async Task<List<WindowsTaskInfo>> GetRegisteredTasksAsync()
        {
            var tasks = new List<WindowsTaskInfo>();

            try
            {
                using var taskService = new TaskService();
                
                            foreach (WinTask task in taskService.AllTasks)
            {
                if (task.Name.StartsWith("Nova.Cleaner."))
                    {
                        var scheduleIdStr = task.Name.Replace("Nova.Cleaner.", "");
                        if (Guid.TryParse(scheduleIdStr, out var scheduleId))
                        {
                            tasks.Add(new WindowsTaskInfo
                            {
                                Name = task.Name,
                                ScheduleId = scheduleId,
                                IsEnabled = task.Enabled,
                                NextRunTime = task.NextRunTime,
                                LastRunTime = task.LastRunTime,
                                Status = task.State.ToString(),
                                Path = task.Path
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get registered Windows tasks");
            }

            return tasks;
        }

        public async AsyncTask SendNotificationToNovaHubAsync(ScheduleNotification notification)
        {
            try
            {
                var novaNotification = new NovaNotification
                {
                    Title = notification.Title,
                    Message = notification.Message,
                    Type = notification.Type switch
                    {
                        ScheduleNotificationType.ScheduledCleanupDue => NotificationType.ScheduledTask,
                        ScheduleNotificationType.ScheduledCleanupCompleted => NotificationType.Success,
                        ScheduleNotificationType.ScheduledCleanupFailed => NotificationType.Error,
                        ScheduleNotificationType.LowDiskSpace => NotificationType.Warning,
                        _ => NotificationType.Information
                    },
                    Priority = notification.Priority switch
                    {
                        2 => NotificationPriority.Critical,
                        1 => NotificationPriority.High,
                        _ => NotificationPriority.Normal
                    },
                    Actions = notification.ActionButtons,
                    RequiresUserAction = notification.Type == ScheduleNotificationType.ScheduledCleanupDue
                };

                await _novaHubService.SendNotificationAsync(novaNotification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send notification to Nova Hub");
            }
        }

        public async AsyncTask RegisterProtocolHandlerAsync()
        {
            try
            {
                // Register nova-cleaner:// protocol handler
                var protocolKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"SOFTWARE\Classes\nova-cleaner");
                protocolKey.SetValue("", "Nova Cleaner Protocol");
                protocolKey.SetValue("URL Protocol", "");

                var commandKey = protocolKey.CreateSubKey(@"shell\open\command");
                var executablePath = Environment.ProcessPath ?? "nova-cleaner.exe";
                commandKey.SetValue("", $"\"{executablePath}\" --protocol \"%1\"");

                _logger.LogInformation("Registered nova-cleaner:// protocol handler");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to register protocol handler");
            }
        }

        public async Task<bool> HandleProtocolLaunchAsync(string[] args)
        {
            try
            {
                if (args.Length < 2 || args[0] != "--protocol")
                    return false;

                var protocolUrl = args[1];
                _logger.LogInformation($"Handling protocol launch: {protocolUrl}");

                if (!protocolUrl.StartsWith("nova-cleaner://"))
                    return false;

                var uri = new Uri(protocolUrl);
                var queryParams = QueryHelpers.ParseQuery(uri.Query);

                var command = new ProtocolCommand
                {
                    Action = uri.Host,
                    Parameters = queryParams.ToDictionary(k => k.Key, k => k.Value.ToString()),
                    SourceApplication = "Protocol Handler"
                };

                var response = await ProcessProtocolCommandAsync(command);
                return response.Success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to handle protocol launch");
                return false;
            }
        }

        public async Task<ProtocolResponse> ProcessProtocolCommandAsync(ProtocolCommand command)
        {
            var response = new ProtocolResponse
            {
                RequestId = command.RequestId
            };

            try
            {
                switch (command.Action.ToLowerInvariant())
                {
                    case "scan":
                        await HandleScanCommand(command, response);
                        break;

                    case "cleanup":
                        await HandleCleanupCommand(command, response);
                        break;

                    case "schedule":
                        await HandleScheduleCommand(command, response);
                        break;

                    default:
                        response.Success = false;
                        response.ErrorCode = "UNKNOWN_ACTION";
                        response.Message = $"Unknown action: {command.Action}";
                        break;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrorCode = "PROCESSING_ERROR";
                response.Message = ex.Message;
                _logger.LogError(ex, $"Failed to process protocol command: {command.Action}");
            }

            return response;
        }

        public async Task<ScheduleHealthReport> GetScheduleHealthReportAsync()
        {
            var schedules = await GetAllSchedulesAsync();
            var report = new ScheduleHealthReport
            {
                TotalSchedules = schedules.Count,
                ActiveSchedules = schedules.Count(s => s.IsEnabled),
                FailedSchedules = schedules.Count(s => s.TotalExecutions > 0 && s.SuccessfulExecutions / (double)s.TotalExecutions < 0.8),
                OverdueSchedules = schedules.Count(s => s.NextExecution.HasValue && s.NextExecution.Value < DateTime.UtcNow),
                NextScheduledCleanup = schedules.Where(s => s.NextExecution.HasValue).Min(s => s.NextExecution)
            };

            if (report.TotalSchedules > 0)
            {
                var totalExecutions = schedules.Sum(s => s.TotalExecutions);
                var totalSuccessful = schedules.Sum(s => s.SuccessfulExecutions);
                report.OverallSuccessRate = totalExecutions > 0 ? (totalSuccessful / (double)totalExecutions) * 100 : 100;
            }

            foreach (var schedule in schedules)
            {
                var healthItem = new ScheduleHealthItem
                {
                    ScheduleId = schedule.Id,
                    Name = schedule.Name,
                    LastSuccessfulRun = schedule.LastExecution,
                    ConsecutiveFailures = CalculateConsecutiveFailures(schedule.Id)
                };

                if (!schedule.IsEnabled)
                    healthItem.Status = ScheduleHealthStatus.Disabled;
                else if (schedule.NextExecution.HasValue && schedule.NextExecution.Value < DateTime.UtcNow.AddHours(-1))
                    healthItem.Status = ScheduleHealthStatus.Overdue;
                else if (healthItem.ConsecutiveFailures >= 3)
                    healthItem.Status = ScheduleHealthStatus.Error;
                else if (healthItem.ConsecutiveFailures > 0)
                    healthItem.Status = ScheduleHealthStatus.Warning;
                else
                    healthItem.Status = ScheduleHealthStatus.Healthy;

                report.ScheduleHealth.Add(healthItem);
            }

            return report;
        }

        public async Task<List<ScheduleWarning>> GetScheduleWarningsAsync()
        {
            var warnings = new List<ScheduleWarning>();
            var schedules = await GetAllSchedulesAsync();

            foreach (var schedule in schedules)
            {
                // Check for overdue schedules
                if (schedule.IsEnabled && schedule.NextExecution.HasValue && schedule.NextExecution.Value < DateTime.UtcNow.AddHours(-1))
                {
                    warnings.Add(new ScheduleWarning
                    {
                        ScheduleId = schedule.Id,
                        ScheduleName = schedule.Name,
                        Type = ScheduleWarningType.ScheduleOverdue,
                        Message = $"Schedule '{schedule.Name}' is overdue for execution",
                        Severity = ScheduleWarningSeverity.High
                    });
                }

                // Check for consecutive failures
                var consecutiveFailures = CalculateConsecutiveFailures(schedule.Id);
                if (consecutiveFailures >= 3)
                {
                    warnings.Add(new ScheduleWarning
                    {
                        ScheduleId = schedule.Id,
                        ScheduleName = schedule.Name,
                        Type = ScheduleWarningType.ConsecutiveFailures,
                        Message = $"Schedule '{schedule.Name}' has {consecutiveFailures} consecutive failures",
                        Severity = ScheduleWarningSeverity.Critical
                    });
                }
            }

            return warnings;
        }

        public async AsyncTask ValidateAllSchedulesAsync()
        {
            var schedules = await GetAllSchedulesAsync();
            var windowsTasks = await GetRegisteredTasksAsync();

            foreach (var schedule in schedules)
            {
                // Check if Windows task exists
                if (!windowsTasks.Any(t => t.ScheduleId == schedule.Id))
                {
                    _logger.LogWarning($"Windows task missing for schedule {schedule.Name}, recreating...");
                    if (schedule.IsEnabled)
                    {
                        await RegisterWindowsTaskAsync(schedule);
                    }
                }

                // Update next execution if needed
                var calculatedNext = CalculateNextExecution(schedule);
                if (schedule.NextExecution != calculatedNext)
                {
                    schedule.NextExecution = calculatedNext;
                    await SaveScheduleConfigAsync(schedule);
                }
            }
        }

        // Private helper methods

        private async AsyncTask SaveScheduleConfigAsync(ScheduleConfig config)
        {
            var scheduleFile = Path.Combine(_dataPath, $"{config.Id}.json");
            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(scheduleFile, json);
        }

        private DateTime? CalculateNextExecution(ScheduleConfig config)
        {
            if (!config.IsEnabled)
                return null;

            var now = DateTime.Now;
            var today = now.Date;

            return config.Frequency switch
            {
                ScheduleFrequency.Daily => today.Add(config.TimeOfDay) > now ? today.Add(config.TimeOfDay) : today.AddDays(1).Add(config.TimeOfDay),
                ScheduleFrequency.Weekly => CalculateNextWeeklyExecution(config, now),
                ScheduleFrequency.Monthly => CalculateNextMonthlyExecution(config, now),
                ScheduleFrequency.Once => config.StartDate ?? now.AddMinutes(1),
                _ => null
            };
        }

        private DateTime CalculateNextWeeklyExecution(ScheduleConfig config, DateTime now)
        {
            var targetDay = config.DayOfWeek ?? DayOfWeek.Monday;
            var daysUntilTarget = ((int)targetDay - (int)now.DayOfWeek + 7) % 7;
            
            var targetDate = now.Date.AddDays(daysUntilTarget).Add(config.TimeOfDay);
            
            if (targetDate <= now)
                targetDate = targetDate.AddDays(7);

            return targetDate;
        }

        private DateTime CalculateNextMonthlyExecution(ScheduleConfig config, DateTime now)
        {
            var targetDay = config.DayOfMonth ?? 1;
            var targetDate = new DateTime(now.Year, now.Month, Math.Min(targetDay, DateTime.DaysInMonth(now.Year, now.Month))).Add(config.TimeOfDay);
            
            if (targetDate <= now)
            {
                var nextMonth = now.AddMonths(1);
                targetDate = new DateTime(nextMonth.Year, nextMonth.Month, Math.Min(targetDay, DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month))).Add(config.TimeOfDay);
            }

            return targetDate;
        }

        private DaysOfTheWeek GetDaysOfWeekFlag(DayOfWeek dayOfWeek)
        {
            return dayOfWeek switch
            {
                DayOfWeek.Sunday => DaysOfTheWeek.Sunday,
                DayOfWeek.Monday => DaysOfTheWeek.Monday,
                DayOfWeek.Tuesday => DaysOfTheWeek.Tuesday,
                DayOfWeek.Wednesday => DaysOfTheWeek.Wednesday,
                DayOfWeek.Thursday => DaysOfTheWeek.Thursday,
                DayOfWeek.Friday => DaysOfTheWeek.Friday,
                DayOfWeek.Saturday => DaysOfTheWeek.Saturday,
                _ => DaysOfTheWeek.Monday
            };
        }

        private async AsyncTask SaveExecutionHistoryAsync(ScheduleExecutionResult result)
        {
            var historyFile = Path.Combine(_dataPath, "execution_history.json");
            var history = new List<ScheduleExecutionHistory>();

            if (File.Exists(historyFile))
            {
                try
                {
                    var json = await File.ReadAllTextAsync(historyFile);
                    history = JsonSerializer.Deserialize<List<ScheduleExecutionHistory>>(json) ?? new List<ScheduleExecutionHistory>();
                }
                catch { /* Start with empty history */ }
            }

            var historyEntry = new ScheduleExecutionHistory
            {
                ScheduleId = result.ScheduleId,
                ExecutionTime = result.StartTime,
                Duration = result.Duration,
                Success = result.Success,
                BytesFreed = result.CleanupResult?.TotalBytesFreed ?? 0,
                FilesDeleted = result.CleanupResult?.FilesDeleted ?? 0,
                Reason = result.Reason,
                ErrorMessage = result.Success ? null : string.Join("; ", result.Errors)
            };

            history.Insert(0, historyEntry);
            history = history.Take(1000).ToList(); // Keep last 1000 executions

            var updatedJson = JsonSerializer.Serialize(history, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(historyFile, updatedJson);
        }

        private int CalculateConsecutiveFailures(Guid scheduleId)
        {
            // This would examine recent execution history for consecutive failures
            // For simplicity, returning 0 here
            return 0;
        }

        private async AsyncTask HandleScanCommand(ProtocolCommand command, ProtocolResponse response)
        {
            var scanType = command.Parameters.GetValueOrDefault("type", "quick");
            var autoStart = command.Parameters.GetValueOrDefault("autostart", "false") == "true";

            response.Success = true;
            response.Message = $"Launching {scanType} scan";
            response.Data["scanType"] = scanType;
            response.Data["autoStart"] = autoStart;

            // This would trigger the frontend to start a scan
            await _novaHubService.UpdateProductStatusAsync(ProductStatus.Scanning);
        }

        private async AsyncTask HandleCleanupCommand(ProtocolCommand command, ProtocolResponse response)
        {
            var categories = command.Parameters.GetValueOrDefault("categories", "");
            var autoStart = command.Parameters.GetValueOrDefault("autostart", "false") == "true";

            response.Success = true;
            response.Message = "Launching cleanup";
            response.Data["categories"] = categories;
            response.Data["autoStart"] = autoStart;

            // This would trigger the frontend to start cleanup
            await _novaHubService.UpdateProductStatusAsync(ProductStatus.Cleaning);
        }

        private async AsyncTask HandleScheduleCommand(ProtocolCommand command, ProtocolResponse response)
        {
            var action = command.Parameters.GetValueOrDefault("action", "view");
            var scheduleIdStr = command.Parameters.GetValueOrDefault("id", "");

            if (Guid.TryParse(scheduleIdStr, out var scheduleId))
            {
                switch (action.ToLowerInvariant())
                {
                    case "execute":
                        var result = await ExecuteScheduledCleanupAsync(scheduleId);
                        response.Success = result.Success;
                        response.Message = result.Success ? "Schedule executed successfully" : "Schedule execution failed";
                        response.Data["executionResult"] = result;
                        break;

                    default:
                        response.Success = true;
                        response.Message = "Schedule action processed";
                        break;
                }
            }
            else
            {
                response.Success = false;
                response.ErrorCode = "INVALID_SCHEDULE_ID";
                response.Message = "Invalid schedule ID provided";
            }
        }
    }
} 