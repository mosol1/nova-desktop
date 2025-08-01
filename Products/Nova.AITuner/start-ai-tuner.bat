@echo off
echo.
echo ============================================
echo    🚀 Nova AI Tuner - Development Setup
echo ============================================
echo.

echo 📁 Starting Nova AI Tuner Backend...
echo.
start "Nova AI Tuner Backend" cmd /k "cd /d "%~dp0Backend" && dotnet run"

echo ⏳ Waiting for backend to initialize...
timeout /t 5 /nobreak >nul

echo.
echo 🎨 Starting Nova AI Tuner Frontend...
echo.
start "Nova AI Tuner Frontend" cmd /k "cd /d "%~dp0Frontend\nova-ai-tuner" && npm run dev"

echo.
echo ✅ Nova AI Tuner is starting up!
echo.
echo 📖 Access Points:
echo    • Frontend: http://localhost:9003
echo    • Backend API: http://localhost:5003
echo.
echo 💡 Tips:
echo    • First run will download the AI model (~2GB)
echo    • If model is corrupted, it will auto-delete and re-download
echo    • Both windows will remain open for easy monitoring
echo.
echo Press any key to exit this window...
pause >nul 