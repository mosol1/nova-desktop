using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using System.Diagnostics;
using System.Security.AccessControl;
using System.Text.Json;

namespace Nova.Cleaner.Services
{
    /// <summary>
    /// Advanced Windows Cleanup Service - Professional storage cleanup with accurate calculations
    /// Based on Windows Storage Sense and professional cleanup tools research
    /// </summary>
    public class AdvancedCleanupService
    {
        private readonly ILogger<AdvancedCleanupService> _logger;

        public AdvancedCleanupService(ILogger<AdvancedCleanupService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Get comprehensive storage analysis with accurate calculations
        /// </summary>
        public async Task<StorageAnalysisResult> GetAccurateStorageAnalysisAsync()
        {
            var result = new StorageAnalysisResult();
            
            _logger.LogInformation("🔍 Starting comprehensive storage analysis...");

            try
            {
                // Parallel analysis for better performance
                var tasks = new List<Task>
                {
                    Task.Run(() => result.TemporaryFiles = AnalyzeTemporaryFilesAccurate()),
                    Task.Run(() => result.RecycleBin = AnalyzeRecycleBinAccurate()),
                    Task.Run(() => result.BrowserData = AnalyzeBrowserDataAccurate()),
                    Task.Run(() => result.SystemCache = AnalyzeSystemCacheAccurate()),
                    Task.Run(() => result.LogFiles = AnalyzeLogFilesAccurate()),
                    Task.Run(() => result.DownloadFiles = AnalyzeDownloadFilesAccurate()),
                    Task.Run(() => result.IconCache = AnalyzeIconCacheAccurate()),
                    Task.Run(() => result.ThumbnailCache = AnalyzeThumbnailCacheAccurate()),
                    Task.Run(() => result.WindowsUpdate = AnalyzeWindowsUpdateCacheAccurate()),
                    Task.Run(() => result.SystemErrorReports = AnalyzeSystemErrorReportsAccurate()),
                    Task.Run(() => result.InstalledApplications = await AnalyzeInstalledApplicationsAsync())
                };

                await Task.WhenAll(tasks);

                // Calculate totals
                result.TotalCleanableSize = result.TemporaryFiles.SizeBytes + 
                                          result.RecycleBin.SizeBytes + 
                                          result.BrowserData.SizeBytes + 
                                          result.SystemCache.SizeBytes + 
                                          result.LogFiles.SizeBytes + 
                                          result.DownloadFiles.SizeBytes + 
                                          result.IconCache.SizeBytes + 
                                          result.ThumbnailCache.SizeBytes + 
                                          result.WindowsUpdate.SizeBytes + 
                                          result.SystemErrorReports.SizeBytes;

                result.TotalCleanableItems = result.TemporaryFiles.ItemCount + 
                                           result.RecycleBin.ItemCount + 
                                           result.BrowserData.ItemCount + 
                                           result.SystemCache.ItemCount + 
                                           result.LogFiles.ItemCount + 
                                           result.DownloadFiles.ItemCount + 
                                           result.IconCache.ItemCount + 
                                           result.ThumbnailCache.ItemCount + 
                                           result.WindowsUpdate.ItemCount + 
                                           result.SystemErrorReports.ItemCount;

                _logger.LogInformation("✅ Storage analysis complete: {TotalSize} cleanable in {TotalItems} items", 
                    FormatBytes(result.TotalCleanableSize), result.TotalCleanableItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during storage analysis");
            }

            return result;
        }

        /// <summary>
        /// Accurate temporary files analysis - matches Windows Storage Settings
        /// </summary>
        private CleanupCategory AnalyzeTemporaryFilesAccurate()
        {
            var category = new CleanupCategory { Name = "Temporary Files", Color = "#EF4444", Description = "Files in temporary folders that can be safely deleted" };
            
            try
            {
                var tempPaths = new List<string>
                {
                    Path.GetTempPath(), // %TEMP% - User temp folder
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp"), // %LOCALAPPDATA%\Temp
                };

                // Only add Windows temp if we have admin access
                var windowsTemp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");
                if (HasDirectoryAccess(windowsTemp))
                {
                    tempPaths.Add(windowsTemp);
                }

                foreach (var path in tempPaths.Where(Directory.Exists).Distinct())
                {
                    _logger.LogDebug($"Analyzing temp directory: {path}");
                    AnalyzeDirectoryAccurate(path, category, isTemporary: true);
                }

                _logger.LogInformation($"📁 Temporary Files: {FormatBytes(category.SizeBytes)} in {category.ItemCount} files");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing temporary files");
            }

            return category;
        }

        /// <summary>
        /// Accurate Recycle Bin analysis
        /// </summary>
        private CleanupCategory AnalyzeRecycleBinAccurate()
        {
            var category = new CleanupCategory { Name = "Recycle Bin", Color = "#F59E0B", Description = "Items in Recycle Bin that can be permanently deleted" };
            
            try
            {
                // Get all drives and check their recycle bins
                var drives = DriveInfo.GetDrives().Where(d => d.IsReady && d.DriveType == DriveType.Fixed);
                
                foreach (var drive in drives)
                {
                    var recycleBinPath = Path.Combine(drive.RootDirectory.FullName, "$Recycle.Bin");
                    if (Directory.Exists(recycleBinPath))
                    {
                        AnalyzeDirectoryAccurate(recycleBinPath, category, isRecycleBin: true);
                    }
                }

                _logger.LogInformation($"🗑️ Recycle Bin: {FormatBytes(category.SizeBytes)} in {category.ItemCount} items");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing Recycle Bin");
            }

            return category;
        }

        /// <summary>
        /// Comprehensive browser data analysis
        /// </summary>
        private CleanupCategory AnalyzeBrowserDataAccurate()
        {
            var category = new CleanupCategory { Name = "Browser Data", Color = "#8B5CF6", Description = "Browser caches, cookies, and temporary data" };
            
            try
            {
                var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

                var browserPaths = new List<string>
                {
                    // Chrome
                    Path.Combine(localAppData, "Google", "Chrome", "User Data", "Default", "Cache"),
                    Path.Combine(localAppData, "Google", "Chrome", "User Data", "Default", "Code Cache"),
                    Path.Combine(localAppData, "Google", "Chrome", "User Data", "ShaderCache"),
                    
                    // Edge
                    Path.Combine(localAppData, "Microsoft", "Edge", "User Data", "Default", "Cache"),
                    Path.Combine(localAppData, "Microsoft", "Edge", "User Data", "Default", "Code Cache"),
                    Path.Combine(localAppData, "Microsoft", "Edge", "User Data", "ShaderCache"),
                    
                    // Firefox
                    Path.Combine(appData, "Mozilla", "Firefox", "Profiles"),
                    Path.Combine(localAppData, "Mozilla", "Firefox", "Profiles"),
                    
                    // Internet Explorer
                    Path.Combine(localAppData, "Microsoft", "Windows", "INetCache"),
                    Path.Combine(localAppData, "Microsoft", "Windows", "WebCache"),
                };

                foreach (var path in browserPaths.Where(Directory.Exists))
                {
                    if (path.Contains("Profiles"))
                    {
                        // Handle Firefox profiles
                        var profiles = Directory.GetDirectories(path);
                        foreach (var profile in profiles)
                        {
                            var cacheDir = Path.Combine(profile, "cache2");
                            if (Directory.Exists(cacheDir))
                            {
                                AnalyzeDirectoryAccurate(cacheDir, category);
                            }
                        }
                    }
                    else
                    {
                        AnalyzeDirectoryAccurate(path, category);
                    }
                }

                _logger.LogInformation($"🌐 Browser Data: {FormatBytes(category.SizeBytes)} in {category.ItemCount} files");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing browser data");
            }

            return category;
        }

        /// <summary>
        /// System cache analysis
        /// </summary>
        private CleanupCategory AnalyzeSystemCacheAccurate()
        {
            var category = new CleanupCategory { Name = "System Cache", Color = "#10B981", Description = "Windows system cache files and prefetch data" };
            
            try
            {
                var cachePaths = new List<string>
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Prefetch"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SoftwareDistribution", "Download"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Explorer"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Explorer", "ThumbCacheToDelete"),
                };

                foreach (var path in cachePaths.Where(p => Directory.Exists(p) && HasDirectoryAccess(p)))
                {
                    AnalyzeDirectoryAccurate(path, category);
                }

                _logger.LogInformation($"⚡ System Cache: {FormatBytes(category.SizeBytes)} in {category.ItemCount} files");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing system cache");
            }

            return category;
        }

        /// <summary>
        /// Log files analysis
        /// </summary>
        private CleanupCategory AnalyzeLogFilesAccurate()
        {
            var category = new CleanupCategory { Name = "Log Files", Color = "#F97316", Description = "System and application log files" };
            
            try
            {
                var logPaths = new List<string>
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Logs"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Debug"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CrashDumps"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft", "Windows", "WER"),
                };

                foreach (var path in logPaths.Where(p => Directory.Exists(p) && HasDirectoryAccess(p)))
                {
                    AnalyzeDirectoryAccurate(path, category, logFilesOnly: true);
                }

                _logger.LogInformation($"📝 Log Files: {FormatBytes(category.SizeBytes)} in {category.ItemCount} files");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing log files");
            }

            return category;
        }

        /// <summary>
        /// Downloads folder analysis
        /// </summary>
        private CleanupCategory AnalyzeDownloadFilesAccurate()
        {
            var category = new CleanupCategory { Name = "Downloads", Color = "#3B82F6", Description = "Files in Downloads folder older than 30 days" };
            
            try
            {
                var downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                if (Directory.Exists(downloadsPath))
                {
                    AnalyzeDirectoryAccurate(downloadsPath, category, olderThanDays: 30);
                }

                _logger.LogInformation($"📥 Downloads: {FormatBytes(category.SizeBytes)} in {category.ItemCount} old files");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing downloads");
            }

            return category;
        }

        /// <summary>
        /// Icon cache analysis
        /// </summary>
        private CleanupCategory AnalyzeIconCacheAccurate()
        {
            var category = new CleanupCategory { Name = "Icon Cache", Color = "#EC4899", Description = "Windows icon cache files" };
            
            try
            {
                var iconCachePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IconCache.db");
                if (File.Exists(iconCachePath))
                {
                    var fileInfo = new FileInfo(iconCachePath);
                    category.SizeBytes += fileInfo.Length;
                    category.ItemCount++;
                }

                // Additional icon cache locations
                var cachePaths = new List<string>
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Explorer"),
                };

                foreach (var path in cachePaths.Where(Directory.Exists))
                {
                    var iconFiles = Directory.GetFiles(path, "*.db", SearchOption.TopDirectoryOnly)
                        .Where(f => Path.GetFileName(f).StartsWith("icon", StringComparison.OrdinalIgnoreCase));
                    
                    foreach (var file in iconFiles)
                    {
                        try
                        {
                            var fileInfo = new FileInfo(file);
                            category.SizeBytes += fileInfo.Length;
                            category.ItemCount++;
                        }
                        catch { /* Skip files that can't be accessed */ }
                    }
                }

                _logger.LogInformation($"🎨 Icon Cache: {FormatBytes(category.SizeBytes)} in {category.ItemCount} files");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing icon cache");
            }

            return category;
        }

        /// <summary>
        /// Thumbnail cache analysis
        /// </summary>
        private CleanupCategory AnalyzeThumbnailCacheAccurate()
        {
            var category = new CleanupCategory { Name = "Thumbnail Cache", Color = "#6366F1", Description = "Windows thumbnail cache files" };
            
            try
            {
                var thumbnailPaths = new List<string>
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Explorer"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Thumbnails"),
                };

                foreach (var path in thumbnailPaths.Where(Directory.Exists))
                {
                    var thumbFiles = Directory.GetFiles(path, "*thumb*", SearchOption.AllDirectories)
                        .Concat(Directory.GetFiles(path, "*.db", SearchOption.TopDirectoryOnly)
                            .Where(f => Path.GetFileName(f).StartsWith("thumb", StringComparison.OrdinalIgnoreCase)));
                    
                    foreach (var file in thumbFiles)
                    {
                        try
                        {
                            var fileInfo = new FileInfo(file);
                            category.SizeBytes += fileInfo.Length;
                            category.ItemCount++;
                        }
                        catch { /* Skip files that can't be accessed */ }
                    }
                }

                _logger.LogInformation($"🖼️ Thumbnail Cache: {FormatBytes(category.SizeBytes)} in {category.ItemCount} files");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing thumbnail cache");
            }

            return category;
        }

        /// <summary>
        /// Windows Update cache analysis
        /// </summary>
        private CleanupCategory AnalyzeWindowsUpdateCacheAccurate()
        {
            var category = new CleanupCategory { Name = "Windows Update Cache", Color = "#84CC16", Description = "Downloaded Windows Update files" };
            
            try
            {
                var updatePaths = new List<string>
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SoftwareDistribution", "Download"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SoftwareDistribution", "DeliveryOptimization"),
                };

                foreach (var path in updatePaths.Where(p => Directory.Exists(p) && HasDirectoryAccess(p)))
                {
                    AnalyzeDirectoryAccurate(path, category);
                }

                _logger.LogInformation($"🔄 Windows Update Cache: {FormatBytes(category.SizeBytes)} in {category.ItemCount} files");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing Windows Update cache");
            }

            return category;
        }

        /// <summary>
        /// System error reports analysis
        /// </summary>
        private CleanupCategory AnalyzeSystemErrorReportsAccurate()
        {
            var category = new CleanupCategory { Name = "Error Reports", Color = "#DC2626", Description = "Windows Error Reporting files and crash dumps" };
            
            try
            {
                var errorPaths = new List<string>
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft", "Windows", "WER"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CrashDumps"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "WER"),
                };

                foreach (var path in errorPaths.Where(p => Directory.Exists(p) && HasDirectoryAccess(p)))
                {
                    AnalyzeDirectoryAccurate(path, category);
                }

                _logger.LogInformation($"❌ Error Reports: {FormatBytes(category.SizeBytes)} in {category.ItemCount} files");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing error reports");
            }

            return category;
        }

        /// <summary>
        /// Analyze installed applications for uninstall management
        /// </summary>
        private async Task<List<InstalledApplication>> AnalyzeInstalledApplicationsAsync()
        {
            var applications = new List<InstalledApplication>();
            
            try
            {
                _logger.LogInformation("📱 Analyzing installed applications...");

                await Task.Run(() =>
                {
                    // Get applications from registry
                    var registryKeys = new[]
                    {
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                        @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
                    };

                    foreach (var keyPath in registryKeys)
                    {
                        try
                        {
                            using var key = Registry.LocalMachine.OpenSubKey(keyPath);
                            if (key != null)
                            {
                                foreach (var subKeyName in key.GetSubKeyNames())
                                {
                                    try
                                    {
                                        using var subKey = key.OpenSubKey(subKeyName);
                                        if (subKey != null)
                                        {
                                            var displayName = subKey.GetValue("DisplayName")?.ToString();
                                            if (!string.IsNullOrEmpty(displayName) && 
                                                !IsSystemComponent(subKey) &&
                                                !applications.Any(a => a.Name.Equals(displayName, StringComparison.OrdinalIgnoreCase)))
                                            {
                                                var app = new InstalledApplication
                                                {
                                                    Name = displayName,
                                                    Version = subKey.GetValue("DisplayVersion")?.ToString() ?? "Unknown",
                                                    Publisher = subKey.GetValue("Publisher")?.ToString() ?? "Unknown",
                                                    InstallDate = ParseInstallDate(subKey.GetValue("InstallDate")?.ToString()),
                                                    InstallLocation = subKey.GetValue("InstallLocation")?.ToString() ?? "",
                                                    UninstallString = subKey.GetValue("UninstallString")?.ToString() ?? "",
                                                    EstimatedSize = ParseSize(subKey.GetValue("EstimatedSize")?.ToString()),
                                                    RegistryKey = subKeyName
                                                };

                                                // Calculate actual size if install location exists
                                                if (!string.IsNullOrEmpty(app.InstallLocation) && Directory.Exists(app.InstallLocation))
                                                {
                                                    try
                                                    {
                                                        app.ActualSize = CalculateDirectorySize(app.InstallLocation);
                                                    }
                                                    catch
                                                    {
                                                        app.ActualSize = app.EstimatedSize;
                                                    }
                                                }
                                                else
                                                {
                                                    app.ActualSize = app.EstimatedSize;
                                                }

                                                applications.Add(app);
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        // Skip applications we can't read
                                        continue;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Could not access registry key {keyPath}: {ex.Message}");
                        }
                    }
                });

                _logger.LogInformation($"📱 Found {applications.Count} installed applications");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing installed applications");
            }

            return applications.OrderByDescending(a => a.ActualSize).ToList();
        }

        /// <summary>
        /// Accurate directory analysis with proper file filtering
        /// </summary>
        private void AnalyzeDirectoryAccurate(string path, CleanupCategory category, 
            bool isTemporary = false, bool isRecycleBin = false, bool logFilesOnly = false, int olderThanDays = 0)
        {
            if (!Directory.Exists(path) || !HasDirectoryAccess(path))
                return;

            try
            {
                var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
                var cutoffDate = DateTime.Now.AddDays(-olderThanDays);

                foreach (var file in files)
                {
                    try
                    {
                        var fileInfo = new FileInfo(file);
                        if (!fileInfo.Exists || (fileInfo.Attributes & FileAttributes.System) != 0)
                            continue;

                        // Skip if file is too new (for downloads folder)
                        if (olderThanDays > 0 && fileInfo.LastWriteTime > cutoffDate)
                            continue;

                        // Filter for log files only if specified
                        if (logFilesOnly && !IsLogFile(fileInfo))
                            continue;

                        // Filter for actual temporary files if in temp directory
                        if (isTemporary && !IsActualTempFile(fileInfo))
                            continue;

                        category.SizeBytes += fileInfo.Length;
                        category.ItemCount++;

                        // Add to files list if under limit
                        if (category.Files.Count < 100)
                        {
                            category.Files.Add(new CleanupFile
                            {
                                Path = file,
                                SizeBytes = fileInfo.Length,
                                LastModified = fileInfo.LastWriteTime
                            });
                        }
                    }
                    catch
                    {
                        // Skip files we can't access
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"Error analyzing directory {path}: {ex.Message}");
            }
        }

        /// <summary>
        /// Check if a file is actually a temporary file
        /// </summary>
        private bool IsActualTempFile(FileInfo fileInfo)
        {
            var fileName = fileInfo.Name.ToLowerInvariant();
            var extension = fileInfo.Extension.ToLowerInvariant();
            
            // Common temp file extensions
            var tempExtensions = new[] { ".tmp", ".temp", ".~tmp", ".log", ".dmp", ".chk", ".old", ".bak", ".$$$" };
            if (tempExtensions.Contains(extension))
                return true;
            
            // Common temp file prefixes
            var tempPrefixes = new[] { "tmp", "~$", "~wrl", "~df", "thumbs", "_temp", "temp_" };
            if (tempPrefixes.Any(prefix => fileName.StartsWith(prefix)))
                return true;
            
            // Files older than 24 hours in temp directory are likely safe to clean
            if (DateTime.Now - fileInfo.LastWriteTime > TimeSpan.FromHours(24))
                return true;
                
            return false;
        }

        /// <summary>
        /// Check if a file is a log file
        /// </summary>
        private bool IsLogFile(FileInfo fileInfo)
        {
            var extension = fileInfo.Extension.ToLowerInvariant();
            var logExtensions = new[] { ".log", ".dmp", ".evt", ".etl", ".wer" };
            return logExtensions.Contains(extension);
        }

        /// <summary>
        /// Check if an application is a system component
        /// </summary>
        private bool IsSystemComponent(RegistryKey subKey)
        {
            var systemComponent = subKey.GetValue("SystemComponent");
            if (systemComponent != null && systemComponent.ToString() == "1")
                return true;

            var publisher = subKey.GetValue("Publisher")?.ToString() ?? "";
            var systemPublishers = new[] { "Microsoft Corporation", "Microsoft", "Windows" };
            
            return systemPublishers.Any(p => publisher.Contains(p, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Parse install date from registry
        /// </summary>
        private DateTime ParseInstallDate(string dateString)
        {
            if (string.IsNullOrEmpty(dateString) || dateString.Length != 8)
                return DateTime.MinValue;

            if (DateTime.TryParseExact(dateString, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var date))
                return date;

            return DateTime.MinValue;
        }

        /// <summary>
        /// Parse size from registry (KB)
        /// </summary>
        private long ParseSize(string sizeString)
        {
            if (long.TryParse(sizeString, out var sizeKB))
                return sizeKB * 1024; // Convert KB to bytes

            return 0;
        }

        /// <summary>
        /// Calculate directory size accurately
        /// </summary>
        private long CalculateDirectorySize(string path)
        {
            if (!Directory.Exists(path))
                return 0;

            try
            {
                return Directory.GetFiles(path, "*", SearchOption.AllDirectories)
                    .Select(file => new FileInfo(file))
                    .Where(fileInfo => fileInfo.Exists)
                    .Sum(fileInfo => fileInfo.Length);
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Check if we have access to a directory
        /// </summary>
        private bool HasDirectoryAccess(string path)
        {
            try
            {
                Directory.GetFiles(path, "*", SearchOption.TopDirectoryOnly);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Format bytes to human readable string
        /// </summary>
        private string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }
    }

    /// <summary>
    /// Storage analysis result with all cleanup categories
    /// </summary>
    public class StorageAnalysisResult
    {
        public CleanupCategory TemporaryFiles { get; set; } = new();
        public CleanupCategory RecycleBin { get; set; } = new();
        public CleanupCategory BrowserData { get; set; } = new();
        public CleanupCategory SystemCache { get; set; } = new();
        public CleanupCategory LogFiles { get; set; } = new();
        public CleanupCategory DownloadFiles { get; set; } = new();
        public CleanupCategory IconCache { get; set; } = new();
        public CleanupCategory ThumbnailCache { get; set; } = new();
        public CleanupCategory WindowsUpdate { get; set; } = new();
        public CleanupCategory SystemErrorReports { get; set; } = new();
        public List<InstalledApplication> InstalledApplications { get; set; } = new();
        
        public long TotalCleanableSize { get; set; }
        public int TotalCleanableItems { get; set; }
    }

    /// <summary>
    /// Installed application information
    /// </summary>
    public class InstalledApplication
    {
        public string Name { get; set; } = "";
        public string Version { get; set; } = "";
        public string Publisher { get; set; } = "";
        public DateTime InstallDate { get; set; }
        public string InstallLocation { get; set; } = "";
        public string UninstallString { get; set; } = "";
        public long EstimatedSize { get; set; }
        public long ActualSize { get; set; }
        public string RegistryKey { get; set; } = "";
        public bool CanUninstall => !string.IsNullOrEmpty(UninstallString);
    }

    /// <summary>
    /// Cleanup category with files and metadata
    /// </summary>
    public class CleanupCategory
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string Color { get; set; } = "";
        public long SizeBytes { get; set; }
        public int ItemCount { get; set; }
        public List<CleanupFile> Files { get; set; } = new();
        public string FormattedSize => FormatBytes(SizeBytes);

        private string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }
    }

    /// <summary>
    /// Individual cleanup file information
    /// </summary>
    public class CleanupFile
    {
        public string Path { get; set; } = "";
        public long SizeBytes { get; set; }
        public DateTime LastModified { get; set; }
        public string FormattedSize => FormatBytes(SizeBytes);

        private string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }
    }
} 