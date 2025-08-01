using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nova.Cleaner.Services;

#pragma warning disable CA1416 // Validate platform compatibility - This is a Windows-only application

namespace Nova.Cleaner
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.SetMinimumLevel(LogLevel.Information);

            // Add services to the container
            builder.Services.AddControllers();

            // Add Swagger services
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Register HTTP client
            builder.Services.AddHttpClient();

            // Register basic cleanup service
            builder.Services.AddSingleton<ICleanupService, CleanupService>();

            // Configure CORS for frontend
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:3000", "http://localhost:9003", "http://127.0.0.1:9003")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            // Configure JSON serialization
            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                options.SerializerOptions.WriteIndented = false;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Enable CORS
            app.UseCors("AllowFrontend");

            // Configure routing
            app.UseRouting();
            app.MapControllers();

            // Log startup information
            var logger = app.Services.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("🧹 Nova Cleaner Basic - Storage Cleanup Tool");
            logger.LogInformation("🔗 Frontend URL: http://localhost:3000");
            logger.LogInformation("🌐 API Server: http://localhost:5001");
            logger.LogInformation("📁 Features: Basic storage analysis and cleanup");

            app.Run("http://localhost:5001");
        }
    }
}
