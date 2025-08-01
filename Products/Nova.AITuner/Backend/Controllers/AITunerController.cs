using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Nova.AITuner.Models;
using Nova.AITuner.Services;

namespace Nova.AITuner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AITunerController : ControllerBase
    {
        private readonly ILogger<AITunerController> _logger;
        private readonly ProductService _productService;
        private readonly AIOptimizationEngine _aiOptimizationEngine;

        public AITunerController(
            ILogger<AITunerController> logger,
            ProductService productService,
            AIOptimizationEngine aiOptimizationEngine)
        {
            _logger = logger;
            _productService = productService;
            _aiOptimizationEngine = aiOptimizationEngine;
        }

        /// <summary>
        /// Get service status and health
        /// </summary>
        [HttpGet("status")]
        public ActionResult<object> GetStatus()
        {
            try
            {
                var status = _productService.GetServiceStatus();
                return Ok(new { success = true, data = status });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting service status");
                return StatusCode(500, new { success = false, error = "Failed to get service status" });
            }
        }

        /// <summary>
        /// Get comprehensive system analysis with AI recommendations
        /// </summary>
        [HttpGet("analysis")]
        public async Task<ActionResult<SystemAnalysisResult>> GetSystemAnalysis()
        {
            try
            {
                _logger.LogInformation("📊 API: Getting system analysis...");
                var analysis = await _productService.GetSystemAnalysisAsync();
                
                return Ok(new { 
                    success = true, 
                    data = analysis,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error getting system analysis");
                return StatusCode(500, new { 
                    success = false, 
                    error = "Failed to get system analysis",
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// Get performance insights for dashboard
        /// </summary>
        [HttpGet("insights")]
        public async Task<ActionResult<PerformanceInsights>> GetPerformanceInsights()
        {
            try
            {
                _logger.LogInformation("📈 API: Getting performance insights...");
                var insights = await _productService.GetPerformanceInsightsAsync();
                
                return Ok(new { 
                    success = true, 
                    data = insights,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error getting performance insights");
                return StatusCode(500, new { 
                    success = false, 
                    error = "Failed to get performance insights",
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// Get optimization recommendations by category
        /// </summary>
        [HttpGet("recommendations/{category}")]
        public async Task<ActionResult<List<OptimizationRecommendation>>> GetRecommendationsByCategory(string category)
        {
            try
            {
                if (!Enum.TryParse<OptimizationCategory>(category, true, out var categoryEnum))
                {
                    return BadRequest(new { 
                        success = false, 
                        error = $"Invalid category: {category}" 
                    });
                }

                _logger.LogInformation("📋 API: Getting recommendations for category: {Category}", category);
                var recommendations = await _productService.GetRecommendationsByCategoryAsync(categoryEnum);
                
                return Ok(new { 
                    success = true, 
                    data = recommendations,
                    category = category,
                    count = recommendations.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error getting recommendations for category: {Category}", category);
                return StatusCode(500, new { 
                    success = false, 
                    error = $"Failed to get recommendations for category: {category}",
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// Apply a specific optimization recommendation
        /// </summary>
        [HttpPost("optimize/{recommendationId}")]
        public async Task<ActionResult<OptimizationResult>> ApplyOptimization(string recommendationId)
        {
            try
            {
                _logger.LogInformation("⚙️ API: Applying optimization: {RecommendationId}", recommendationId);
                var result = await _productService.ApplyOptimizationAsync(recommendationId);
                
                if (result.Success)
                {
                    _logger.LogInformation("✅ API: Optimization applied successfully: {RecommendationId}", recommendationId);
                    return Ok(new { 
                        success = true, 
                        data = result 
                    });
                }
                else
                {
                    _logger.LogWarning("⚠️ API: Optimization failed: {RecommendationId} - {Error}", 
                        recommendationId, result.ErrorMessage);
                    return BadRequest(new { 
                        success = false, 
                        error = result.ErrorMessage,
                        data = result 
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error applying optimization: {RecommendationId}", recommendationId);
                return StatusCode(500, new { 
                    success = false, 
                    error = $"Failed to apply optimization: {recommendationId}",
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// Auto-apply safe optimizations
        /// </summary>
        [HttpPost("auto-optimize")]
        public async Task<ActionResult<List<OptimizationResult>>> AutoOptimize()
        {
            try
            {
                _logger.LogInformation("🚀 API: Starting auto-optimization...");
                var results = await _productService.AutoOptimizeAsync();
                
                var successCount = results.Count(r => r.Success);
                _logger.LogInformation("✅ API: Auto-optimization completed: {SuccessCount}/{TotalCount}", 
                    successCount, results.Count);
                
                return Ok(new { 
                    success = true, 
                    data = results,
                    summary = new
                    {
                        total = results.Count,
                        successful = successCount,
                        failed = results.Count - successCount
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error during auto-optimization");
                return StatusCode(500, new { 
                    success = false, 
                    error = "Failed to perform auto-optimization",
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// Trigger a new comprehensive analysis
        /// </summary>
        [HttpPost("analyze")]
        public async Task<ActionResult<SystemAnalysisResult>> TriggerAnalysis()
        {
            try
            {
                _logger.LogInformation("🔍 API: Triggering new comprehensive analysis...");
                var analysis = await _aiOptimizationEngine.PerformComprehensiveAnalysisAsync();
                
                _logger.LogInformation("✅ API: New analysis completed - Health Score: {Score:F1}", 
                    analysis.HealthScore.OverallScore);
                
                return Ok(new { 
                    success = true, 
                    data = analysis,
                    message = "New analysis completed successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error triggering analysis");
                return StatusCode(500, new { 
                    success = false, 
                    error = "Failed to trigger analysis",
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// Get system health score summary
        /// </summary>
        [HttpGet("health")]
        public async Task<ActionResult<object>> GetSystemHealth()
        {
            try
            {
                var insights = await _productService.GetPerformanceInsightsAsync();
                var healthScore = insights.SystemHealthScore;
                
                return Ok(new { 
                    success = true, 
                    data = new
                    {
                        overallScore = healthScore.OverallScore,
                        grade = healthScore.HealthGrade,
                        components = new
                        {
                            cpu = healthScore.CpuHealth,
                            memory = healthScore.MemoryHealth,
                            storage = healthScore.StorageHealth,
                            thermal = healthScore.ThermalHealth,
                            power = healthScore.PowerEfficiencyScore,
                            stability = healthScore.StabilityScore
                        },
                        criticalIssues = insights.CriticalIssues.Count,
                        recommendations = insights.TopRecommendations.Count,
                        lastAnalysis = insights.LastAnalysisTime
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error getting system health");
                return StatusCode(500, new { 
                    success = false, 
                    error = "Failed to get system health",
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// Get AI summary of system state (frontend compatibility)
        /// </summary>
        [HttpPost("ai-summary")]
        public async Task<ActionResult<string>> GetAISummaryPost([FromBody] object? systemData = null)
        {
            try
            {
                var insights = await _productService.GetPerformanceInsightsAsync();
                
                return Ok(new { 
                    success = true, 
                    data = new
                    {
                        summary = insights.AISummary,
                        healthGrade = insights.SystemHealthScore.HealthGrade,
                        lastAnalysis = insights.LastAnalysisTime
                    },
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error getting AI summary");
                return StatusCode(500, new { 
                    success = false, 
                    error = "Failed to get AI summary",
                    details = ex.Message,
                    timestamp = DateTime.UtcNow
                });
            }
        }

        /// <summary>
        /// Get all optimization recommendations
        /// </summary>
        [HttpGet("recommendations")]
        public async Task<ActionResult<List<OptimizationRecommendation>>> GetAllRecommendations()
        {
            try
            {
                _logger.LogInformation("📋 API: Getting all recommendations...");
                var insights = await _productService.GetPerformanceInsightsAsync();
                var allRecommendations = insights.TopRecommendations;
                
                return Ok(new { 
                    success = true, 
                    data = allRecommendations,
                    count = allRecommendations.Count,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error getting all recommendations");
                return StatusCode(500, new { 
                    success = false, 
                    error = "Failed to get recommendations",
                    details = ex.Message,
                    timestamp = DateTime.UtcNow
                });
            }
        }

        /// <summary>
        /// Trigger new analysis (frontend compatibility)
        /// </summary>
        [HttpPost("analysis/trigger")]
        public async Task<ActionResult<object>> TriggerNewAnalysis()
        {
            try
            {
                _logger.LogInformation("🔍 API: Triggering new analysis via /analysis/trigger...");
                var analysis = await _aiOptimizationEngine.PerformComprehensiveAnalysisAsync();
                
                return Ok(new { 
                    success = true, 
                    data = new { message = "Analysis triggered successfully" },
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error triggering new analysis");
                return StatusCode(500, new { 
                    success = false, 
                    error = "Failed to trigger analysis",
                    details = ex.Message,
                    timestamp = DateTime.UtcNow
                });
            }
        }

        /// <summary>
        /// AI Chat functionality - Send message to AI assistant
        /// </summary>
        [HttpPost("chat")]
        public async Task<ActionResult<object>> ChatWithAI([FromBody] ChatRequest request)
        {
            try
            {
                _logger.LogInformation("💬 API: Processing chat message...");
                
                // Get current system insights for context
                var insights = await _productService.GetPerformanceInsightsAsync();
                
                // Generate AI response (simplified for now)
                var response = await GenerateAIResponse(request.Message, insights);
                
                return Ok(new { 
                    success = true, 
                    data = new
                    {
                        message = response,
                        timestamp = DateTime.UtcNow,
                        type = "ai_response"
                    },
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Error processing chat message");
                return StatusCode(500, new { 
                    success = false, 
                    error = "Failed to process chat message",
                    details = ex.Message,
                    timestamp = DateTime.UtcNow
                });
            }
        }

        private async Task<string> GenerateAIResponse(string userMessage, PerformanceInsights insights)
        {
            // For now, provide intelligent responses based on system state
            var lowerMessage = userMessage.ToLower();
            
            if (lowerMessage.Contains("performance") || lowerMessage.Contains("speed"))
            {
                return $"Your system currently has a health score of {insights.SystemHealthScore.OverallScore:F1}/100 ({insights.SystemHealthScore.HealthGrade}). " +
                       $"I have {insights.TopRecommendations.Count} optimization recommendations that could improve performance. " +
                       "Would you like me to show you the most impactful ones?";
            }
            
            if (lowerMessage.Contains("optimize") || lowerMessage.Contains("improve"))
            {
                var criticalCount = insights.CriticalIssues.Count;
                if (criticalCount > 0)
                {
                    return $"I've detected {criticalCount} critical issues that need attention. " +
                           "I can automatically apply safe optimizations to improve your system performance. " +
                           "Would you like me to proceed with auto-optimization?";
                }
                else
                {
                    return "Your system is running well! I have some advanced optimization suggestions that could provide additional performance gains. " +
                           "These are more specialized tweaks for power users.";
                }
            }
            
            if (lowerMessage.Contains("temperature") || lowerMessage.Contains("heat") || lowerMessage.Contains("thermal"))
            {
                return $"Your thermal health score is {insights.SystemHealthScore.ThermalHealth:F1}/100. " +
                       "I can provide thermal optimization recommendations to keep your system running cool and stable.";
            }
            
            if (lowerMessage.Contains("memory") || lowerMessage.Contains("ram"))
            {
                return $"Memory health is at {insights.SystemHealthScore.MemoryHealth:F1}/100. " +
                       "I can analyze your memory usage patterns and suggest optimizations for better RAM efficiency.";
            }
            
            // Default intelligent response
            return $"I'm your AI optimization assistant! Your system health is {insights.SystemHealthScore.HealthGrade} " +
                   $"({insights.SystemHealthScore.OverallScore:F1}/100). I can help with performance optimization, " +
                   "system analysis, troubleshooting, and maintenance recommendations. What would you like to know?";
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        [HttpGet("healthcheck")]
        public ActionResult HealthCheck()
        {
            try
            {
                var isHealthy = _productService.IsHealthy();
                
                if (isHealthy)
                {
                    return Ok(new { 
                        success = true, 
                        status = "healthy",
                        timestamp = DateTime.UtcNow,
                        service = "Nova AI Tuner"
                    });
                }
                else
                {
                    return StatusCode(503, new { 
                        success = false, 
                        status = "unhealthy",
                        timestamp = DateTime.UtcNow,
                        service = "Nova AI Tuner"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ API: Health check failed");
                return StatusCode(500, new { 
                    success = false, 
                    status = "error",
                    error = ex.Message,
                    timestamp = DateTime.UtcNow,
                    service = "Nova AI Tuner"
                });
            }
        }
    }

    /// <summary>
    /// Chat request model
    /// </summary>
    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? SessionId { get; set; }
        public object? Context { get; set; }
    }
} 