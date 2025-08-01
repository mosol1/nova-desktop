using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Nova.Cleaner.Services
{
    public interface ICleanupService
    {
        // Basic cleanup operations
        Task<CleanupResult> PerformCleanupAsync(CleanupRequest request);
        Task<(long bytes, int files)> CleanTempFilesAsync();
        Task<(long bytes, int files)> CleanSystemCacheAsync();
        Task<(long bytes, int files)> CleanBrowserDataAsync();
        Task<(long bytes, int files)> CleanLogFilesAsync();
        Task<(long bytes, int files)> CleanRecycleBinAsync();
    }

    // Simple data models for the interface
    public class CleanupRequest
    {
        public bool cleanTempFiles { get; set; }
        public bool cleanSystemCache { get; set; }
        public bool cleanBrowserData { get; set; }
        public bool cleanLogFiles { get; set; }
        public bool cleanRecycleBin { get; set; }
        public bool cleanRegistryIssues { get; set; }
        public bool scheduleCleanup { get; set; }
        public string? scheduledTime { get; set; }
    }

    public class CleanupResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public long TotalBytesFreed { get; set; }
        public int TotalFilesRemoved { get; set; }
        public TimeSpan ExecutionTime { get; set; }
        public Dictionary<string, (long bytes, int files)> CategoryResults { get; set; } = new();
    }
} 