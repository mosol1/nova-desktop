using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Nova.AITuner.Models;

namespace Nova.AITuner.Services
{
    /// <summary>
    /// Service that analyzes system performance data from Nova System Monitor
    /// and detects bottlenecks for AI optimization recommendations
    /// </summary>
    public class SystemAnalysisService
    {
        private readonly ILogger<SystemAnalysisService> _logger;
        private readonly HttpClient _httpClient;
        private readonly string _systemMonitorApiUrl = "http://localhost:5002/api/systemmonitor/performance";

        public SystemAnalysisService(ILogger<SystemAnalysisService> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        /// <summary>
        /// Perform comprehensive system analysis using data from Nova System Monitor
        /// </summary>
        public async Task<SystemAnalysisResult> PerformSystemAnalysisAsync()
        {
            try
            {
                _logger.LogInformation("🔍 Starting comprehensive system analysis...");

                // Get system data from Nova System Monitor
                var systemData = await GetSystemDataAsync();
                if (systemData == null)
                {
                    throw new Exception("Failed to retrieve system data from Nova System Monitor");
                }

                // Analyze performance patterns
                var bottlenecks = AnalyzePerformanceBottlenecks(systemData);
                var healthScore = CalculateSystemHealthScore(systemData);
                var patterns = AnalyzePerformancePatterns(systemData);
                var predictions = GeneratePredictiveInsights(systemData, bottlenecks);

                var result = new SystemAnalysisResult
                {
                    HealthScore = healthScore,
                    DetectedBottlenecks = bottlenecks,
                    Patterns = patterns,
                    Predictions = predictions,
                    AnalysisConfidence = CalculateAnalysisConfidence(systemData, bottlenecks)
                };

                _logger.LogInformation("✅ System analysis completed - Health Score: {Score:F1}", healthScore.OverallScore);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error performing system analysis");
                throw;
            }
        }

        /// <summary>
        /// Get real-time system data from Nova System Monitor
        /// </summary>
        private async Task<object?> GetSystemDataAsync()
        {
            try
            {
                _logger.LogInformation("📊 Fetching system data from Nova System Monitor...");
                
                var response = await _httpClient.GetAsync(_systemMonitorApiUrl);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("⚠️ System Monitor API returned {StatusCode}", response.StatusCode);
                    return null;
                }

                var jsonContent = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<ApiResponse>(jsonContent, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });

                if (apiResponse?.Success == true)
                {
                    _logger.LogInformation("✅ Retrieved system data successfully");
                    return apiResponse.Data;
                }

                _logger.LogWarning("⚠️ System Monitor API returned unsuccessful response");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error fetching system data from Nova System Monitor");
                return null;
            }
        }

        /// <summary>
        /// Analyze system data to detect performance bottlenecks
        /// </summary>
        private List<PerformanceBottleneck> AnalyzePerformanceBottlenecks(object systemData)
        {
            var bottlenecks = new List<PerformanceBottleneck>();

            try
            {
                // Parse the system data JSON
                var jsonElement = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(systemData));
                
                // Analyze CPU bottlenecks
                if (jsonElement.TryGetProperty("cpu", out var cpuData))
                {
                    AnalyzeCpuBottlenecks(cpuData, bottlenecks);
                }

                // Analyze Memory bottlenecks
                if (jsonElement.TryGetProperty("memory", out var memoryData))
                {
                    AnalyzeMemoryBottlenecks(memoryData, bottlenecks);
                }

                // Analyze Storage bottlenecks
                if (jsonElement.TryGetProperty("storage", out var storageData))
                {
                    AnalyzeStorageBottlenecks(storageData, bottlenecks);
                }

                // Analyze GPU bottlenecks
                if (jsonElement.TryGetProperty("gpu", out var gpuData))
                {
                    AnalyzeGpuBottlenecks(gpuData, bottlenecks);
                }

                // Analyze Thermal bottlenecks
                AnalyzeThermalBottlenecks(jsonElement, bottlenecks);

                _logger.LogInformation("🔍 Detected {Count} performance bottlenecks", bottlenecks.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing performance bottlenecks");
            }

            return bottlenecks;
        }

        /// <summary>
        /// Analyze CPU performance for bottlenecks
        /// </summary>
        private void AnalyzeCpuBottlenecks(JsonElement cpuData, List<PerformanceBottleneck> bottlenecks)
        {
            if (cpuData.TryGetProperty("usage", out var usageElement) && usageElement.TryGetSingle(out var usage))
            {
                if (usage > 85)
                {
                    bottlenecks.Add(new PerformanceBottleneck
                    {
                        Component = "CPU",
                        Issue = $"High CPU usage detected ({usage:F1}%)",
                        SeverityScore = Math.Min(10, (usage - 50) / 5),
                        ImpactOnPerformance = Math.Min(100, (usage - 50) * 2),
                        Type = BottleneckType.CPU,
                        Symptoms = new List<string> { "System responsiveness decreased", "Applications running slowly" },
                        PossibleCauses = new List<string> { "Background processes", "Insufficient CPU power", "Thermal throttling" }
                    });
                }
            }

            if (cpuData.TryGetProperty("temperature", out var tempElement) && tempElement.TryGetSingle(out var temperature))
            {
                if (temperature > 85)
                {
                    bottlenecks.Add(new PerformanceBottleneck
                    {
                        Component = "CPU",
                        Issue = $"High CPU temperature detected ({temperature:F1}°C)",
                        SeverityScore = Math.Min(10, (temperature - 70) / 3),
                        ImpactOnPerformance = Math.Min(100, (temperature - 70) * 2),
                        Type = BottleneckType.Thermal,
                        Symptoms = new List<string> { "CPU thermal throttling", "Performance degradation" },
                        PossibleCauses = new List<string> { "Inadequate cooling", "Dust buildup", "High ambient temperature" }
                    });
                }
            }
        }

        /// <summary>
        /// Analyze Memory performance for bottlenecks
        /// </summary>
        private void AnalyzeMemoryBottlenecks(JsonElement memoryData, List<PerformanceBottleneck> bottlenecks)
        {
            if (memoryData.TryGetProperty("percentage", out var percentElement) && percentElement.TryGetSingle(out var percentage))
            {
                if (percentage > 85)
                {
                    bottlenecks.Add(new PerformanceBottleneck
                    {
                        Component = "Memory",
                        Issue = $"High memory usage detected ({percentage:F1}%)",
                        SeverityScore = Math.Min(10, (percentage - 60) / 4),
                        ImpactOnPerformance = Math.Min(100, (percentage - 60) * 2.5f),
                        Type = BottleneckType.Memory,
                        Symptoms = new List<string> { "Slow application switching", "System lag", "Page file usage" },
                        PossibleCauses = new List<string> { "Memory leaks", "Too many applications", "Insufficient RAM" }
                    });
                }
            }
        }

        /// <summary>
        /// Analyze Storage performance for bottlenecks
        /// </summary>
        private void AnalyzeStorageBottlenecks(JsonElement storageData, List<PerformanceBottleneck> bottlenecks)
        {
            if (storageData.ValueKind == JsonValueKind.Array)
            {
                foreach (var disk in storageData.EnumerateArray())
                {
                    if (disk.TryGetProperty("percentage", out var percentElement) && 
                        percentElement.TryGetSingle(out var percentage) && percentage > 90)
                    {
                        var diskName = disk.TryGetProperty("name", out var nameElement) ? 
                            nameElement.GetString() ?? "Unknown Drive" : "Unknown Drive";

                        bottlenecks.Add(new PerformanceBottleneck
                        {
                            Component = "Storage",
                            Issue = $"Low disk space on {diskName} ({percentage:F1}% full)",
                            SeverityScore = Math.Min(10, (percentage - 80) / 2),
                            ImpactOnPerformance = Math.Min(100, (percentage - 80) * 5),
                            Type = BottleneckType.Storage,
                            Symptoms = new List<string> { "Slow file operations", "System warnings", "Application crashes" },
                            PossibleCauses = new List<string> { "Large files", "System cache", "Log files", "Temporary files" }
                        });
                    }
                }
            }
        }

        /// <summary>
        /// Analyze GPU performance for bottlenecks
        /// </summary>
        private void AnalyzeGpuBottlenecks(JsonElement gpuData, List<PerformanceBottleneck> bottlenecks)
        {
            if (gpuData.ValueKind == JsonValueKind.Array)
            {
                foreach (var gpu in gpuData.EnumerateArray())
                {
                    if (gpu.TryGetProperty("usage", out var usageElement) && usageElement.TryGetSingle(out var usage) && usage > 95)
                    {
                        var gpuName = gpu.TryGetProperty("name", out var nameElement) ? 
                            nameElement.GetString() ?? "Unknown GPU" : "Unknown GPU";

                        bottlenecks.Add(new PerformanceBottleneck
                        {
                            Component = "GPU",
                            Issue = $"High GPU usage on {gpuName} ({usage:F1}%)",
                            SeverityScore = Math.Min(10, (usage - 70) / 3),
                            ImpactOnPerformance = Math.Min(100, (usage - 70) * 3),
                            Type = BottleneckType.GPU,
                            Symptoms = new List<string> { "Frame rate drops", "Visual stuttering", "Rendering delays" },
                            PossibleCauses = new List<string> { "Demanding applications", "High resolution", "Insufficient GPU power" }
                        });
                    }
                }
            }
        }

        /// <summary>
        /// Analyze thermal performance across all components
        /// </summary>
        private void AnalyzeThermalBottlenecks(JsonElement systemData, List<PerformanceBottleneck> bottlenecks)
        {
            // Check CPU temperature (already handled in CPU analysis)
            // Check GPU temperatures
            if (systemData.TryGetProperty("gpu", out var gpuData) && gpuData.ValueKind == JsonValueKind.Array)
            {
                foreach (var gpu in gpuData.EnumerateArray())
                {
                    if (gpu.TryGetProperty("temperature", out var tempElement) && tempElement.TryGetSingle(out var temperature) && temperature > 85)
                    {
                        var gpuName = gpu.TryGetProperty("name", out var nameElement) ? 
                            nameElement.GetString() ?? "Unknown GPU" : "Unknown GPU";

                        bottlenecks.Add(new PerformanceBottleneck
                        {
                            Component = "GPU",
                            Issue = $"High GPU temperature on {gpuName} ({temperature:F1}°C)",
                            SeverityScore = Math.Min(10, (temperature - 70) / 2),
                            ImpactOnPerformance = Math.Min(100, (temperature - 70) * 2),
                            Type = BottleneckType.Thermal,
                            Symptoms = new List<string> { "GPU thermal throttling", "Fan noise", "Performance drops" },
                            PossibleCauses = new List<string> { "Inadequate GPU cooling", "Dust on GPU", "High workload" }
                        });
                    }
                }
            }
        }

        /// <summary>
        /// Calculate overall system health score
        /// </summary>
        private SystemHealthScore CalculateSystemHealthScore(object systemData)
        {
            var score = new SystemHealthScore();

            try
            {
                var jsonElement = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(systemData));

                // CPU Health (0-100)
                if (jsonElement.TryGetProperty("cpu", out var cpuData))
                {
                    var cpuUsage = cpuData.TryGetProperty("usage", out var usageElement) && usageElement.TryGetSingle(out var usage) ? usage : 0;
                    var cpuTemp = cpuData.TryGetProperty("temperature", out var tempElement) && tempElement.TryGetSingle(out var temp) ? temp : 40;
                    
                    score.CpuHealth = Math.Max(0, 100 - (cpuUsage * 0.5f) - Math.Max(0, (cpuTemp - 70) * 2));
                }

                // Memory Health
                if (jsonElement.TryGetProperty("memory", out var memoryData))
                {
                    var memoryUsage = memoryData.TryGetProperty("percentage", out var percentElement) && percentElement.TryGetSingle(out var percent) ? percent : 0;
                    score.MemoryHealth = Math.Max(0, 100 - (memoryUsage * 0.8f));
                }

                // Storage Health
                if (jsonElement.TryGetProperty("storage", out var storageData) && storageData.ValueKind == JsonValueKind.Array)
                {
                    float totalStorageHealth = 0;
                    int driveCount = 0;
                    
                    foreach (var drive in storageData.EnumerateArray())
                    {
                        if (drive.TryGetProperty("percentage", out var drivePercentElement) && drivePercentElement.TryGetSingle(out var drivePercent))
                        {
                            totalStorageHealth += Math.Max(0, 100 - (drivePercent * 0.8f));
                            driveCount++;
                        }
                    }
                    
                    score.StorageHealth = driveCount > 0 ? totalStorageHealth / driveCount : 100;
                }

                // Thermal Health
                var maxTemp = 40f;
                if (jsonElement.TryGetProperty("cpu", out var cpuTempData) && 
                    cpuTempData.TryGetProperty("temperature", out var cpuTempElement) && 
                    cpuTempElement.TryGetSingle(out var cpuTemperature))
                {
                    maxTemp = Math.Max(maxTemp, cpuTemperature);
                }

                score.ThermalHealth = Math.Max(0, 100 - Math.Max(0, (maxTemp - 70) * 3));

                // Power Efficiency (simplified calculation)
                score.PowerEfficiencyScore = (score.CpuHealth + score.ThermalHealth) / 2;

                // Stability Score (based on overall system stress)
                score.StabilityScore = (score.CpuHealth + score.MemoryHealth + score.StorageHealth) / 3;

                // Overall Score
                score.OverallScore = (score.CpuHealth + score.MemoryHealth + score.StorageHealth + 
                                    score.ThermalHealth + score.PowerEfficiencyScore + score.StabilityScore) / 6;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating system health score");
                // Return default scores if calculation fails
                score.OverallScore = 75;
                score.CpuHealth = 75;
                score.MemoryHealth = 75;
                score.StorageHealth = 75;
                score.ThermalHealth = 75;
                score.PowerEfficiencyScore = 75;
                score.StabilityScore = 75;
            }

            return score;
        }

        /// <summary>
        /// Analyze performance patterns over time (simplified for now)
        /// </summary>
        private PerformancePattern AnalyzePerformancePatterns(object systemData)
        {
            // This would typically analyze historical data, but for now we'll create basic patterns
            return new PerformancePattern
            {
                Workload = new WorkloadCharacteristics
                {
                    PrimaryWorkload = WorkloadType.Mixed,
                    IsProductivityWorkload = true
                }
            };
        }

        /// <summary>
        /// Generate predictive insights based on current system state
        /// </summary>
        private PredictiveInsights GeneratePredictiveInsights(object systemData, List<PerformanceBottleneck> bottlenecks)
        {
            var insights = new PredictiveInsights
            {
                Maintenance = new MaintenanceRecommendations
                {
                    NextRecommendedCleanup = DateTime.Now.AddDays(7),
                    NextRecommendedRestart = DateTime.Now.AddDays(3),
                    PreventiveMaintenance = new List<string>
                    {
                        "Clear temporary files",
                        "Update system drivers",
                        "Check for Windows updates"
                    }
                },
                Forecast = new PerformanceForecast
                {
                    ProjectedPerformanceChange = bottlenecks.Count > 3 ? -5.0f : 2.0f,
                    PerformanceOutlook = bottlenecks.Count > 3 ? "Performance may degrade without optimization" : "System performance is stable"
                }
            };

            // Add predicted issues based on current bottlenecks
            foreach (var bottleneck in bottlenecks)
            {
                if (bottleneck.SeverityScore > 7)
                {
                    insights.PotentialIssues.Add(new PredictedIssue
                    {
                        Issue = $"{bottleneck.Component} performance degradation",
                        Probability = 0.7f,
                        EstimatedTimeToOccurrence = TimeSpan.FromDays(14),
                        PreventionRecommendation = $"Address {bottleneck.Issue.ToLower()}"
                    });
                }
            }

            return insights;
        }

        /// <summary>
        /// Calculate confidence level for the analysis
        /// </summary>
        private float CalculateAnalysisConfidence(object systemData, List<PerformanceBottleneck> bottlenecks)
        {
            // Base confidence
            float confidence = 0.8f;

            // Reduce confidence if we couldn't get system data
            if (systemData == null) confidence -= 0.3f;

            // Increase confidence if we detected clear bottlenecks
            if (bottlenecks.Count > 0) confidence += 0.1f;

            return Math.Max(0.1f, Math.Min(1.0f, confidence));
        }
    }

    /// <summary>
    /// API response structure for System Monitor data
    /// </summary>
    public class ApiResponse
    {
        public bool Success { get; set; }
        public object? Data { get; set; }
        public string? Error { get; set; }
    }
} 