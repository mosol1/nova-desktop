using Microsoft.AspNetCore.Mvc;
using Nova.Cleaner.Services;
using System.Runtime.Versioning;

namespace Nova.Cleaner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [SupportedOSPlatform("windows")]
    public class ScheduleController : ControllerBase
    {
        private readonly ISchedulingService _schedulingService;
        private readonly INovaHubCommunicationService _hubService;
        private readonly ILogger<ScheduleController> _logger;

        public ScheduleController(
            ISchedulingService schedulingService,
            INovaHubCommunicationService hubService,
            ILogger<ScheduleController> logger)
        {
            _schedulingService = schedulingService;
            _hubService = hubService;
            _logger = logger;
        }

        // Get all schedules
        [HttpGet]
        public async Task<IActionResult> GetAllSchedules()
        {
            try
            {
                var schedules = await _schedulingService.GetAllSchedulesAsync();
                var response = schedules.Select(s => new
                {
                    id = s.Id,
                    name = s.Name,
                    description = s.Description,
                    isEnabled = s.IsEnabled,
                    frequency = s.Frequency.ToString(),
                    timeOfDay = s.TimeOfDay.ToString(@"hh\:mm"),
                    dayOfWeek = s.DayOfWeek?.ToString(),
                    dayOfMonth = s.DayOfMonth,
                    nextExecution = s.NextExecution,
                    lastExecution = s.LastExecution,
                    totalExecutions = s.TotalExecutions,
                    successfulExecutions = s.SuccessfulExecutions,
                    successRate = s.TotalExecutions > 0 ? (s.SuccessfulExecutions / (double)s.TotalExecutions) * 100 : 100,
                    totalBytesFreed = s.TotalBytesFreed,
                    formattedBytesFreed = FormatBytes(s.TotalBytesFreed),
                    createdAt = s.CreatedAt,
                    cleanupSettings = s.CleanupSettings,
                    notifyOnCompletion = s.NotifyOnCompletion,
                    notifyOnFailure = s.NotifyOnFailure,
                    runOnlyWhenIdle = s.RunOnlyWhenIdle,
                    maxExecutionTimeMinutes = s.MaxExecutionTimeMinutes
                }).ToArray();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve schedules");
                return StatusCode(500, new { error = "Failed to retrieve schedules", details = ex.Message });
            }
        }

        // Get specific schedule
        [HttpGet("{scheduleId}")]
        public async Task<IActionResult> GetSchedule(Guid scheduleId)
        {
            try
            {
                var schedule = await _schedulingService.GetScheduleAsync(scheduleId);
                if (schedule == null)
                {
                    return NotFound(new { error = "Schedule not found" });
                }

                return Ok(schedule);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve schedule");
                return StatusCode(500, new { error = "Failed to retrieve schedule", details = ex.Message });
            }
        }

        // Create new schedule
        [HttpPost]
        public async Task<IActionResult> CreateSchedule([FromBody] ScheduleConfig config)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(config.Name))
                {
                    return BadRequest(new { error = "Schedule name is required" });
                }

                var success = await _schedulingService.CreateScheduledCleanupAsync(config);
                if (success)
                {
                    _logger.LogInformation($"Created schedule: {config.Name}");
                    return Ok(new 
                    { 
                        success = true, 
                        scheduleId = config.Id, 
                        message = "Schedule created successfully",
                        schedule = config
                    });
                }

                return BadRequest(new { error = "Failed to create schedule" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create schedule");
                return StatusCode(500, new { error = "Failed to create schedule", details = ex.Message });
            }
        }

        // Update existing schedule
        [HttpPut("{scheduleId}")]
        public async Task<IActionResult> UpdateSchedule(Guid scheduleId, [FromBody] ScheduleConfig config)
        {
            try
            {
                var success = await _schedulingService.UpdateScheduledCleanupAsync(scheduleId, config);
                if (success)
                {
                    _logger.LogInformation($"Updated schedule: {scheduleId}");
                    return Ok(new { success = true, message = "Schedule updated successfully" });
                }

                return NotFound(new { error = "Schedule not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update schedule");
                return StatusCode(500, new { error = "Failed to update schedule", details = ex.Message });
            }
        }

        // Delete schedule
        [HttpDelete("{scheduleId}")]
        public async Task<IActionResult> DeleteSchedule(Guid scheduleId)
        {
            try
            {
                var success = await _schedulingService.DeleteScheduledCleanupAsync(scheduleId);
                if (success)
                {
                    _logger.LogInformation($"Deleted schedule: {scheduleId}");
                    return Ok(new { success = true, message = "Schedule deleted successfully" });
                }

                return NotFound(new { error = "Schedule not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete schedule");
                return StatusCode(500, new { error = "Failed to delete schedule", details = ex.Message });
            }
        }

        // Enable schedule
        [HttpPost("{scheduleId}/enable")]
        public async Task<IActionResult> EnableSchedule(Guid scheduleId)
        {
            try
            {
                var success = await _schedulingService.EnableScheduleAsync(scheduleId);
                if (success)
                {
                    _logger.LogInformation($"Enabled schedule: {scheduleId}");
                    return Ok(new { success = true, message = "Schedule enabled successfully" });
                }

                return NotFound(new { error = "Schedule not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enable schedule");
                return StatusCode(500, new { error = "Failed to enable schedule", details = ex.Message });
            }
        }

        // Disable schedule
        [HttpPost("{scheduleId}/disable")]
        public async Task<IActionResult> DisableSchedule(Guid scheduleId)
        {
            try
            {
                var success = await _schedulingService.DisableScheduleAsync(scheduleId);
                if (success)
                {
                    _logger.LogInformation($"Disabled schedule: {scheduleId}");
                    return Ok(new { success = true, message = "Schedule disabled successfully" });
                }

                return NotFound(new { error = "Schedule not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to disable schedule");
                return StatusCode(500, new { error = "Failed to disable schedule", details = ex.Message });
            }
        }

        // Execute schedule manually
        [HttpPost("{scheduleId}/execute")]
        public async Task<IActionResult> ExecuteSchedule(Guid scheduleId)
        {
            try
            {
                _logger.LogInformation($"Manually executing schedule: {scheduleId}");
                var result = await _schedulingService.ExecuteScheduledCleanupAsync(scheduleId);
                
                return Ok(new
                {
                    success = result.Success,
                    scheduleId = result.ScheduleId,
                    startTime = result.StartTime,
                    endTime = result.EndTime,
                    duration = result.Duration.TotalMinutes,
                    cleanupResult = result.CleanupResult != null ? new
                    {
                        bytesFreed = result.CleanupResult.TotalBytesFreed,
                        formattedSize = result.CleanupResult.FormattedSize,
                        filesDeleted = result.CleanupResult.FilesDeleted,
                        tasksCompleted = result.CleanupResult.TasksCompleted
                    } : null,
                    errors = result.Errors,
                    warnings = result.Warnings
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to execute schedule");
                return StatusCode(500, new { error = "Failed to execute schedule", details = ex.Message });
            }
        }

        // Get schedule execution history
        [HttpGet("{scheduleId}/history")]
        public async Task<IActionResult> GetScheduleHistory(Guid scheduleId, [FromQuery] int limit = 20)
        {
            try
            {
                var history = await _schedulingService.GetExecutionHistoryAsync(scheduleId, limit);
                var response = history.Select(h => new
                {
                    id = h.Id,
                    scheduleId = h.ScheduleId,
                    executionTime = h.ExecutionTime,
                    duration = h.Duration.TotalMinutes,
                    success = h.Success,
                    bytesFreed = h.BytesFreed,
                    formattedSize = h.FormattedSize,
                    filesDeleted = h.FilesDeleted,
                    reason = h.Reason.ToString(),
                    errorMessage = h.ErrorMessage
                }).ToArray();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve schedule history");
                return StatusCode(500, new { error = "Failed to retrieve schedule history", details = ex.Message });
            }
        }

        // Get schedule health report
        [HttpGet("health")]
        public async Task<IActionResult> GetScheduleHealth()
        {
            try
            {
                var healthReport = await _schedulingService.GetScheduleHealthReportAsync();
                return Ok(healthReport);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve schedule health");
                return StatusCode(500, new { error = "Failed to retrieve schedule health", details = ex.Message });
            }
        }

        // Get schedule warnings
        [HttpGet("warnings")]
        public async Task<IActionResult> GetScheduleWarnings()
        {
            try
            {
                var warnings = await _schedulingService.GetScheduleWarningsAsync();
                return Ok(warnings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve schedule warnings");
                return StatusCode(500, new { error = "Failed to retrieve schedule warnings", details = ex.Message });
            }
        }

        // Get Windows tasks status
        [HttpGet("windows-tasks")]
        public async Task<IActionResult> GetWindowsTasks()
        {
            try
            {
                var tasks = await _schedulingService.GetRegisteredTasksAsync();
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve Windows tasks");
                return StatusCode(500, new { error = "Failed to retrieve Windows tasks", details = ex.Message });
            }
        }

        // Validate all schedules
        [HttpPost("validate")]
        public async Task<IActionResult> ValidateSchedules()
        {
            try
            {
                await _schedulingService.ValidateAllSchedulesAsync();
                return Ok(new { success = true, message = "All schedules validated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to validate schedules");
                return StatusCode(500, new { error = "Failed to validate schedules", details = ex.Message });
            }
        }

        // Test schedule (dry run)
        [HttpPost("{scheduleId}/test")]
        public async Task<IActionResult> TestSchedule(Guid scheduleId)
        {
            try
            {
                var schedule = await _schedulingService.GetScheduleAsync(scheduleId);
                if (schedule == null)
                {
                    return NotFound(new { error = "Schedule not found" });
                }

                // Return what would be cleaned without actually cleaning
                var nextExecution = await _schedulingService.GetNextExecutionTimeAsync(scheduleId);
                
                return Ok(new
                {
                    success = true,
                    schedule = new
                    {
                        name = schedule.Name,
                        nextExecution = nextExecution,
                        cleanupSettings = schedule.CleanupSettings,
                        isEnabled = schedule.IsEnabled
                    },
                    message = "Schedule configuration is valid",
                    wouldClean = new
                    {
                        tempFiles = schedule.CleanupSettings.CleanTempFiles,
                        systemCache = schedule.CleanupSettings.CleanSystemCache,
                        browserData = schedule.CleanupSettings.CleanBrowserData,
                        logFiles = schedule.CleanupSettings.CleanLogFiles,
                        recycleBin = schedule.CleanupSettings.CleanRecycleBin,
                        registryIssues = schedule.CleanupSettings.CleanRegistryIssues
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to test schedule");
                return StatusCode(500, new { error = "Failed to test schedule", details = ex.Message });
            }
        }

        // Get schedule templates/presets
        [HttpGet("templates")]
        public IActionResult GetScheduleTemplates()
        {
            try
            {
                object[] templates = new object[]
                {
                    new
                    {
                        name = "Daily Quick Clean",
                        description = "Light cleanup every day at 2 AM",
                        frequency = ScheduleFrequency.Daily,
                        timeOfDay = new TimeSpan(2, 0, 0),
                        cleanupSettings = new CleanupRequest
                        {
                            CleanTempFiles = true,
                            CleanBrowserData = true,
                            CleanRecycleBin = true,
                            SafeMode = true
                        }
                    },
                    new
                    {
                        name = "Weekly Deep Clean",
                        description = "Comprehensive cleanup every Sunday at 3 AM",
                        frequency = ScheduleFrequency.Weekly,
                        timeOfDay = new TimeSpan(3, 0, 0),
                        dayOfWeek = DayOfWeek.Sunday,
                        cleanupSettings = new CleanupRequest
                        {
                            CleanTempFiles = true,
                            CleanSystemCache = true,
                            CleanBrowserData = true,
                            CleanLogFiles = true,
                            CleanRecycleBin = true,
                            CleanRegistryIssues = true,
                            CleanDownloadsFolder = true,
                            SafeMode = true
                        }
                    },
                    new
                    {
                        name = "Monthly Maintenance",
                        description = "Full system cleanup on the 1st of every month",
                        frequency = ScheduleFrequency.Monthly,
                        timeOfDay = new TimeSpan(1, 0, 0),
                        dayOfMonth = 1,
                        cleanupSettings = new CleanupRequest
                        {
                            CleanTempFiles = true,
                            CleanSystemCache = true,
                            CleanBrowserData = true,
                            CleanLogFiles = true,
                            CleanRecycleBin = true,
                            CleanRegistryIssues = true,
                            CleanDownloadsFolder = true,
                            CleanWindowsUpdateCache = true,
                            FindDuplicates = true,
                            SafeMode = false
                        }
                    },
                    new
                    {
                        name = "Startup Clean",
                        description = "Clean system on startup",
                        frequency = ScheduleFrequency.OnSystemStartup,
                        cleanupSettings = new CleanupRequest
                        {
                            CleanTempFiles = true,
                            CleanRecycleBin = true,
                            SafeMode = true
                        }
                    }
                };

                return Ok(templates);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get schedule templates");
                return StatusCode(500, new { error = "Failed to get schedule templates", details = ex.Message });
            }
        }

        // Helper methods
        private string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }
    }
} 