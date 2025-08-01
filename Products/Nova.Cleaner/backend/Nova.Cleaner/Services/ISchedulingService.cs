namespace Nova.Cleaner.Services
{
    public interface ISchedulingService
    {
        // Schedule Management
        Task<bool> CreateScheduledCleanupAsync(ScheduleConfig config);
        Task<bool> UpdateScheduledCleanupAsync(Guid scheduleId, ScheduleConfig config);
        Task<bool> DeleteScheduledCleanupAsync(Guid scheduleId);
        Task<List<ScheduleConfig>> GetAllSchedulesAsync();
        Task<ScheduleConfig?> GetScheduleAsync(Guid scheduleId);
        Task<bool> EnableScheduleAsync(Guid scheduleId);
        Task<bool> DisableScheduleAsync(Guid scheduleId);
        
        // Schedule Execution
        Task<ScheduleExecutionResult> ExecuteScheduledCleanupAsync(Guid scheduleId);
        Task<List<ScheduleExecutionHistory>> GetExecutionHistoryAsync(Guid scheduleId, int limit = 50);
        Task<DateTime?> GetNextExecutionTimeAsync(Guid scheduleId);
        
        // Windows Task Scheduler Integration
        Task<bool> RegisterWindowsTaskAsync(ScheduleConfig config);
        Task<bool> UnregisterWindowsTaskAsync(Guid scheduleId);
        Task<bool> UpdateWindowsTaskAsync(ScheduleConfig config);
        Task<List<WindowsTaskInfo>> GetRegisteredTasksAsync();
        
        // Nova Hub Integration
        Task SendNotificationToNovaHubAsync(ScheduleNotification notification);
        Task RegisterProtocolHandlerAsync();
        Task<bool> HandleProtocolLaunchAsync(string[] args);
        Task<ProtocolResponse> ProcessProtocolCommandAsync(ProtocolCommand command);
        
        // Monitoring and Health
        Task<ScheduleHealthReport> GetScheduleHealthReportAsync();
        Task<List<ScheduleWarning>> GetScheduleWarningsAsync();
        Task ValidateAllSchedulesAsync();
    }

    public class ScheduleConfig
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsEnabled { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModified { get; set; } = DateTime.UtcNow;
        
        // Schedule Timing
        public ScheduleFrequency Frequency { get; set; } = ScheduleFrequency.Daily;
        public TimeSpan TimeOfDay { get; set; } = new TimeSpan(2, 0, 0); // 2:00 AM default
        public DayOfWeek? DayOfWeek { get; set; } // For weekly schedules
        public int? DayOfMonth { get; set; } // For monthly schedules
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        
        // Cleanup Configuration
        public CleanupRequest CleanupSettings { get; set; } = new CleanupRequest();
        public bool NotifyOnCompletion { get; set; } = true;
        public bool NotifyOnFailure { get; set; } = true;
        public bool RunOnlyWhenIdle { get; set; } = false;
        public int MaxExecutionTimeMinutes { get; set; } = 60;
        
        // Conditions
        public List<ScheduleCondition> Conditions { get; set; } = new();
        
        // Statistics
        public int TotalExecutions { get; set; }
        public int SuccessfulExecutions { get; set; }
        public DateTime? LastExecution { get; set; }
        public DateTime? NextExecution { get; set; }
        public long TotalBytesFreed { get; set; }
        public TimeSpan TotalExecutionTime { get; set; }
    }

    public enum ScheduleFrequency
    {
        Once,
        Daily,
        Weekly,
        Monthly,
        OnSystemStartup,
        OnSystemIdle,
        OnLowDiskSpace,
        Custom
    }

    public class ScheduleCondition
    {
        public string Type { get; set; } = string.Empty; // "DiskSpace", "SystemIdle", "ProcessNotRunning", etc.
        public Dictionary<string, object> Parameters { get; set; } = new();
        public bool Required { get; set; } = true;
    }

    public class ScheduleExecutionResult
    {
        public Guid ScheduleId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration => EndTime - StartTime;
        public bool Success { get; set; }
        public CleanupResult? CleanupResult { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public ScheduleExecutionReason Reason { get; set; }
        public bool WasTriggeredByNotification { get; set; }
    }

    public enum ScheduleExecutionReason
    {
        Scheduled,
        Manual,
        ProtocolLaunch,
        Notification,
        Condition
    }

    public class ScheduleExecutionHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ScheduleId { get; set; }
        public DateTime ExecutionTime { get; set; }
        public TimeSpan Duration { get; set; }
        public bool Success { get; set; }
        public long BytesFreed { get; set; }
        public int FilesDeleted { get; set; }
        public ScheduleExecutionReason Reason { get; set; }
        public string? ErrorMessage { get; set; }
        public string FormattedSize => FormatBytes(BytesFreed);
        
        private static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }
    }

    public class WindowsTaskInfo
    {
        public string Name { get; set; } = string.Empty;
        public Guid ScheduleId { get; set; }
        public bool IsEnabled { get; set; }
        public DateTime? NextRunTime { get; set; }
        public DateTime? LastRunTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
    }

    public class ScheduleNotification
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ScheduleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public ScheduleNotificationType Type { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Dictionary<string, string> ActionButtons { get; set; } = new();
        public string? IconPath { get; set; }
        public int Priority { get; set; } = 0; // 0=Normal, 1=High, 2=Critical
    }

    public enum ScheduleNotificationType
    {
        ScheduledCleanupDue,
        ScheduledCleanupCompleted,
        ScheduledCleanupFailed,
        ScheduleCreated,
        ScheduleModified,
        ScheduleDeleted,
        SystemNeedsCleanup,
        LowDiskSpace
    }

    public class ScheduleHealthReport
    {
        public int TotalSchedules { get; set; }
        public int ActiveSchedules { get; set; }
        public int FailedSchedules { get; set; }
        public int OverdueSchedules { get; set; }
        public double OverallSuccessRate { get; set; }
        public DateTime? NextScheduledCleanup { get; set; }
        public List<ScheduleHealthItem> ScheduleHealth { get; set; } = new();
        public List<string> Recommendations { get; set; } = new();
    }

    public class ScheduleHealthItem
    {
        public Guid ScheduleId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ScheduleHealthStatus Status { get; set; }
        public string? Issue { get; set; }
        public DateTime? LastSuccessfulRun { get; set; }
        public int ConsecutiveFailures { get; set; }
    }

    public enum ScheduleHealthStatus
    {
        Healthy,
        Warning,
        Error,
        Disabled,
        Overdue
    }

    public class ScheduleWarning
    {
        public Guid ScheduleId { get; set; }
        public string ScheduleName { get; set; } = string.Empty;
        public ScheduleWarningType Type { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime DetectedAt { get; set; } = DateTime.UtcNow;
        public ScheduleWarningSeverity Severity { get; set; }
        public Dictionary<string, object> Details { get; set; } = new();
    }

    public enum ScheduleWarningType
    {
        ScheduleOverdue,
        ConsecutiveFailures,
        LongExecutionTime,
        HighResourceUsage,
        DiskSpaceLow,
        TaskSchedulerError,
        PermissionIssue,
        ConfigurationError
    }

    public enum ScheduleWarningSeverity
    {
        Low,
        Medium,
        High,
        Critical
    }

    // Protocol handling classes
    public class ProtocolLaunchArgs
    {
        public string Action { get; set; } = string.Empty; // "scan", "cleanup", "schedule"
        public Guid? ScheduleId { get; set; }
        public string? ScanType { get; set; } // "quick", "full", "advanced"
        public bool? AutoStart { get; set; }
        public Dictionary<string, string> Parameters { get; set; } = new();
    }

    public static class NovaCleanerProtocol
    {
        public const string ProtocolName = "nova-cleaner";
        public const string QuickScanUrl = "nova-cleaner://scan?type=quick&autostart=true";
        public const string FullScanUrl = "nova-cleaner://scan?type=full&autostart=true";
        public const string AdvancedScanUrl = "nova-cleaner://scan?type=advanced&autostart=true";
        
        public static string CreateScheduleExecutionUrl(Guid scheduleId) =>
            $"nova-cleaner://schedule?id={scheduleId}&action=execute";
            
        public static string CreateCleanupUrl(string categories) =>
            $"nova-cleaner://cleanup?categories={categories}&autostart=true";
    }
} 