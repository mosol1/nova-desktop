using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Nova.Core;
using Nova.Shared;
using Nova.AITuner.Services;

namespace Nova.AITuner
{
    /// <summary>
    /// Main program for Nova AI Tuner backend
    /// Provides AI-powered PC optimization and performance tuning with REST API
    /// </summary>
    internal class Program
    {
        static async Task<int> Main(string[] args)
        {
            try
            {
                // Initialize logging
                Logger.Initialize("NovaAITuner", NovaLogLevel.Info);
                Logger.Info("🚀 Starting Nova AI Tuner Backend...");

                // Create web application builder
                var builder = WebApplication.CreateBuilder(args);

                // Configure services
                builder.Services.AddControllers();

                // Add CORS for frontend
                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("AllowFrontend", policy =>
                    {
                        policy.WithOrigins(
                            "http://localhost:1420",
                            "http://localhost:5173",
                            "http://localhost:9002",
                            "http://localhost:9003",
                            "tauri://localhost",
                            "https://tauri.localhost"
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                    });
                });

                // Register Nova Core services (using singleton instance)
                builder.Services.AddSingleton<NovaCore>(provider => NovaCore.Instance);
                
                // Register AI Tuner services
                builder.Services.AddSingleton<LocalLLMService>();
                builder.Services.AddSingleton<SystemAnalysisService>();
                builder.Services.AddSingleton<OptimizationExecutor>();
                builder.Services.AddSingleton<AIOptimizationEngine>();
                builder.Services.AddSingleton<ProductService>();
                builder.Services.AddSingleton<ProductWorker>();
                
                // Register HTTP client for system monitoring API calls
                builder.Services.AddHttpClient();

                // Configure logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();
                builder.Logging.SetMinimumLevel(LogLevel.Information);

                // Build the application
                var app = builder.Build();

                // Configure middleware pipeline

                app.UseCors("AllowFrontend");
                app.UseRouting();
                app.UseAuthorization();
                app.MapControllers();
                
                Logger.Info("🤖 Nova AI Tuner Backend initialized");
                Logger.Info("🔗 Integration with Nova System Monitor: http://localhost:5002");
                Logger.Info("🌐 API Server: http://localhost:5003");
                Logger.Info("🧠 Local LLM: Llama 3.2 3B (CPU-only, completely private)");
                Logger.Info("⚡ Features: AI Analysis, Smart Optimizations, Performance Predictions");

                // Start the AI Tuner service
                var productService = app.Services.GetRequiredService<ProductService>();
                await productService.StartAsync();

                // Configure the web server
                app.Urls.Add("http://localhost:5003");
                
                Logger.Info("✅ Nova AI Tuner Backend is running. Press Ctrl+C to stop.");
                Logger.Info("🚀 Available endpoints:");
                Logger.Info("   GET  /api/aituner/status        - Service status");
                Logger.Info("   GET  /api/aituner/analysis      - AI system analysis");
                Logger.Info("   GET  /api/aituner/insights      - Performance insights");
                Logger.Info("   GET  /api/aituner/health        - System health score");
                Logger.Info("   POST /api/aituner/auto-optimize - Auto-apply safe optimizations");
                
                // Handle graceful shutdown
                var cancellationTokenSource = new CancellationTokenSource();
                Console.CancelKeyPress += async (_, e) =>
                {
                    e.Cancel = true;
                    Logger.Info("🛑 Shutdown requested...");
                    await productService.StopAsync();
                    cancellationTokenSource.Cancel();
                };

                try
                {
                    await app.RunAsync(cancellationTokenSource.Token);
                }
                catch (OperationCanceledException)
                {
                    // Expected during shutdown
                }

                Logger.Info("✅ Nova AI Tuner Backend stopped gracefully");

                return 0;
            }
            catch (Exception ex)
            {
                Logger.Error($"❌ Fatal error in Nova AI Tuner Backend: {ex.Message}");
                Logger.Error($"Stack trace: {ex.StackTrace}");
                return 1;
            }
        }
    }
} 