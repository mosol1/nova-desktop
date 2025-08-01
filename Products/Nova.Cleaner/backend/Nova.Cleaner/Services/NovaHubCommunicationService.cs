using Nova.Shared;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using System.Runtime.Versioning;

namespace Nova.Cleaner.Services
{
    [SupportedOSPlatform("windows")]
    public class NovaHubCommunicationService : INovaHubCommunicationService
    {
        private readonly ILogger<NovaHubCommunicationService> _logger;
        private readonly HttpClient _httpClient;
        private readonly string _novaHubUrl = "http://localhost:5001";

        public NovaHubCommunicationService(ILogger<NovaHubCommunicationService> logger)
        {
            _logger = logger;
            _httpClient = new HttpClient();
        }

        public async Task<bool> RegisterWithNovaCoreAsync()
        {
            try
            {
                _logger.LogInformation("Registering with Nova Core");
                
                // In a real implementation, this would use Nova.Core IPC
                // For now, we'll simulate the registration
                await Task.Delay(100);
                
                _logger.LogInformation("Successfully registered with Nova Core");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to register with Nova Core");
                return false;
            }
        }

        public async Task<bool> IsNovaCoreAvailableAsync()
        {
            try
            {
                // Check if Nova Core service is running
                // In a real implementation, this would check the actual service
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> NotifyNovaCoreStatusAsync(string status, Dictionary<string, object>? data = null)
        {
            try
            {
                _logger.LogInformation($"Notifying Nova Core of status: {status}");
                
                // In a real implementation, this would send status to Nova Core
                await Task.Delay(50);
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to notify Nova Core status");
                return false;
            }
        }

        public async Task<bool> SendNotificationAsync(NovaNotification notification)
        {
            try
            {
                _logger.LogInformation($"Sending notification to Nova Hub: {notification.Title}");
                
                var json = JsonSerializer.Serialize(notification);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                
                // Send to Nova Hub API (if available)
                try
                {
                    var response = await _httpClient.PostAsync($"{_novaHubUrl}/api/notifications", content);
                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("Notification sent to Nova Hub successfully");
                        return true;
                    }
                }
                catch
                {
                    // Nova Hub might not be running, that's OK
                    _logger.LogDebug("Nova Hub not available, notification logged locally");
                }
                
                // Log notification locally as backup
                var notificationsFile = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                    "Nova", 
                    "Cleaner", 
                    "notifications.json"
                );
                
                var notifications = new List<NovaNotification>();
                if (File.Exists(notificationsFile))
                {
                    try
                    {
                        var existingJson = await File.ReadAllTextAsync(notificationsFile);
                        notifications = JsonSerializer.Deserialize<List<NovaNotification>>(existingJson) ?? new List<NovaNotification>();
                    }
                    catch { /* Continue with empty list */ }
                }
                
                notifications.Insert(0, notification);
                notifications = notifications.Take(100).ToList(); // Keep last 100
                
                Directory.CreateDirectory(Path.GetDirectoryName(notificationsFile)!);
                var updatedJson = JsonSerializer.Serialize(notifications, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(notificationsFile, updatedJson);
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send notification");
                return false;
            }
        }

        public async Task<bool> SendScheduleNotificationAsync(ScheduleNotification scheduleNotification)
        {
            var novaNotification = new NovaNotification
            {
                Title = scheduleNotification.Title,
                Message = scheduleNotification.Message,
                Type = scheduleNotification.Type switch
                {
                    ScheduleNotificationType.ScheduledCleanupDue => NotificationType.ScheduledTask,
                    ScheduleNotificationType.ScheduledCleanupCompleted => NotificationType.Success,
                    ScheduleNotificationType.ScheduledCleanupFailed => NotificationType.Error,
                    _ => NotificationType.Information
                },
                Priority = scheduleNotification.Priority switch
                {
                    2 => NotificationPriority.Critical,
                    1 => NotificationPriority.High,
                    _ => NotificationPriority.Normal
                },
                Actions = scheduleNotification.ActionButtons
            };

            return await SendNotificationAsync(novaNotification);
        }

        public async Task<bool> SendCleanupCompletedNotificationAsync(CleanupResult result)
        {
            var notification = new NovaNotification
            {
                Title = "Cleanup Completed",
                Message = $"Successfully freed {result.FormattedSize} by deleting {result.FilesDeleted} files in {result.Duration:mm\\:ss}.",
                Type = NotificationType.Success,
                Priority = NotificationPriority.Normal,
                Actions = new Dictionary<string, string>
                {
                    {"view_history", "nova-cleaner://history"},
                    {"schedule_new", "nova-cleaner://schedule/new"}
                },
                Data = new Dictionary<string, object>
                {
                    {"bytesFreed", result.TotalBytesFreed},
                    {"filesDeleted", result.FilesDeleted},
                    {"duration", result.Duration.TotalMinutes}
                }
            };

            return await SendNotificationAsync(notification);
        }

        public async Task<bool> SendSystemHealthAlertAsync(string message, string severity = "warning")
        {
            var notification = new NovaNotification
            {
                Title = "System Health Alert",
                Message = message,
                Type = severity.ToLowerInvariant() switch
                {
                    "error" or "critical" => NotificationType.Error,
                    "warning" => NotificationType.Warning,
                    _ => NotificationType.Information
                },
                Priority = severity.ToLowerInvariant() switch
                {
                    "critical" => NotificationPriority.Critical,
                    "error" => NotificationPriority.High,
                    "warning" => NotificationPriority.Normal,
                    _ => NotificationPriority.Low
                },
                RequiresUserAction = severity.ToLowerInvariant() is "error" or "critical"
            };

            return await SendNotificationAsync(notification);
        }

        public async Task<ProductRegistrationResult> RegisterProductAsync()
        {
            try
            {
                _logger.LogInformation("Registering Nova Cleaner product");
                
                var registration = new ProductRegistrationResult
                {
                    Success = true,
                    ProductId = "nova-cleaner",
                    ProductName = "Nova Cleaner",
                    Version = "1.0.0",
                    RegistrationTime = DateTime.UtcNow
                };
                
                // In a real implementation, this would register with Nova Core
                await Task.Delay(100);
                
                _logger.LogInformation("Nova Cleaner product registered successfully");
                return registration;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to register product");
                return new ProductRegistrationResult
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        public async Task<bool> UpdateProductStatusAsync(ProductStatus status)
        {
            try
            {
                _logger.LogDebug($"Updating product status to: {status}");
                
                // In a real implementation, this would update Nova Core with current status
                await NotifyNovaCoreStatusAsync(status.ToString(), new Dictionary<string, object>
                {
                    {"timestamp", DateTime.UtcNow},
                    {"productId", "nova-cleaner"}
                });
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update product status");
                return false;
            }
        }

        public async Task<bool> RegisterProtocolHandlersAsync()
        {
            try
            {
                _logger.LogInformation("Registering protocol handlers");
                
                // Register nova-cleaner:// protocol
                var protocolKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"SOFTWARE\Classes\nova-cleaner");
                protocolKey.SetValue("", "Nova Cleaner Protocol");
                protocolKey.SetValue("URL Protocol", "");

                var commandKey = protocolKey.CreateSubKey(@"shell\open\command");
                var executablePath = Environment.ProcessPath ?? "nova-cleaner.exe";
                commandKey.SetValue("", $"\"{executablePath}\" --protocol \"%1\"");

                _logger.LogInformation("Protocol handlers registered successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to register protocol handlers");
                return false;
            }
        }

        public async Task<bool> HandleIncomingProtocolRequestAsync(string protocolUrl)
        {
            try
            {
                _logger.LogInformation($"Handling incoming protocol request: {protocolUrl}");
                
                // Parse and handle the protocol URL
                if (protocolUrl.StartsWith("nova-cleaner://"))
                {
                    var uri = new Uri(protocolUrl);
                    
                    // Process the protocol command
                    _logger.LogInformation($"Protocol action: {uri.Host}");
                    
                    // In a real implementation, this would trigger appropriate actions
                    await Task.Delay(100);
                    
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to handle protocol request");
                return false;
            }
        }

        public async Task<ProtocolResponse> ProcessProtocolCommandAsync(ProtocolCommand command)
        {
            var response = new ProtocolResponse
            {
                RequestId = command.RequestId,
                Success = true,
                Message = $"Processed command: {command.Action}"
            };

            try
            {
                _logger.LogInformation($"Processing protocol command: {command.Action}");
                
                // In a real implementation, this would handle various commands
                switch (command.Action.ToLowerInvariant())
                {
                    case "scan":
                        response.Data["action"] = "scan_initiated";
                        break;
                    case "cleanup":
                        response.Data["action"] = "cleanup_initiated";
                        break;
                    case "schedule":
                        response.Data["action"] = "schedule_accessed";
                        break;
                    default:
                        response.Success = false;
                        response.ErrorCode = "UNKNOWN_COMMAND";
                        response.Message = $"Unknown command: {command.Action}";
                        break;
                }
                
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process protocol command");
                return new ProtocolResponse
                {
                    RequestId = command.RequestId,
                    Success = false,
                    ErrorCode = "PROCESSING_ERROR",
                    Message = ex.Message
                };
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
} 