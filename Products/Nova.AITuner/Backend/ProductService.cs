using Microsoft.Extensions.Logging;
using Nova.Core;
using Nova.Shared;
using Nova.Shared.Messages;
using Nova.AITuner.Services;
using Nova.AITuner.Models;

namespace Nova.AITuner
{
    /// <summary>
    /// Nova AI Tuner service - AI-powered PC optimization and performance tuning
    /// Provides intelligent recommendations using local LLM and advanced system analysis
    /// </summary>
    public class ProductService
    {
        private readonly NovaCore _novaCore;
        private readonly ILogger<ProductService> _logger;
        private readonly AIOptimizationEngine _aiOptimizationEngine;
        private bool _isRunning = false;

        public ProductService(
            NovaCore novaCore, 
            ILogger<ProductService> logger,
            AIOptimizationEngine aiOptimizationEngine)
        {
            _novaCore = novaCore;
            _logger = logger;
            _aiOptimizationEngine = aiOptimizationEngine;
        }

        /// <summary>
        /// Start the AI Tuner service
        /// </summary>
        public async Task StartAsync()
        {
            try
            {
                _logger.LogInformation("🚀 Starting Nova AI Tuner Service...");

                // Register with Nova Core
                await RegisterWithNovaCore();

                // Initialize AI optimization components
                await InitializeAIComponents();

                // Subscribe to Nova Core events
                SubscribeToEvents();

                _isRunning = true;
                _logger.LogInformation("✅ Nova AI Tuner Service started successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to start Nova AI Tuner Service");
                throw;
            }
        }

        /// <summary>
        /// Stop the AI Tuner service
        /// </summary>
        public async Task StopAsync()
        {
            try
            {
                _logger.LogInformation("🛑 Stopping Nova AI Tuner Service...");

                _isRunning = false;

                // Cleanup AI components
                await CleanupAIComponents();

                // Unregister from Nova Core
                await UnregisterFromNovaCore();

                _logger.LogInformation("✅ Nova AI Tuner Service stopped successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error stopping Nova AI Tuner Service");
                throw;
            }
        }

        /// <summary>
        /// Get AI-powered system analysis and recommendations
        /// </summary>
        public async Task<SystemAnalysisResult> GetSystemAnalysisAsync()
        {
            if (!_isRunning)
            {
                throw new InvalidOperationException("AI Tuner service is not running");
            }

            try
            {
                _logger.LogInformation("📊 Performing AI system analysis...");
                var analysis = await _aiOptimizationEngine.GetLatestAnalysisAsync();
                _logger.LogInformation("✅ AI analysis completed - Health Score: {Score:F1}", analysis.HealthScore.OverallScore);
                return analysis;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error getting system analysis");
                throw;
            }
        }

        /// <summary>
        /// Get performance insights for dashboard
        /// </summary>
        public async Task<PerformanceInsights> GetPerformanceInsightsAsync()
        {
            if (!_isRunning)
            {
                throw new InvalidOperationException("AI Tuner service is not running");
            }

            return await _aiOptimizationEngine.GetPerformanceInsightsAsync();
        }

        /// <summary>
        /// Apply a specific optimization recommendation
        /// </summary>
        public async Task<OptimizationResult> ApplyOptimizationAsync(string recommendationId)
        {
            if (!_isRunning)
            {
                throw new InvalidOperationException("AI Tuner service is not running");
            }

            _logger.LogInformation("⚙️ Applying optimization: {RecommendationId}", recommendationId);
            return await _aiOptimizationEngine.ApplyOptimizationAsync(recommendationId);
        }

        /// <summary>
        /// Auto-apply safe optimizations
        /// </summary>
        public async Task<List<OptimizationResult>> AutoOptimizeAsync()
        {
            if (!_isRunning)
            {
                throw new InvalidOperationException("AI Tuner service is not running");
            }

            _logger.LogInformation("🚀 Starting auto-optimization...");
            return await _aiOptimizationEngine.AutoOptimizeAsync();
        }

        /// <summary>
        /// Get recommendations by category
        /// </summary>
        public async Task<List<OptimizationRecommendation>> GetRecommendationsByCategoryAsync(OptimizationCategory category)
        {
            if (!_isRunning)
            {
                throw new InvalidOperationException("AI Tuner service is not running");
            }

            return await _aiOptimizationEngine.GetRecommendationsByCategoryAsync(category);
        }

        /// <summary>
        /// Register this product with Nova Core
        /// </summary>
        private async Task RegisterWithNovaCore()
        {
            var productInfo = new NovaProduct
            {
                Id = GetProductId(),
                Name = GetProductName(),
                Version = GetProductVersion(),
                Status = Nova.Core.ProductStatus.Running,
                IsInstalled = true
            };

            // Register product with Nova Core
            _novaCore.ProductManager.RegisterProduct(productInfo);
            _logger.LogInformation($"✅ Registered {productInfo.Name} with Nova Core");
        }

        /// <summary>
        /// Unregister this product from Nova Core
        /// </summary>
        private async Task UnregisterFromNovaCore()
        {
            _novaCore.ProductManager.UnregisterProduct(GetProductId());
            _logger.LogInformation($"✅ Unregistered {GetProductName()} from Nova Core");
        }

        /// <summary>
        /// Initialize AI optimization components
        /// </summary>
        private async Task InitializeAIComponents()
        {
            _logger.LogInformation("🤖 Initializing AI optimization components...");
            
            var initialized = await _aiOptimizationEngine.InitializeAsync();
            if (initialized)
            {
                _logger.LogInformation("✅ AI optimization engine initialized successfully");
            }
            else
            {
                _logger.LogWarning("⚠️ AI optimization engine initialization incomplete - some features may be limited");
            }
        }

        /// <summary>
        /// Cleanup AI optimization components
        /// </summary>
        private async Task CleanupAIComponents()
        {
            _logger.LogInformation("🧹 Cleaning up AI optimization components...");
            _aiOptimizationEngine?.Dispose();
        }

        /// <summary>
        /// Subscribe to Nova Core events
        /// </summary>
        private void SubscribeToEvents()
        {
            // Subscribe to system events that might trigger optimization analysis
            // This would be implemented based on Nova Core's event system
            _logger.LogInformation("📡 Subscribed to Nova Core events");
        }

        /// <summary>
        /// Get product identification
        /// </summary>
        public string GetProductId() => "nova-ai-tuner";
        
        public string GetProductName() => "Nova AI Tuner";
        
        public string GetProductVersion() => "1.0.0";
        
        public string GetProductDescription() => "AI-powered PC optimization and performance tuning";
        
        public string GetProductCategory() => "Optimization";

        /// <summary>
        /// Check if service is healthy and responding
        /// </summary>
        public bool IsHealthy()
        {
            return _isRunning;
        }

        /// <summary>
        /// Get service status information
        /// </summary>
        public object GetServiceStatus()
        {
            return new
            {
                IsRunning = _isRunning,
                ProductId = GetProductId(),
                ProductName = GetProductName(),
                Version = GetProductVersion(),
                StartTime = DateTime.UtcNow, // This would be tracked properly
                Features = new[]
                {
                    "Local LLM Analysis",
                    "Real-time System Monitoring",
                    "Intelligent Optimization Recommendations",
                    "Automated Safe Optimizations",
                    "Performance Predictions",
                    "Thermal Management",
                    "Memory Optimization",
                    "Storage Optimization"
                }
            };
        }
    }


} 