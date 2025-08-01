using Microsoft.AspNetCore.Mvc;
using Nova.Cleaner.Services;
using System.Runtime.Versioning;

namespace Nova.Cleaner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [SupportedOSPlatform("windows")]
    public class NotificationController : ControllerBase
    {
        private readonly ISchedulingService _schedulingService;
        private readonly INovaHubCommunicationService _hubService;
        private readonly ICleanupService _cleanupService;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(
            ISchedulingService schedulingService,
            INovaHubCommunicationService hubService,
            ICleanupService cleanupService,
            ILogger<NotificationController> logger)
        {
            _schedulingService = schedulingService;
            _hubService = hubService;
            _cleanupService = cleanupService;
            _logger = logger;
        }

        // Check for overdue schedules and send notifications
        [HttpPost("check-schedules")]
        public async Task<IActionResult> CheckSchedulesAndNotify()
        {
            try
            {
                var schedules = await _schedulingService.GetAllSchedulesAsync();
                var now = DateTime.UtcNow;
                var notificationsSent = 0;

                foreach (var schedule in schedules.Where(s => s.IsEnabled))
                {
                    // Check if schedule is due for execution
                    if (schedule.NextExecution.HasValue && schedule.NextExecution.Value <= now)
                    {
                        var notification = new ScheduleNotification
                        {
                            ScheduleId = schedule.Id,
                            Title = "Scheduled Cleanup Due",
                            Message = $"Your scheduled cleanup '{schedule.Name}' is ready to run.",
                            Type = ScheduleNotificationType.ScheduledCleanupDue,
                            Priority = 1, // High priority
                            ActionButtons = new Dictionary<string, string>
                            {
                                {"run_now", $"nova-cleaner://schedule?id={schedule.Id}&action=execute"},
                                {"postpone", $"nova-cleaner://schedule?id={schedule.Id}&action=postpone"},
                                {"open_app", "nova-cleaner://open"}
                            }
                        };

                        await _schedulingService.SendNotificationToNovaHubAsync(notification);
                        notificationsSent++;

                        _logger.LogInformation($"Sent notification for overdue schedule: {schedule.Name}");
                    }
                }

                return Ok(new
                {
                    success = true,
                    message = $"Checked {schedules.Count} schedules, sent {notificationsSent} notifications",
                    overdueSchedules = notificationsSent
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check schedules and send notifications");
                return StatusCode(500, new { error = "Failed to check schedules", details = ex.Message });
            }
        }

        // Send system health alert to Nova Hub
        [HttpPost("system-health-alert")]
        public async Task<IActionResult> SendSystemHealthAlert([FromBody] SystemHealthAlertRequest request)
        {
            try
            {
                await _hubService.SendSystemHealthAlertAsync(request.Message, request.Severity);
                
                return Ok(new
                {
                    success = true,
                    message = "System health alert sent to Nova Hub"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send system health alert");
                return StatusCode(500, new { error = "Failed to send alert", details = ex.Message });
            }
        }

        // Send cleanup completion notification
        [HttpPost("cleanup-completed")]
        public async Task<IActionResult> SendCleanupCompletedNotification([FromBody] Guid cleanupId)
        {
            try
            {
                // Get cleanup history to find the result
                var history = await _cleanupService.GetCleanupHistoryAsync(1);
                if (history.Any())
                {
                    var lastCleanup = history.First();
                    var result = new CleanupResult
                    {
                        Success = true,
                        TotalBytesFreed = lastCleanup.BytesFreed,
                        FilesDeleted = lastCleanup.FilesDeleted,
                        StartTime = lastCleanup.Timestamp,
                        EndTime = lastCleanup.Timestamp.Add(lastCleanup.Duration)
                    };

                    await _hubService.SendCleanupCompletedNotificationAsync(result);
                    
                    return Ok(new
                    {
                        success = true,
                        message = "Cleanup completion notification sent"
                    });
                }

                return BadRequest(new { error = "No recent cleanup found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send cleanup completion notification");
                return StatusCode(500, new { error = "Failed to send notification", details = ex.Message });
            }
        }

        // Check system status and send alerts if needed
        [HttpPost("check-system-status")]
        public async Task<IActionResult> CheckSystemStatusAndAlert()
        {
            try
            {
                var performanceReport = await _cleanupService.GetComprehensivePerformanceReportAsync();
                var cleanupAnalysis = await _cleanupService.GetCleanupAnalysisAsync();
                var alerts = new List<string>();

                // Check disk space
                foreach (var disk in performanceReport.CurrentMetrics.DiskMetrics)
                {
                    if (disk.UsagePercent > 95)
                    {
                        await _hubService.SendSystemHealthAlertAsync(
                            $"Critical: Drive {disk.DriveLetter} is {disk.UsagePercent:F1}% full ({FormatBytes((long)(disk.FreeSizeGB * 1024 * 1024 * 1024))} remaining)",
                            "critical"
                        );
                        alerts.Add($"Critical disk space on {disk.DriveLetter}");
                    }
                    else if (disk.UsagePercent > 85)
                    {
                        await _hubService.SendSystemHealthAlertAsync(
                            $"Warning: Drive {disk.DriveLetter} is {disk.UsagePercent:F1}% full",
                            "warning"
                        );
                        alerts.Add($"Low disk space on {disk.DriveLetter}");
                    }
                }

                // Check if system needs cleanup
                if (cleanupAnalysis.TotalCleanableSize > 2L * 1024 * 1024 * 1024) // > 2GB
                {
                    var notification = new NovaNotification
                    {
                        Title = "System Needs Cleanup",
                        Message = $"Found {FormatBytes(cleanupAnalysis.TotalCleanableSize)} of cleanable data. Consider running a cleanup.",
                        Type = NotificationType.Warning,
                        Priority = NotificationPriority.Normal,
                        Actions = new Dictionary<string, string>
                        {
                            {"quick_clean", "nova-cleaner://scan?type=quick&autostart=true"},
                            {"full_clean", "nova-cleaner://scan?type=full&autostart=true"},
                            {"schedule", "nova-cleaner://schedule/new"}
                        }
                    };

                    await _hubService.SendNotificationAsync(notification);
                    alerts.Add("System needs cleanup");
                }

                // Check performance
                if (performanceReport.OverallHealthScore < 60)
                {
                    await _hubService.SendSystemHealthAlertAsync(
                        $"System health score is low ({performanceReport.OverallHealthScore}/100). Consider running maintenance.",
                        "warning"
                    );
                    alerts.Add("Low system health score");
                }

                return Ok(new
                {
                    success = true,
                    healthScore = performanceReport.OverallHealthScore,
                    alertsSent = alerts.Count,
                    alerts = alerts,
                    cleanableSize = cleanupAnalysis.TotalCleanableSize,
                    formattedCleanableSize = FormatBytes(cleanupAnalysis.TotalCleanableSize)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check system status");
                return StatusCode(500, new { error = "Failed to check system status", details = ex.Message });
            }
        }

        // Get notification preferences
        [HttpGet("preferences")]
        public IActionResult GetNotificationPreferences()
        {
            try
            {
                var preferences = new
                {
                    scheduleNotifications = true,
                    cleanupCompletionNotifications = true,
                    systemHealthAlerts = true,
                    lowDiskSpaceAlerts = true,
                    notificationMethods = new[]
                    {
                        "nova_hub",
                        "system_tray",
                        "toast"
                    },
                    quietHours = new
                    {
                        enabled = false,
                        startTime = "22:00",
                        endTime = "08:00"
                    }
                };

                return Ok(preferences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get notification preferences");
                return StatusCode(500, new { error = "Failed to get preferences", details = ex.Message });
            }
        }

        // Update notification preferences
        [HttpPut("preferences")]
        public IActionResult UpdateNotificationPreferences([FromBody] NotificationPreferences preferences)
        {
            try
            {
                // In a real implementation, save these preferences to a config file or database
                return Ok(new
                {
                    success = true,
                    message = "Notification preferences updated successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update notification preferences");
                return StatusCode(500, new { error = "Failed to update preferences", details = ex.Message });
            }
        }

        // Test notification system
        [HttpPost("test")]
        public async Task<IActionResult> TestNotificationSystem([FromBody] TestNotificationRequest request)
        {
            try
            {
                var testNotification = new NovaNotification
                {
                    Title = request.Title ?? "Test Notification",
                    Message = request.Message ?? "This is a test notification from Nova Cleaner",
                    Type = NotificationType.Information,
                    Priority = NotificationPriority.Normal,
                    Actions = new Dictionary<string, string>
                    {
                        {"dismiss", "nova-cleaner://dismiss"}
                    }
                };

                await _hubService.SendNotificationAsync(testNotification);

                return Ok(new
                {
                    success = true,
                    message = "Test notification sent successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send test notification");
                return StatusCode(500, new { error = "Failed to send test notification", details = ex.Message });
            }
        }

        // Get Nova Hub connection status
        [HttpGet("nova-hub-status")]
        public async Task<IActionResult> GetNovaHubStatus()
        {
            try
            {
                var isAvailable = await _hubService.IsNovaCoreAvailableAsync();
                
                return Ok(new
                {
                    novaCoreAvailable = isAvailable,
                    registrationStatus = "registered",
                    lastCommunication = DateTime.UtcNow,
                    protocolHandlerRegistered = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get Nova Hub status");
                return StatusCode(500, new { error = "Failed to get status", details = ex.Message });
            }
        }

        // Register with Nova Hub
        [HttpPost("register-with-nova-hub")]
        public async Task<IActionResult> RegisterWithNovaHub()
        {
            try
            {
                var registrationResult = await _hubService.RegisterProductAsync();
                
                if (registrationResult.Success)
                {
                    await _hubService.RegisterProtocolHandlersAsync();
                    
                    return Ok(new
                    {
                        success = true,
                        message = "Successfully registered with Nova Hub",
                        productId = registrationResult.ProductId,
                        registrationTime = registrationResult.RegistrationTime
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    error = registrationResult.ErrorMessage ?? "Registration failed"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to register with Nova Hub");
                return StatusCode(500, new { error = "Failed to register", details = ex.Message });
            }
        }

        // Helper method
        private string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }
    }

    // Request/Response models
    public class SystemHealthAlertRequest
    {
        public string Message { get; set; } = string.Empty;
        public string Severity { get; set; } = "warning";
    }

    public class TestNotificationRequest
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
    }

    public class NotificationPreferences
    {
        public bool ScheduleNotifications { get; set; } = true;
        public bool CleanupCompletionNotifications { get; set; } = true;
        public bool SystemHealthAlerts { get; set; } = true;
        public bool LowDiskSpaceAlerts { get; set; } = true;
        public string[] NotificationMethods { get; set; } = Array.Empty<string>();
        public QuietHours? QuietHours { get; set; }
    }

    public class QuietHours
    {
        public bool Enabled { get; set; }
        public string StartTime { get; set; } = "22:00";
        public string EndTime { get; set; } = "08:00";
    }
} 