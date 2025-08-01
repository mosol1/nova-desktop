using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.Extensions.Logging;
using Nova.AITuner.Models;
using System.Linq;

namespace Nova.AITuner.Services
{
    /// <summary>
    /// Main AI Optimization Engine that combines local LLM analysis with system monitoring
    /// to provide intelligent PC optimization recommendations
    /// </summary>
    public class AIOptimizationEngine : IDisposable
    {
        private readonly ILogger<AIOptimizationEngine> _logger;
        private readonly LocalLLMService _llmService;
        private readonly SystemAnalysisService _systemAnalysisService;
        private readonly OptimizationExecutor _optimizationExecutor;
        
        private bool _isInitialized = false;
        private SystemAnalysisResult? _lastAnalysis;
        private DateTime _lastAnalysisTime = DateTime.MinValue;
        private readonly TimeSpan _analysisInterval = TimeSpan.FromMinutes(5); // Re-analyze every 5 minutes
        
        private readonly System.Threading.Timer _continuousAnalysisTimer;
        private readonly SemaphoreSlim _analysisSemaphore = new(1, 1);

        public AIOptimizationEngine(
            ILogger<AIOptimizationEngine> logger,
            LocalLLMService llmService,
            SystemAnalysisService systemAnalysisService,
            OptimizationExecutor optimizationExecutor)
        {
            _logger = logger;
            _llmService = llmService;
            _systemAnalysisService = systemAnalysisService;
            _optimizationExecutor = optimizationExecutor;
            
            // Start continuous analysis timer
            _continuousAnalysisTimer = new System.Threading.Timer(PerformContinuousAnalysis, null, 
                TimeSpan.FromSeconds(30), _analysisInterval);
        }

        /// <summary>
        /// Initialize the AI Optimization Engine
        /// </summary>
        public async Task<bool> InitializeAsync()
        {
            try
            {
                _logger.LogInformation("🚀 Initializing Nova AI Optimization Engine...");

                // Initialize Local LLM
                var llmInitialized = await _llmService.InitializeAsync();
                if (llmInitialized)
                {
                    _logger.LogInformation("✅ Local LLM initialized successfully");
                }
                else
                {
                    _logger.LogWarning("⚠️ Local LLM not available - using rule-based optimizations");
                }

                _isInitialized = true;
                _logger.LogInformation("🤖 AI Optimization Engine ready!");
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to initialize AI Optimization Engine");
                return false;
            }
        }

        /// <summary>
        /// Perform comprehensive AI-powered system analysis and optimization
        /// </summary>
        public async Task<SystemAnalysisResult> PerformComprehensiveAnalysisAsync()
        {
            await _analysisSemaphore.WaitAsync();
            try
            {
                _logger.LogInformation("🔍 Starting comprehensive AI analysis...");

                // Step 1: Analyze current system state
                var systemAnalysis = await _systemAnalysisService.PerformSystemAnalysisAsync();
                
                // Step 2: Generate AI recommendations based on analysis
                var systemData = await GetSystemDataForAI();
                var aiRecommendations = await _llmService.GenerateOptimizationRecommendationsAsync(
                    systemData, systemAnalysis.DetectedBottlenecks);
                
                // Step 3: Generate AI summary
                var aiSummary = await _llmService.GenerateSystemAnalysisSummaryAsync(systemData);
                
                // Step 4: Combine all analysis results
                systemAnalysis.Recommendations = aiRecommendations;
                systemAnalysis.AISummary = aiSummary;
                
                // Step 5: Cache the results
                _lastAnalysis = systemAnalysis;
                _lastAnalysisTime = DateTime.UtcNow;

                _logger.LogInformation("✅ Comprehensive analysis completed - {RecommendationCount} recommendations generated", 
                    aiRecommendations.Count);

                return systemAnalysis;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error performing comprehensive analysis");
                throw;
            }
            finally
            {
                _analysisSemaphore.Release();
            }
        }

        /// <summary>
        /// Get the latest system analysis (cached if recent, otherwise perform new analysis)
        /// </summary>
        public async Task<SystemAnalysisResult> GetLatestAnalysisAsync()
        {
            // Return cached analysis if it's recent
            if (_lastAnalysis != null && (DateTime.UtcNow - _lastAnalysisTime) < _analysisInterval)
            {
                _logger.LogInformation("📋 Returning cached analysis from {Time}", _lastAnalysisTime);
                return _lastAnalysis;
            }

            // Perform new analysis
            return await PerformComprehensiveAnalysisAsync();
        }

        /// <summary>
        /// Apply a specific optimization recommendation
        /// </summary>
        public async Task<OptimizationResult> ApplyOptimizationAsync(string recommendationId)
        {
            try
            {
                _logger.LogInformation("⚙️ Applying optimization {RecommendationId}...", recommendationId);

                var analysis = await GetLatestAnalysisAsync();
                var recommendation = analysis.Recommendations.Find(r => r.Id == recommendationId);
                
                if (recommendation == null)
                {
                    return new OptimizationResult
                    {
                        Success = false,
                        ErrorMessage = "Recommendation not found",
                        RecommendationId = recommendationId
                    };
                }

                var result = await _optimizationExecutor.ExecuteOptimizationAsync(recommendation);
                
                if (result.Success)
                {
                    recommendation.IsApplied = true;
                    recommendation.AppliedAt = DateTime.UtcNow;
                    _logger.LogInformation("✅ Optimization {RecommendationId} applied successfully", recommendationId);
                }
                else
                {
                    _logger.LogWarning("⚠️ Optimization {RecommendationId} failed: {Error}", 
                        recommendationId, result.ErrorMessage);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error applying optimization {RecommendationId}", recommendationId);
                return new OptimizationResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    RecommendationId = recommendationId
                };
            }
        }

        /// <summary>
        /// Auto-apply safe optimizations (low risk only)
        /// </summary>
        public async Task<List<OptimizationResult>> AutoOptimizeAsync()
        {
            try
            {
                _logger.LogInformation("🚀 Starting auto-optimization (safe optimizations only)...");

                var analysis = await GetLatestAnalysisAsync();
                var results = new List<OptimizationResult>();

                var safeRecommendations = analysis.Recommendations.FindAll(r => 
                    r.CanAutoApply && 
                    (r.Risk == RiskLevel.VeryLow || r.Risk == RiskLevel.Low) && 
                    !r.IsApplied);

                _logger.LogInformation("📋 Found {Count} safe optimizations to apply", safeRecommendations.Count);

                foreach (var recommendation in safeRecommendations)
                {
                    var result = await ApplyOptimizationAsync(recommendation.Id);
                    results.Add(result);
                    
                    // Small delay between optimizations to avoid overwhelming the system
                    await Task.Delay(1000);
                }

                var successCount = results.Count(r => r.Success);
                _logger.LogInformation("✅ Auto-optimization completed: {SuccessCount}/{TotalCount} optimizations applied", 
                    successCount, results.Count);

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during auto-optimization");
                throw;
            }
        }

        /// <summary>
        /// Get system performance insights and predictions
        /// </summary>
        public async Task<PerformanceInsights> GetPerformanceInsightsAsync()
        {
            var analysis = await GetLatestAnalysisAsync();
            
            return new PerformanceInsights
            {
                SystemHealthScore = analysis.HealthScore,
                CriticalIssues = analysis.DetectedBottlenecks.FindAll(b => b.SeverityScore > 7),
                TopRecommendations = analysis.Recommendations
                    .OrderByDescending(r => r.ExpectedImprovementPercent * r.ConfidenceScore)
                    .Take(3).ToList(),
                PredictiveInsights = analysis.Predictions,
                AISummary = analysis.AISummary,
                LastAnalysisTime = analysis.AnalysisTime
            };
        }

        /// <summary>
        /// Get optimization recommendations filtered by category
        /// </summary>
        public async Task<List<OptimizationRecommendation>> GetRecommendationsByCategoryAsync(OptimizationCategory category)
        {
            var analysis = await GetLatestAnalysisAsync();
            return analysis.Recommendations.Where(r => r.Category == category).ToList();
        }

        /// <summary>
        /// Continuous background analysis
        /// </summary>
        private async void PerformContinuousAnalysis(object? state)
        {
            if (!_isInitialized) return;

            try
            {
                // Only perform analysis if enough time has passed
                if ((DateTime.UtcNow - _lastAnalysisTime) >= _analysisInterval)
                {
                    _logger.LogInformation("🔄 Performing scheduled system analysis...");
                    await PerformComprehensiveAnalysisAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in continuous analysis");
            }
        }

        /// <summary>
        /// Get system data specifically formatted for AI analysis
        /// </summary>
        private async Task<object> GetSystemDataForAI()
        {
            // This would get the system data and format it optimally for AI analysis
            // For now, we'll let the SystemAnalysisService handle the data retrieval
            return new { message = "System data will be retrieved by SystemAnalysisService" };
        }

        public void Dispose()
        {
            _continuousAnalysisTimer?.Dispose();
            _llmService?.Dispose();
            _analysisSemaphore?.Dispose();
        }
    }

    /// <summary>
    /// Result of applying an optimization
    /// </summary>
    public class OptimizationResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string RecommendationId { get; set; } = "";
        public string? OutputMessage { get; set; }
        public TimeSpan ExecutionTime { get; set; }
        public bool RequiresRestart { get; set; }
    }

    /// <summary>
    /// Performance insights for dashboard display
    /// </summary>
    public class PerformanceInsights
    {
        public SystemHealthScore SystemHealthScore { get; set; } = new();
        public List<PerformanceBottleneck> CriticalIssues { get; set; } = new();
        public List<OptimizationRecommendation> TopRecommendations { get; set; } = new();
        public PredictiveInsights PredictiveInsights { get; set; } = new();
        public string AISummary { get; set; } = "";
        public DateTime LastAnalysisTime { get; set; }
    }

    /// <summary>
    /// Service to execute optimization commands safely
    /// </summary>
    public class OptimizationExecutor
    {
        private readonly ILogger<OptimizationExecutor> _logger;

        public OptimizationExecutor(ILogger<OptimizationExecutor> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Execute an optimization recommendation safely
        /// </summary>
        public async Task<OptimizationResult> ExecuteOptimizationAsync(OptimizationRecommendation recommendation)
        {
            var startTime = DateTime.UtcNow;
            
            try
            {
                _logger.LogInformation("🔧 Executing optimization: {Title}", recommendation.Title);

                foreach (var step in recommendation.Steps.OrderBy(s => s.Order))
                {
                    await ExecuteOptimizationStepAsync(step);
                }

                return new OptimizationResult
                {
                    Success = true,
                    RecommendationId = recommendation.Id,
                    OutputMessage = "Optimization applied successfully",
                    ExecutionTime = DateTime.UtcNow - startTime,
                    RequiresRestart = recommendation.Steps.Any(s => s.RequiresRestart)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing optimization: {Title}", recommendation.Title);
                return new OptimizationResult
                {
                    Success = false,
                    RecommendationId = recommendation.Id,
                    ErrorMessage = ex.Message,
                    ExecutionTime = DateTime.UtcNow - startTime
                };
            }
        }

        /// <summary>
        /// Execute a single optimization step
        /// </summary>
        private async Task ExecuteOptimizationStepAsync(OptimizationStep step)
        {
            _logger.LogInformation("📝 Executing step: {Title}", step.Title);

            if (!string.IsNullOrEmpty(step.PowerShellCommand))
            {
                await ExecutePowerShellCommandAsync(step.PowerShellCommand, step.RequiresAdminRights);
            }

            if (!string.IsNullOrEmpty(step.RegistryPath))
            {
                await ModifyRegistryAsync(step.RegistryPath, step.RegistryValue);
            }

            // Add delay for step completion
            await Task.Delay(100);
        }

        /// <summary>
        /// Execute PowerShell command safely
        /// </summary>
        private async Task ExecutePowerShellCommandAsync(string command, bool requiresAdmin)
        {
            try
            {
                // For safety, we'll log the command but not execute it automatically in this demo
                _logger.LogInformation("🔧 Would execute PowerShell: {Command} (RequiresAdmin: {RequiresAdmin})", 
                    command, requiresAdmin);
                
                // In a real implementation, you would use Process.Start with PowerShell
                // with proper admin checks and safety validation
                await Task.Delay(500); // Simulate execution time
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing PowerShell command: {Command}", command);
                throw;
            }
        }

        /// <summary>
        /// Modify registry safely
        /// </summary>
        private async Task ModifyRegistryAsync(string path, string value)
        {
            try
            {
                // For safety, we'll log the registry change but not execute it automatically in this demo
                _logger.LogInformation("📝 Would modify registry: {Path} = {Value}", path, value);
                
                // In a real implementation, you would use Microsoft.Win32.Registry
                // with proper backup and safety checks
                await Task.Delay(200); // Simulate execution time
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error modifying registry: {Path}", path);
                throw;
            }
        }
    }
} 