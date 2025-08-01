@echo off
title Nova Cleaner Protocol Handler

REM Nova Cleaner Protocol Handler
REM Handles nova-cleaner:// protocol URLs

echo Nova Cleaner Protocol Handler
echo Arguments: %*

REM Parse protocol URL
set "PROTOCOL_URL=%1"
echo Protocol URL: %PROTOCOL_URL%

REM Remove quotes and protocol prefix
set "PROTOCOL_URL=%PROTOCOL_URL:"=%"
set "PROTOCOL_URL=%PROTOCOL_URL:nova-cleaner://=%"

echo Parsed URL: %PROTOCOL_URL%

REM Create log directory
if not exist "%APPDATA%\Nova" mkdir "%APPDATA%\Nova"

REM Log the protocol call
echo [%date% %time%] Protocol called: %PROTOCOL_URL% >> "%APPDATA%\Nova\protocol-log.txt"

REM Try to send to running Nova Cleaner backend
curl -X POST "https://localhost:7021/api/notification/protocol" ^
  -H "Content-Type: application/json" ^
  -d "{\"protocol\":\"nova-cleaner\",\"action\":\"%PROTOCOL_URL%\",\"parameters\":{}}" ^
  2>nul

if %errorlevel% equ 0 (
    echo Successfully sent to Nova Cleaner backend
) else (
    echo Nova Cleaner backend not running, attempting to start...
    
    REM Try to start Nova Cleaner (adjust path as needed)
    start "" "%~dp0start-cleaner-backend.bat"
    timeout /t 3 /nobreak >nul
    
    REM Try to start frontend
    cd /d "%~dp0frontend\nova-cleaner"
    start "" "npm run tauri dev"
)

echo Protocol handling completed.
pause 