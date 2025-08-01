using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using Microsoft.Extensions.Logging;
using LLama.Common;
using LLama;
using Nova.AITuner.Models;

namespace Nova.AITuner.Services
{
    /// <summary>
    /// Local LLM service using LlamaSharp for PC optimization recommendations
    /// Runs Llama 3.2 3B completely locally - no cloud, no costs, complete privacy
    /// </summary>
    public class LocalLLMService : IDisposable
    {
        private readonly ILogger<LocalLLMService> _logger;
        private LLamaWeights? _model;
        private LLamaContext? _context;
        private InteractiveExecutor? _executor;
        private bool _isInitialized = false;
        private readonly string _modelPath;
        private readonly ModelParams _modelParams;

        public LocalLLMService(ILogger<LocalLLMService> logger)
        {
            _logger = logger;
            
            // Model will be downloaded to this path
            _modelPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                "Nova", "AITuner", "Models", "llama-3.2-3b-instruct-q4_k_m.gguf");
            
            // Configure model parameters for optimal CPU performance
            _modelParams = new ModelParams(_modelPath)
            {
                ContextSize = 4096u, // 4K context window
                Threads = (uint?)Math.Max(1, Environment.ProcessorCount / 2), // Use half the CPU cores
                BatchSize = 512,
                GpuLayerCount = 0, // Force CPU-only
                UseMemorymap = true,
                UseMemoryLock = false,
                Seed = 1337
            };
        }

        /// <summary>
        /// Initialize the local LLM model
        /// </summary>
        public async Task<bool> InitializeAsync()
        {
            try
            {
                _logger.LogInformation("🤖 Initializing Local LLM for PC Optimization...");

                // Ensure model directory exists
                var modelDir = Path.GetDirectoryName(_modelPath);
                if (!Directory.Exists(modelDir))
                {
                    Directory.CreateDirectory(modelDir!);
                }

                // Check if model exists, if not, provide download instructions
                if (!File.Exists(_modelPath))
                {
                    _logger.LogWarning("⚠️ LLM Model not found at: {ModelPath}", _modelPath);
                    await DownloadModelAsync();
                    return false; // Return false for now, user needs to download model
                }

                // Load the model
                _logger.LogInformation("📥 Loading LLM model...");
                try
                {
                    _model = LLamaWeights.LoadFromFile(_modelParams);
                }
                catch (Exception ex) when (ex.Message.Contains("wrong number of tensors") || ex.Message.Contains("failed to load model"))
                {
                    _logger.LogWarning("⚠️ Model file appears to be corrupted: {Error}", ex.Message);
                    _logger.LogInformation("🗑️ Deleting corrupted model file...");
                    
                    try
                    {
                        File.Delete(_modelPath);
                        _logger.LogInformation("✅ Corrupted model file deleted successfully");
                    }
                    catch (Exception deleteEx)
                    {
                        _logger.LogError(deleteEx, "❌ Failed to delete corrupted model file");
                    }
                    
                    _logger.LogInformation("📥 Attempting to re-download model...");
                    await DownloadModelAsync();
                    return false; // User will need to restart service after download
                }
                
                // Create context
                _context = _model.CreateContext(_modelParams);
                
                // Create executor for interactive sessions
                _executor = new InteractiveExecutor(_context);
                
                _isInitialized = true;
                _logger.LogInformation("✅ Local LLM initialized successfully!");
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to initialize Local LLM");
                return false;
            }
        }

        /// <summary>
        /// Generate AI-powered optimization recommendations based on system analysis
        /// </summary>
        public async Task<List<OptimizationRecommendation>> GenerateOptimizationRecommendationsAsync(
            object systemData, 
            List<PerformanceBottleneck> bottlenecks)
        {
            if (!_isInitialized || _executor == null)
            {
                _logger.LogWarning("⚠️ LLM not initialized, using fallback recommendations");
                return GetFallbackRecommendations(bottlenecks);
            }

            try
            {
                _logger.LogInformation("🧠 Generating AI optimization recommendations...");

                var prompt = BuildOptimizationPrompt(systemData, bottlenecks);
                var response = await GenerateLLMResponseAsync(prompt);
                var recommendations = ParseRecommendationsFromResponse(response);

                _logger.LogInformation("✅ Generated {Count} AI recommendations", recommendations.Count);
                return recommendations;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error generating LLM recommendations, using fallback");
                return GetFallbackRecommendations(bottlenecks);
            }
        }

        /// <summary>
        /// Generate system analysis summary using AI
        /// </summary>
        public async Task<string> GenerateSystemAnalysisSummaryAsync(object systemData)
        {
            if (!_isInitialized || _executor == null)
            {
                return "Local AI analysis unavailable. System data collected but analysis requires LLM model.";
            }

            try
            {
                var prompt = BuildAnalysisPrompt(systemData);
                var summary = await GenerateLLMResponseAsync(prompt);
                return CleanupResponse(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating analysis summary");
                return "Error generating AI analysis summary.";
            }
        }

        /// <summary>
        /// Build optimization prompt for the LLM
        /// </summary>
        private string BuildOptimizationPrompt(object systemData, List<PerformanceBottleneck> bottlenecks)
        {
            var systemJson = JsonSerializer.Serialize(systemData, new JsonSerializerOptions { WriteIndented = true });
            var bottlenecksJson = JsonSerializer.Serialize(bottlenecks, new JsonSerializerOptions { WriteIndented = true });

            return $@"You are an expert PC optimization specialist. Analyze this system data and provide specific, actionable optimization recommendations.

SYSTEM DATA:
{systemJson}

DETECTED BOTTLENECKS:
{bottlenecksJson}

Please provide 3-5 optimization recommendations in this exact JSON format:
{{
  ""recommendations"": [
    {{
      ""title"": ""Clear, specific recommendation title"",
      ""description"": ""Brief description of what this optimization does"",
      ""explanation"": ""Detailed explanation of why this helps performance"",
      ""type"": ""PerformanceOptimization"",
      ""category"": ""CPU"",
      ""risk"": ""Low"",
      ""expectedImprovement"": 15.5,
      ""confidence"": 0.85,
      ""canAutoApply"": true,
      ""steps"": [
        {{
          ""order"": 1,
          ""title"": ""Step title"",
          ""description"": ""What to do"",
          ""powershellCommand"": ""Get-Process | Sort-Object CPU"",
          ""requiresRestart"": false,
          ""requiresAdminRights"": false
        }}
      ],
      ""tags"": [""performance"", ""cpu""]
    }}
  ]
}}

Focus on:
1. Real performance improvements, not placebo effects
2. Safe optimizations with minimal risk
3. Specific to the detected issues
4. Include PowerShell commands where possible
5. Estimate realistic performance gains

JSON Response:";
        }

        /// <summary>
        /// Build analysis prompt for system summary
        /// </summary>
        private string BuildAnalysisPrompt(object systemData)
        {
            var systemJson = JsonSerializer.Serialize(systemData, new JsonSerializerOptions { WriteIndented = true });
            
            return $@"You are a PC performance expert. Analyze this system data and provide a comprehensive but concise summary.

SYSTEM DATA:
{systemJson}

Provide a summary covering:
1. Overall system health (1-2 sentences)
2. Key performance insights (2-3 bullet points)
3. Main areas for improvement (1-2 sentences)
4. Overall assessment (1 sentence)

Keep it under 200 words and focus on actionable insights. Be specific about numbers and components.

Summary:";
        }

        /// <summary>
        /// Generate response from LLM
        /// </summary>
        private async Task<string> GenerateLLMResponseAsync(string prompt)
        {
            if (_executor == null) return "";

            var response = "";
            var inferParams = new InferenceParams()
            {
                Temperature = 0.3f, // Lower temperature for more focused responses
                AntiPrompts = new List<string> { "Human:", "Assistant:", "###" },
                MaxTokens = 2048
            };

            await foreach (var token in _executor.InferAsync(prompt, inferParams))
            {
                response += token;
            }

            return response.Trim();
        }

        /// <summary>
        /// Parse optimization recommendations from LLM response
        /// </summary>
        private List<OptimizationRecommendation> ParseRecommendationsFromResponse(string response)
        {
            try
            {
                // Try to extract JSON from the response
                var jsonStart = response.IndexOf("{");
                var jsonEnd = response.LastIndexOf("}") + 1;
                
                if (jsonStart >= 0 && jsonEnd > jsonStart)
                {
                    var jsonResponse = response.Substring(jsonStart, jsonEnd - jsonStart);
                    var result = JsonSerializer.Deserialize<RecommendationResponse>(jsonResponse, new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    });
                    
                    return result?.Recommendations ?? new List<OptimizationRecommendation>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Failed to parse LLM JSON response: {Error}", ex.Message);
            }

            // Fallback: parse text-based response
            return ParseTextBasedRecommendations(response);
        }

        /// <summary>
        /// Parse text-based recommendations if JSON parsing fails
        /// </summary>
        private List<OptimizationRecommendation> ParseTextBasedRecommendations(string response)
        {
            var recommendations = new List<OptimizationRecommendation>();
            
            // Simple text parsing for basic recommendations
            var lines = response.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            OptimizationRecommendation? current = null;
            
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("- ") || trimmed.StartsWith("* "))
                {
                    if (current != null)
                    {
                        recommendations.Add(current);
                    }
                    
                    current = new OptimizationRecommendation
                    {
                        Title = trimmed.Substring(2),
                        Description = trimmed.Substring(2),
                        Type = RecommendationType.PerformanceOptimization,
                        Category = OptimizationCategory.System,
                        Risk = RiskLevel.Low,
                        ExpectedImprovementPercent = 10f,
                        ConfidenceScore = 0.7f,
                        CanAutoApply = false
                    };
                }
            }
            
            if (current != null)
            {
                recommendations.Add(current);
            }
            
            return recommendations;
        }

        /// <summary>
        /// Fallback recommendations when LLM is unavailable
        /// </summary>
        private List<OptimizationRecommendation> GetFallbackRecommendations(List<PerformanceBottleneck> bottlenecks)
        {
            var recommendations = new List<OptimizationRecommendation>();

            // Basic rule-based recommendations
            foreach (var bottleneck in bottlenecks)
            {
                switch (bottleneck.Type)
                {
                    case BottleneckType.CPU:
                        recommendations.Add(new OptimizationRecommendation
                        {
                            Title = "Optimize CPU Power Plan",
                            Description = "Set power plan to High Performance for better CPU performance",
                            Type = RecommendationType.PerformanceOptimization,
                            Category = OptimizationCategory.CPU,
                            Risk = RiskLevel.Low,
                            ExpectedImprovementPercent = 8f,
                            ConfidenceScore = 0.9f,
                            CanAutoApply = true,
                            Steps = new List<OptimizationStep>
                            {
                                new OptimizationStep
                                {
                                    Order = 1,
                                    Title = "Set High Performance Power Plan",
                                    Description = "Change power plan to maximize CPU performance",
                                    PowerShellCommand = "powercfg /setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c",
                                    RequiresAdminRights = true
                                }
                            }
                        });
                        break;

                    case BottleneckType.Memory:
                        recommendations.Add(new OptimizationRecommendation
                        {
                            Title = "Clear Memory Cache",
                            Description = "Free up memory by clearing system cache and unused processes",
                            Type = RecommendationType.MemoryManagement,
                            Category = OptimizationCategory.Memory,
                            Risk = RiskLevel.VeryLow,
                            ExpectedImprovementPercent = 12f,
                            ConfidenceScore = 0.8f,
                            CanAutoApply = true
                        });
                        break;
                }
            }

            return recommendations;
        }

        /// <summary>
        /// Provide instructions for downloading the model
        /// </summary>
        private async Task DownloadModelAsync()
        {
            _logger.LogInformation(@"
🚀 NOVA AI TUNER - LOCAL LLM SETUP

To use local AI recommendations, download the Llama 3.2 3B model:

1. Download from: https://huggingface.co/microsoft/Phi-3-mini-4k-instruct-gguf/resolve/main/Phi-3-mini-4k-instruct-q4.gguf
   OR: https://huggingface.co/bartowski/Llama-3.2-3B-Instruct-GGUF/resolve/main/Llama-3.2-3B-Instruct-Q4_K_M.gguf

2. Save to: {_modelPath}

3. Restart Nova AI Tuner

The model is ~2.4GB and runs completely locally - no internet required after download!
");
        }

        private string CleanupResponse(string response)
        {
            return response.Replace("Assistant:", "").Replace("Human:", "").Trim();
        }

        public void Dispose()
        {
            _context?.Dispose();
            _model?.Dispose();
        }
    }

    /// <summary>
    /// JSON response structure for LLM recommendations
    /// </summary>
    public class RecommendationResponse
    {
        public List<OptimizationRecommendation> Recommendations { get; set; } = new();
    }
} 