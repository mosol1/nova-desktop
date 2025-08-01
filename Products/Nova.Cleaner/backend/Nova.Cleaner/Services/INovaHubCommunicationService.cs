using Nova.Shared;

namespace Nova.Cleaner.Services
{
    public interface INovaHubCommunicationService
    {
        // Nova Core Integration
        Task<bool> RegisterWithNovaCoreAsync();
        Task<bool> IsNovaCoreAvailableAsync();
        Task<bool> NotifyNovaCoreStatusAsync(string status, Dictionary<string, object>? data = null);
        
        // Nova Hub Notifications
        Task<bool> SendNotificationAsync(NovaNotification notification);
        Task<bool> SendScheduleNotificationAsync(ScheduleNotification scheduleNotification);
        Task<bool> SendCleanupCompletedNotificationAsync(CleanupResult result);
        Task<bool> SendSystemHealthAlertAsync(string message, string severity = "warning");
        
        // Product Registration
        Task<ProductRegistrationResult> RegisterProductAsync();
        Task<bool> UpdateProductStatusAsync(ProductStatus status);
        
        // Protocol Integration
        Task<bool> RegisterProtocolHandlersAsync();
        Task<bool> HandleIncomingProtocolRequestAsync(string protocolUrl);
        Task<ProtocolResponse> ProcessProtocolCommandAsync(ProtocolCommand command);
    }

    public class NovaNotification
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string SourceProduct { get; set; } = "Nova.Cleaner";
        public NotificationPriority Priority { get; set; } = NotificationPriority.Normal;
        public NotificationType Type { get; set; } = NotificationType.Information;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Dictionary<string, string> Actions { get; set; } = new();
        public Dictionary<string, object> Data { get; set; } = new();
        public bool RequiresUserAction { get; set; }
    }

    public enum NotificationPriority
    {
        Low = 0,
        Normal = 1,
        High = 2,
        Critical = 3
    }

    public enum NotificationType
    {
        Information,
        Success,
        Warning,
        Error,
        ScheduledTask,
        SystemAlert
    }

    public class ProductRegistrationResult
    {
        public bool Success { get; set; }
        public string ProductId { get; set; } = "nova-cleaner";
        public string ProductName { get; set; } = "Nova Cleaner";
        public string Version { get; set; } = "1.0.0";
        public DateTime RegistrationTime { get; set; } = DateTime.UtcNow;
        public string? ErrorMessage { get; set; }
    }

    public enum ProductStatus
    {
        Starting,
        Running,
        Idle,
        Scanning,
        Cleaning,
        Scheduled,
        Error,
        Stopped
    }

    public class ProtocolCommand
    {
        public string Action { get; set; } = string.Empty;
        public Dictionary<string, string> Parameters { get; set; } = new();
        public string SourceApplication { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string RequestId { get; set; } = Guid.NewGuid().ToString();
    }

    public class ProtocolResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Dictionary<string, object> Data { get; set; } = new();
        public string? ErrorCode { get; set; }
        public string RequestId { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
} 