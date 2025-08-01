using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nova.AITuner.Models
{
    /// <summary>
    /// Represents an AI-generated optimization recommendation
    /// </summary>
    public class OptimizationRecommendation
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string DetailedExplanation { get; set; } = "";
        public RecommendationType Type { get; set; }
        public OptimizationCategory Category { get; set; }
        public RiskLevel Risk { get; set; }
        public float ExpectedImprovementPercent { get; set; }
        public float ConfidenceScore { get; set; }
        public List<OptimizationStep> Steps { get; set; } = new();
        public bool CanAutoApply { get; set; }
        public bool IsApplied { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? AppliedAt { get; set; }
        public List<string> Tags { get; set; } = new();
        public SystemImpact Impact { get; set; } = new();
    }

    /// <summary>
    /// Individual step in an optimization process
    /// </summary>
    public class OptimizationStep
    {
        public int Order { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string PowerShellCommand { get; set; } = "";
        public string RegistryPath { get; set; } = "";
        public string RegistryValue { get; set; } = "";
        public bool RequiresRestart { get; set; }
        public bool RequiresAdminRights { get; set; }
        public TimeSpan EstimatedDuration { get; set; }
    }

    /// <summary>
    /// Expected impact of applying optimization
    /// </summary>
    public class SystemImpact
    {
        public float CpuPerformanceGain { get; set; }
        public float MemoryOptimization { get; set; }
        public float StorageSpeedImprovement { get; set; }
        public float PowerEfficiencyGain { get; set; }
        public float ThermalImprovement { get; set; }
        public float OverallPerformanceGain { get; set; }
    }

    /// <summary>
    /// Comprehensive system analysis result from AI
    /// </summary>
    public class SystemAnalysisResult
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime AnalysisTime { get; set; } = DateTime.UtcNow;
        public SystemHealthScore HealthScore { get; set; } = new();
        public List<PerformanceBottleneck> DetectedBottlenecks { get; set; } = new();
        public List<OptimizationRecommendation> Recommendations { get; set; } = new();
        public PerformancePattern Patterns { get; set; } = new();
        public PredictiveInsights Predictions { get; set; } = new();
        public string AISummary { get; set; } = "";
        public float AnalysisConfidence { get; set; }
    }

    /// <summary>
    /// Overall system health scoring
    /// </summary>
    public class SystemHealthScore
    {
        public float OverallScore { get; set; } // 0-100
        public float CpuHealth { get; set; }
        public float MemoryHealth { get; set; }
        public float StorageHealth { get; set; }
        public float ThermalHealth { get; set; }
        public float PowerEfficiencyScore { get; set; }
        public float StabilityScore { get; set; }
        public string HealthGrade => OverallScore switch
        {
            >= 90 => "Excellent",
            >= 80 => "Good",
            >= 70 => "Fair",
            >= 60 => "Poor",
            _ => "Critical"
        };
    }

    /// <summary>
    /// Detected performance bottleneck
    /// </summary>
    public class PerformanceBottleneck
    {
        public string Component { get; set; } = "";
        public string Issue { get; set; } = "";
        public float SeverityScore { get; set; } // 0-10
        public float ImpactOnPerformance { get; set; } // 0-100%
        public BottleneckType Type { get; set; }
        public List<string> Symptoms { get; set; } = new();
        public List<string> PossibleCauses { get; set; } = new();
    }

    /// <summary>
    /// Performance pattern analysis
    /// </summary>
    public class PerformancePattern
    {
        public List<UsagePattern> CpuPatterns { get; set; } = new();
        public List<UsagePattern> MemoryPatterns { get; set; } = new();
        public List<UsagePattern> DiskPatterns { get; set; } = new();
        public List<ThermalPattern> ThermalPatterns { get; set; } = new();
        public WorkloadCharacteristics Workload { get; set; } = new();
    }

    public class UsagePattern
    {
        public string PatternName { get; set; } = "";
        public TimeSpan Duration { get; set; }
        public float AverageUsage { get; set; }
        public float PeakUsage { get; set; }
        public List<DateTime> HighUsagePeriods { get; set; } = new();
    }

    public class ThermalPattern
    {
        public string Component { get; set; } = "";
        public float AverageTemperature { get; set; }
        public float MaxTemperature { get; set; }
        public bool ThermalThrottlingDetected { get; set; }
        public List<DateTime> HighTempPeriods { get; set; } = new();
    }

    public class WorkloadCharacteristics
    {
        public WorkloadType PrimaryWorkload { get; set; }
        public List<string> FrequentApplications { get; set; } = new();
        public bool IsGamingWorkload { get; set; }
        public bool IsCreativeWorkload { get; set; }
        public bool IsDevelopmentWorkload { get; set; }
        public bool IsProductivityWorkload { get; set; }
    }

    /// <summary>
    /// AI-generated predictive insights
    /// </summary>
    public class PredictiveInsights
    {
        public List<PredictedIssue> PotentialIssues { get; set; } = new();
        public MaintenanceRecommendations Maintenance { get; set; } = new();
        public PerformanceForecast Forecast { get; set; } = new();
    }

    public class PredictedIssue
    {
        public string Issue { get; set; } = "";
        public float Probability { get; set; } // 0-1
        public TimeSpan EstimatedTimeToOccurrence { get; set; }
        public string PreventionRecommendation { get; set; } = "";
    }

    public class MaintenanceRecommendations
    {
        public DateTime NextRecommendedCleanup { get; set; }
        public DateTime NextRecommendedRestart { get; set; }
        public List<string> PreventiveMaintenance { get; set; } = new();
    }

    public class PerformanceForecast
    {
        public float ProjectedPerformanceChange { get; set; } // % change over next month
        public List<string> TrendingIssues { get; set; } = new();
        public string PerformanceOutlook { get; set; } = "";
    }

    // Enums
    public enum RecommendationType
    {
        PerformanceOptimization,
        ThermalManagement,
        PowerEfficiency,
        StorageOptimization,
        MemoryManagement,
        SystemCleanup,
        SecurityEnhancement,
        StabilityImprovement,
        PreventiveMaintenance
    }

    public enum OptimizationCategory
    {
        CPU,
        Memory,
        Storage,
        GPU,
        Network,
        Power,
        Thermal,
        System,
        Gaming,
        Productivity
    }

    public enum RiskLevel
    {
        VeryLow,
        Low,
        Medium,
        High,
        VeryHigh
    }

    public enum BottleneckType
    {
        CPU,
        Memory,
        Storage,
        GPU,
        Thermal,
        Power,
        Network
    }

    public enum WorkloadType
    {
        Mixed,
        Gaming,
        Creative,
        Development,
        Productivity,
        Server,
        Unknown
    }
} 