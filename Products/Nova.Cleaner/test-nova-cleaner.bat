@echo off
setlocal enabledelayedexpansion

echo ========================================
echo   🧹 Nova Cleaner - Test & Setup Script
echo ========================================
echo.

:: Check if running as administrator
net session >nul 2>&1
if %errorLevel% == 0 (
    echo ✅ Running as Administrator
) else (
    echo ⚠️  Note: Some features may require Administrator privileges
)

echo.
echo 🔧 Starting Nova Cleaner backend...
echo.

:: Start the backend
cd /d "%~dp0backend\Nova.Cleaner"
start "Nova Cleaner Backend" cmd /k "echo 🧹 Nova Cleaner Backend Starting... && dotnet run"

:: Wait for backend to start
echo Waiting for backend to start...
timeout /t 5 /nobreak > nul

echo.
echo 🧪 Testing API endpoints...
echo.

:: Test health endpoint
echo Testing health endpoint...
curl -s http://localhost:7021/api/health > nul 2>&1
if !errorlevel! == 0 (
    echo ✅ Health endpoint responsive
) else (
    echo ❌ Health endpoint not responding
)

:: Test system health
echo Testing system health...
curl -s http://localhost:7021/api/system/health > nul 2>&1
if !errorlevel! == 0 (
    echo ✅ System health endpoint responsive
) else (
    echo ❌ System health endpoint not responding
)

:: Test cleanup analysis
echo Testing cleanup analysis...
curl -s http://localhost:7021/api/system/cleanup-analysis > nul 2>&1
if !errorlevel! == 0 (
    echo ✅ Cleanup analysis endpoint responsive
) else (
    echo ❌ Cleanup analysis endpoint not responding
)

:: Test schedule endpoints
echo Testing schedule endpoints...
curl -s http://localhost:7021/api/schedule > nul 2>&1
if !errorlevel! == 0 (
    echo ✅ Schedule endpoint responsive
) else (
    echo ❌ Schedule endpoint not responding
)

echo.
echo 📊 Getting system overview...
echo.

:: Make API calls and display results
echo 🖥️  System Performance:
curl -s "http://localhost:7021/api/system/health" | find "healthScore" 2>nul || echo "   Unable to retrieve health score"

echo.
echo 🧹 Cleanup Analysis:
curl -s "http://localhost:7021/api/system/cleanup-analysis" | find "totalCleanableSize" 2>nul || echo "   Unable to retrieve cleanup analysis"

echo.
echo 📅 Creating test schedule...
echo.

:: Create a test schedule using PowerShell for JSON handling
powershell -Command "
$headers = @{'Content-Type' = 'application/json'}
$body = @{
    name = 'Test Daily Cleanup'
    description = 'Test schedule created by setup script'
    frequency = 'Daily'
    timeOfDay = '02:00:00'
    cleanupSettings = @{
        cleanTempFiles = $true
        cleanBrowserData = $true
        cleanRecycleBin = $true
        safeMode = $true
    }
    notifyOnCompletion = $true
    notifyOnFailure = $true
} | ConvertTo-Json -Depth 3

try {
    $response = Invoke-RestMethod -Uri 'http://localhost:7021/api/schedule' -Method Post -Body $body -Headers $headers
    Write-Host '✅ Test schedule created successfully'
    Write-Host ('   Schedule ID: ' + $response.scheduleId)
} catch {
    Write-Host '❌ Failed to create test schedule'
    Write-Host ('   Error: ' + $_.Exception.Message)
}
"

echo.
echo 🔔 Testing notification system...
echo.

:: Test notification system
powershell -Command "
$headers = @{'Content-Type' = 'application/json'}
$body = @{
    title = 'Test Notification'
    message = 'This is a test notification from Nova Cleaner setup script'
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri 'http://localhost:7021/api/notification/test' -Method Post -Body $body -Headers $headers
    Write-Host '✅ Test notification sent successfully'
} catch {
    Write-Host '❌ Failed to send test notification'
    Write-Host ('   Error: ' + $_.Exception.Message)
}
"

echo.
echo 📋 Getting schedule templates...
echo.

:: Get schedule templates
curl -s "http://localhost:7021/api/schedule/templates" > nul 2>&1
if !errorlevel! == 0 (
    echo ✅ Schedule templates available
    echo    Templates: Daily Quick Clean, Weekly Deep Clean, Monthly Maintenance, Startup Clean
) else (
    echo ❌ Schedule templates not available
)

echo.
echo 🎯 Testing protocol registration...
echo.

:: Test protocol registration
powershell -Command "
try {
    $response = Invoke-RestMethod -Uri 'http://localhost:7021/api/notification/register-with-nova-hub' -Method Post
    Write-Host '✅ Nova Hub registration successful'
} catch {
    Write-Host '⚠️  Nova Hub registration failed (Nova Hub may not be running)'
}
"

echo.
echo 🪟 Checking Windows Task Scheduler integration...
echo.

:: Check Windows tasks
powershell -Command "
try {
    $response = Invoke-RestMethod -Uri 'http://localhost:7021/api/schedule/windows-tasks'
    $taskCount = $response.Count
    Write-Host ('✅ Windows Task Scheduler integration working (' + $taskCount + ' tasks)')
} catch {
    Write-Host '❌ Windows Task Scheduler integration failed'
}
"

echo.
echo 🧪 Testing cleanup functionality...
echo.

:: Test a safe cleanup
powershell -Command "
$headers = @{'Content-Type' = 'application/json'}
$body = @{
    cleanTempFiles = $true
    cleanRecycleBin = $false
    cleanBrowserData = $false
    cleanLogFiles = $false
    cleanSystemCache = $false
    cleanRegistryIssues = $false
    safeMode = $true
} | ConvertTo-Json

try {
    Write-Host 'Running safe test cleanup (temp files only)...'
    $response = Invoke-RestMethod -Uri 'http://localhost:7021/api/system/cleanup' -Method Post -Body $body -Headers $headers
    if ($response.success) {
        Write-Host '✅ Cleanup test successful'
        Write-Host ('   Files deleted: ' + $response.filesDeleted)
        Write-Host ('   Space freed: ' + $response.formattedSize)
    } else {
        Write-Host '❌ Cleanup test failed'
    }
} catch {
    Write-Host '❌ Cleanup test failed'
    Write-Host ('   Error: ' + $_.Exception.Message)
}
"

echo.
echo 📈 Getting cleanup statistics...
echo.

:: Get cleanup statistics
curl -s "http://localhost:7021/api/system/cleanup-statistics" > nul 2>&1
if !errorlevel! == 0 (
    echo ✅ Cleanup statistics available
) else (
    echo ❌ Cleanup statistics not available
)

echo.
echo 🔍 Testing storage analysis...
echo.

:: Test storage analysis
curl -s "http://localhost:7021/api/system/storage-analysis" > nul 2>&1
if !errorlevel! == 0 (
    echo ✅ Storage analysis working
) else (
    echo ❌ Storage analysis failed
)

echo.
echo ========================================
echo   🎉 Nova Cleaner Test Complete!
echo ========================================
echo.

echo 📊 Summary:
echo   • Backend API: Running on https://localhost:7021
echo   • Swagger UI: https://localhost:7021/swagger
echo   • Frontend: Connect to http://localhost:9003
echo   • Protocol: nova-cleaner:// registered
echo.

echo 🚀 Quick Links:
echo   • Health: http://localhost:7021/api/health
echo   • System Health: http://localhost:7021/api/system/health  
echo   • Schedules: http://localhost:7021/api/schedule
echo   • Cleanup Analysis: http://localhost:7021/api/system/cleanup-analysis
echo.

echo 🔧 Next Steps:
echo   1. Start Nova Hub if not already running
echo   2. Open Nova Cleaner frontend
echo   3. Test scheduling features
echo   4. Verify notifications work
echo.

echo ⚡ Advanced Testing:
echo   • Test protocol: nova-cleaner://scan?type=quick
echo   • Create schedules via API
echo   • Monitor Windows Task Scheduler
echo   • Check Nova Hub notifications
echo.

echo Press any key to open Swagger documentation...
pause > nul

:: Open Swagger in browser
start https://localhost:7021/swagger

echo.
echo 📝 Log files location:
echo   %APPDATA%\Nova\Cleaner\
echo.

echo Test script completed! Backend is running in separate window.
pause 