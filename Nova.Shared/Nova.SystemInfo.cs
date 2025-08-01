using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Threading.Tasks;
using System.Linq; // Added for .Any() and .Average()
using System.Runtime.Versioning;

namespace Nova.Shared
{
    /// <summary>
    /// Comprehensive system information provider for all Nova products
    /// Provides hardware monitoring, performance metrics, and system cleanup data
    /// </summary>
    public static class NovaSystemInfo
    {
        // Performance counters for real-time monitoring
        private static PerformanceCounter _cpuCounter;
        private static PerformanceCounter _ramCounter;
        private static readonly Dictionary<string, PerformanceCounter> _diskCounters = new();

        static NovaSystemInfo()
        {
            InitializeCounters();
        }

        private static void InitializeCounters()
        {
            try
            {
                _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                _ramCounter = new PerformanceCounter("Memory", "Available MBytes");
                
                // Initialize disk counters for all drives
                foreach (var drive in DriveInfo.GetDrives())
                {
                    if (drive.IsReady && drive.DriveType == DriveType.Fixed)
                    {
                        var driveName = drive.Name.Replace(":\\", ":");
                        try
                        {
                            _diskCounters[driveName] = new PerformanceCounter("PhysicalDisk", "% Idle Time", driveName);
                        }
                        catch { /* Ignore if counter not available */ }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but don't crash
                Console.WriteLine($"Error initializing performance counters: {ex.Message}");
            }
        }

        /// <summary>
        /// Get comprehensive system overview
        /// </summary>
        public static async Task<SystemOverview> GetSystemOverviewAsync()
        {
            var overview = new SystemOverview();
            
            // Get basic system info
            overview.ComputerName = Environment.MachineName;
            overview.UserName = Environment.UserName;
            overview.OSVersion = Environment.OSVersion.ToString();
            overview.ProcessorCount = Environment.ProcessorCount;
            overview.SystemUptime = TimeSpan.FromMilliseconds(Environment.TickCount);
            
            // Get hardware info
            overview.HardwareInfo = await GetHardwareInfoAsync();
            
            // Get performance metrics
            overview.PerformanceMetrics = GetPerformanceMetrics();
            
            // Get storage info
            overview.StorageInfo = GetStorageInfo();
            
            // Get memory info
            overview.MemoryInfo = GetMemoryInfo();
            
            return overview;
        }

        /// <summary>
        /// Get real-time performance metrics
        /// </summary>
        public static PerformanceMetrics GetPerformanceMetrics()
        {
            var metrics = new PerformanceMetrics();
            
            try
            {
                // CPU Usage
                if (_cpuCounter != null)
                {
                    _cpuCounter.NextValue(); // First call returns 0
                    System.Threading.Thread.Sleep(100);
                    metrics.CpuUsagePercent = Math.Round(_cpuCounter.NextValue(), 1);
                }

                // Memory Usage
                var totalMemory = GetTotalPhysicalMemory();
                var availableMemory = _ramCounter?.NextValue() ?? 0;
                var usedMemory = totalMemory - (availableMemory * 1024 * 1024);
                
                metrics.MemoryUsagePercent = totalMemory > 0 ? Math.Round((usedMemory / totalMemory) * 100, 1) : 0;
                metrics.MemoryUsedGB = Math.Round(usedMemory / (1024.0 * 1024.0 * 1024.0), 2);
                metrics.MemoryTotalGB = Math.Round(totalMemory / (1024.0 * 1024.0 * 1024.0), 2);

                // Disk Usage
                metrics.DiskMetrics = new List<DiskMetric>();
                foreach (var drive in DriveInfo.GetDrives())
                {
                    if (drive.IsReady && drive.DriveType == DriveType.Fixed)
                    {
                        var diskMetric = new DiskMetric
                        {
                            DriveLetter = drive.Name,
                            TotalSizeGB = Math.Round(drive.TotalSize / (1024.0 * 1024.0 * 1024.0), 2),
                            FreeSizeGB = Math.Round(drive.TotalFreeSpace / (1024.0 * 1024.0 * 1024.0), 2),
                            UsagePercent = Math.Round(((double)(drive.TotalSize - drive.TotalFreeSpace) / drive.TotalSize) * 100, 1)
                        };
                        metrics.DiskMetrics.Add(diskMetric);
                    }
                }

                // Temperature (if available)
                metrics.CpuTemperature = GetCpuTemperature();
                
                // Performance Score Calculation
                metrics.PerformanceScore = CalculatePerformanceScore(metrics);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting performance metrics: {ex.Message}");
            }

            return metrics;
        }

        /// <summary>
        /// Get comprehensive cleanup analysis
        /// </summary>
        public static async Task<CleanupAnalysis> GetCleanupAnalysisAsync()
        {
            var analysis = new CleanupAnalysis();
            
            try
            {
                var tasks = new List<Task>
                {
                    Task.Run(() => analysis.TempFiles = AnalyzeTempFiles()),
                    Task.Run(() => analysis.SystemCache = AnalyzeSystemCache()),
                    Task.Run(() => analysis.BrowserData = AnalyzeBrowserData()),
                    Task.Run(() => analysis.LogFiles = AnalyzeLogFiles()),
                    Task.Run(() => analysis.RecycleBin = AnalyzeRecycleBin()),
                    Task.Run(() => analysis.OldDownloads = AnalyzeOldDownloads()),
                    Task.Run(() => analysis.RegistryIssues = AnalyzeRegistryIssues())
                };

                await Task.WhenAll(tasks);
                
                analysis.TotalCleanableSize = analysis.TempFiles.SizeBytes + 
                                           analysis.SystemCache.SizeBytes + 
                                           analysis.BrowserData.SizeBytes + 
                                           analysis.LogFiles.SizeBytes + 
                                           analysis.RecycleBin.SizeBytes + 
                                           analysis.OldDownloads.SizeBytes;
                
                analysis.TotalCleanableItems = analysis.TempFiles.ItemCount + 
                                             analysis.SystemCache.ItemCount + 
                                             analysis.BrowserData.ItemCount + 
                                             analysis.LogFiles.ItemCount + 
                                             analysis.RecycleBin.ItemCount + 
                                             analysis.OldDownloads.ItemCount +
                                             analysis.RegistryIssues.ItemCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error performing cleanup analysis: {ex.Message}");
            }

            return analysis;
        }

        #region Hardware Information
        
        private static async Task<HardwareInfo> GetHardwareInfoAsync()
        {
            var hardware = new HardwareInfo();
            
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
                foreach (ManagementObject obj in searcher.Get())
                {
                    hardware.ProcessorName = obj["Name"]?.ToString() ?? "Unknown";
                    hardware.ProcessorCores = Convert.ToInt32(obj["NumberOfCores"] ?? 0);
                    hardware.ProcessorThreads = Convert.ToInt32(obj["NumberOfLogicalProcessors"] ?? 0);
                    break;
                }

                using var gpuSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
                foreach (ManagementObject obj in gpuSearcher.Get())
                {
                    var name = obj["Name"]?.ToString();
                    if (!string.IsNullOrEmpty(name) && !name.Contains("Microsoft Basic"))
                    {
                        hardware.GraphicsCard = name;
                        break;
                    }
                }

                using var motherboardSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard");
                foreach (ManagementObject obj in motherboardSearcher.Get())
                {
                    hardware.Motherboard = $"{obj["Manufacturer"]} {obj["Product"]}";
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting hardware info: {ex.Message}");
            }

            return hardware;
        }

        #endregion

        #region Cleanup Analysis Methods

        private static CleanupCategory AnalyzeTempFiles()
        {
            var category = new CleanupCategory { Name = "Temporary Files", Color = "#EF4444" };
            var tempPaths = new[]
            {
                Path.GetTempPath(),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp")
            };

            foreach (var path in tempPaths)
            {
                if (Directory.Exists(path))
                {
                    AnalyzeDirectory(path, category);
                }
            }

            return category;
        }

        private static CleanupCategory AnalyzeSystemCache()
        {
            var category = new CleanupCategory { Name = "System Cache", Color = "#F59E0B" };
            var cachePaths = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "INetCache"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SoftwareDistribution", "Download"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "config", "systemprofile", "AppData", "Local", "Microsoft", "Windows", "INetCache")
            };

            foreach (var path in cachePaths)
            {
                if (Directory.Exists(path))
                {
                    AnalyzeDirectory(path, category);
                }
            }

            return category;
        }

        private static CleanupCategory AnalyzeBrowserData()
        {
            var category = new CleanupCategory { Name = "Browser Data", Color = "#8B5CF6" };
            var browserPaths = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google", "Chrome", "User Data", "Default", "Cache"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Edge", "User Data", "Default", "Cache"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Mozilla", "Firefox", "Profiles")
            };

            foreach (var path in browserPaths)
            {
                if (Directory.Exists(path))
                {
                    AnalyzeDirectory(path, category);
                }
            }

            return category;
        }

        private static CleanupCategory AnalyzeLogFiles()
        {
            var category = new CleanupCategory { Name = "Log Files", Color = "#06B6D4" };
            var logPaths = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Logs"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Debug"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft", "Windows", "WER")
            };

            foreach (var path in logPaths)
            {
                if (Directory.Exists(path))
                {
                    AnalyzeDirectory(path, category, "*.log");
                }
            }

            return category;
        }

        private static CleanupCategory AnalyzeRecycleBin()
        {
            var category = new CleanupCategory { Name = "Recycle Bin", Color = "#F97316" };
            
            try
            {
                var recycleBinPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "$RECYCLE.BIN");
                if (Directory.Exists(recycleBinPath))
                {
                    AnalyzeDirectory(recycleBinPath, category);
                }
            }
            catch { }

            return category;
        }

        private static CleanupCategory AnalyzeOldDownloads()
        {
            var category = new CleanupCategory { Name = "Old Downloads", Color = "#10B981" };
            var downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            
            if (Directory.Exists(downloadsPath))
            {
                try
                {
                    var files = Directory.GetFiles(downloadsPath);
                    var oldFiles = files.Where(file => 
                        File.GetLastWriteTime(file) < DateTime.Now.AddDays(-30)).ToArray();
                    
                    foreach (var file in oldFiles)
                    {
                        try
                        {
                            var fileInfo = new FileInfo(file);
                            category.SizeBytes += fileInfo.Length;
                            category.ItemCount++;
                            category.Files.Add(new CleanupFile
                            {
                                Path = file,
                                SizeBytes = fileInfo.Length,
                                LastModified = fileInfo.LastWriteTime
                            });
                        }
                        catch { }
                    }
                }
                catch { }
            }

            return category;
        }

        private static CleanupCategory AnalyzeRegistryIssues()
        {
            var category = new CleanupCategory { Name = "Registry Issues", Color = "#DC2626" };
            
            try
            {
                // Check for common registry issues
                var registryKeys = new[]
                {
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                    @"SOFTWARE\Classes",
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run"
                };

                foreach (var keyPath in registryKeys)
                {
                    try
                    {
                        using var key = Registry.LocalMachine.OpenSubKey(keyPath);
                        if (key != null)
                        {
                            // Simple check for broken entries
                            var subKeyNames = key.GetSubKeyNames();
                            category.ItemCount += subKeyNames.Where(name => 
                                string.IsNullOrEmpty(name) || name.Contains("temp")).Count();
                        }
                    }
                    catch { }
                }
            }
            catch { }

            return category;
        }

        private static void AnalyzeDirectory(string path, CleanupCategory category, string pattern = "*.*")
        {
            try
            {
                if (!Directory.Exists(path)) return;

                var files = Directory.GetFiles(path, pattern, SearchOption.AllDirectories);
                foreach (var file in files)
                {
                    try
                    {
                        var fileInfo = new FileInfo(file);
                        category.SizeBytes += fileInfo.Length;
                        category.ItemCount++;
                        category.Files.Add(new CleanupFile
                        {
                            Path = file,
                            SizeBytes = fileInfo.Length,
                            LastModified = fileInfo.LastWriteTime
                        });
                    }
                    catch { }
                }
            }
            catch { }
        }

        #endregion

        #region Helper Methods

        private static long GetTotalPhysicalMemory()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
                foreach (ManagementObject obj in searcher.Get())
                {
                    return Convert.ToInt64(obj["TotalPhysicalMemory"]);
                }
            }
            catch { }
            return 0;
        }

        private static double GetCpuTemperature()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher(@"root\WMI", "SELECT * FROM MSAcpi_ThermalZoneTemperature");
                foreach (ManagementObject obj in searcher.Get())
                {
                    var temp = Convert.ToDouble(obj["CurrentTemperature"]);
                    return Math.Round((temp / 10.0) - 273.15, 1); // Convert from Kelvin to Celsius
                }
            }
            catch { }
            return 0;
        }

        private static StorageInfo GetStorageInfo()
        {
            var storageInfo = new StorageInfo();
            
            foreach (var drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady && drive.DriveType == DriveType.Fixed)
                {
                    storageInfo.TotalSpace += drive.TotalSize;
                    storageInfo.FreeSpace += drive.TotalFreeSpace;
                }
            }
            
            storageInfo.UsedSpace = storageInfo.TotalSpace - storageInfo.FreeSpace;
            storageInfo.UsagePercent = storageInfo.TotalSpace > 0 ? 
                Math.Round((double)storageInfo.UsedSpace / storageInfo.TotalSpace * 100, 1) : 0;
            
            return storageInfo;
        }

        private static MemoryInfo GetMemoryInfo()
        {
            var memoryInfo = new MemoryInfo();
            
            try
            {
                memoryInfo.TotalMemory = GetTotalPhysicalMemory();
                var availableMemory = _ramCounter?.NextValue() ?? 0;
                memoryInfo.AvailableMemory = (long)(availableMemory * 1024 * 1024);
                memoryInfo.UsedMemory = memoryInfo.TotalMemory - memoryInfo.AvailableMemory;
                memoryInfo.UsagePercent = memoryInfo.TotalMemory > 0 ?
                    Math.Round((double)memoryInfo.UsedMemory / memoryInfo.TotalMemory * 100, 1) : 0;
            }
            catch { }
            
            return memoryInfo;
        }

        private static int CalculatePerformanceScore(PerformanceMetrics metrics)
        {
            // Performance score calculation based on multiple factors
            var cpuScore = Math.Max(0, 100 - metrics.CpuUsagePercent);
            var memoryScore = Math.Max(0, 100 - metrics.MemoryUsagePercent);
            var diskScore = metrics.DiskMetrics.Any() ? 
                Math.Max(0, 100 - metrics.DiskMetrics.Average(d => d.UsagePercent)) : 100;
            
            var overallScore = (cpuScore * 0.4 + memoryScore * 0.4 + diskScore * 0.2);
            return Math.Max(1, Math.Min(100, (int)Math.Round(overallScore)));
        }

        #endregion
    }

    #region Data Models

    public class SystemOverview
    {
        public string ComputerName { get; set; } = "";
        public string UserName { get; set; } = "";
        public string OSVersion { get; set; } = "";
        public int ProcessorCount { get; set; }
        public TimeSpan SystemUptime { get; set; }
        public HardwareInfo HardwareInfo { get; set; } = new();
        public PerformanceMetrics PerformanceMetrics { get; set; } = new();
        public StorageInfo StorageInfo { get; set; } = new();
        public MemoryInfo MemoryInfo { get; set; } = new();
    }

    public class HardwareInfo
    {
        public string ProcessorName { get; set; } = "";
        public int ProcessorCores { get; set; }
        public int ProcessorThreads { get; set; }
        public string GraphicsCard { get; set; } = "";
        public string Motherboard { get; set; } = "";
    }

    public class PerformanceMetrics
    {
        public double CpuUsagePercent { get; set; }
        public double MemoryUsagePercent { get; set; }
        public double MemoryUsedGB { get; set; }
        public double MemoryTotalGB { get; set; }
        public double CpuTemperature { get; set; }
        public int PerformanceScore { get; set; }
        public List<DiskMetric> DiskMetrics { get; set; } = new();
    }

    public class DiskMetric
    {
        public string DriveLetter { get; set; } = "";
        public double TotalSizeGB { get; set; }
        public double FreeSizeGB { get; set; }
        public double UsagePercent { get; set; }
    }

    public class StorageInfo
    {
        public long TotalSpace { get; set; }
        public long FreeSpace { get; set; }
        public long UsedSpace { get; set; }
        public double UsagePercent { get; set; }
    }

    public class MemoryInfo
    {
        public long TotalMemory { get; set; }
        public long AvailableMemory { get; set; }
        public long UsedMemory { get; set; }
        public double UsagePercent { get; set; }
    }

    public class CleanupAnalysis
    {
        public CleanupCategory TempFiles { get; set; } = new();
        public CleanupCategory SystemCache { get; set; } = new();
        public CleanupCategory BrowserData { get; set; } = new();
        public CleanupCategory LogFiles { get; set; } = new();
        public CleanupCategory RecycleBin { get; set; } = new();
        public CleanupCategory OldDownloads { get; set; } = new();
        public CleanupCategory RegistryIssues { get; set; } = new();
        public long TotalCleanableSize { get; set; }
        public int TotalCleanableItems { get; set; }
    }

    public class CleanupCategory
    {
        public string Name { get; set; } = "";
        public string Color { get; set; } = "";
        public long SizeBytes { get; set; }
        public int ItemCount { get; set; }
        public List<CleanupFile> Files { get; set; } = new();
        
        public string FormattedSize
        {
            get
            {
                if (SizeBytes < 1024) return $"{SizeBytes} B";
                if (SizeBytes < 1024 * 1024) return $"{SizeBytes / 1024.0:F1} KB";
                if (SizeBytes < 1024 * 1024 * 1024) return $"{SizeBytes / (1024.0 * 1024.0):F1} MB";
                return $"{SizeBytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
            }
        }
    }

    public class CleanupFile
    {
        public string Path { get; set; } = "";
        public long SizeBytes { get; set; }
        public DateTime LastModified { get; set; }
    }

    #endregion
} 