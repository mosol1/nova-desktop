@echo off
title Nova Cleaner Backend Server

echo.
echo =====================================================
echo           Nova Cleaner Backend Server
echo =====================================================
echo.

cd /d "%~dp0backend\Nova.Cleaner"

echo Starting Nova Cleaner backend server...
echo API will be available at: https://localhost:7021/
echo Frontend should run at: http://localhost:9003/
echo.

dotnet run

pause 