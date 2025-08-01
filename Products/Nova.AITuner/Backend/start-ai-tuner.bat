@echo off
echo ========================================
echo      NOVA AI TUNER - BACKEND SERVER
echo ========================================
echo.

REM Check if .NET 8 is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ❌ .NET 8.0 SDK is required but not found!
    echo Please install .NET 8.0 SDK from: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo 🔍 Checking .NET version...
dotnet --version

echo.
echo 🔧 Building Nova AI Tuner Backend...
dotnet build Nova.AITuner.csproj
if errorlevel 1 (
    echo ❌ Build failed! Please check the errors above.
    pause
    exit /b 1
)

echo.
echo ✅ Build successful!
echo.
echo 🚀 Starting Nova AI Tuner Backend...
echo.
echo 🤖 Local AI Features:
echo    • CPU-only LLM (Llama 3.2 3B) - No GPU required
echo    • Complete privacy - No data sent to cloud
echo    • Real-time system analysis
echo    • Intelligent optimization recommendations
echo.
echo 🌐 API will be available at: http://localhost:5003
echo 📚 Documentation at: http://localhost:5003/api/docs
echo.
echo ⚠️  FIRST RUN: Download LLM model from instructions in console
echo.

REM Run the application
dotnet run --project Nova.AITuner.csproj

echo.
echo 🛑 Nova AI Tuner Backend stopped.
pause 