@echo off
echo ========================================
echo   NOVA AI TUNER - COMPLETE SYSTEM TEST
echo ========================================
echo.

echo 🚀 Testing the complete Nova AI Tuner system...
echo.

REM Check if backend is running
echo 🔍 Checking if backend is running...
powershell -Command "try { (Invoke-WebRequest -Uri 'http://localhost:5003/api/aituner/status' -UseBasicParsing).StatusCode } catch { 'Backend not running' }"

echo.
echo 💡 To test the complete system:
echo.
echo 1️⃣  START BACKEND (Terminal 1):
echo    cd Backend
echo    dotnet run
echo.
echo 2️⃣  START FRONTEND (Terminal 2):
echo    cd Frontend/nova-ai-tuner
echo    npm run dev
echo.
echo 3️⃣  OPEN IN BROWSER:
echo    http://localhost:5173
echo.
echo 🎯 What you'll see:
echo    ✨ Futuristic cyberpunk interface
echo    🔮 Pure black background with purple neon accents
echo    🌟 Glassmorphism effects and smooth animations
echo    🤖 AI system status and recommendations
echo    📊 Real-time system health monitoring
echo    ⚡ Interactive optimization controls
echo.
echo 🔥 Features demonstrated:
echo    • Animated particle background
echo    • Glowing neon elements and borders
echo    • System health circular gauges
echo    • AI recommendation cards
echo    • Smooth hover and transition effects
echo    • Responsive glassmorphism panels
echo    • Cyberpunk-themed navigation
echo.

pause 