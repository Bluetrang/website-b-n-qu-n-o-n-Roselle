@echo off
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0kiem_tra_gop_web.ps1"
echo.
pause
