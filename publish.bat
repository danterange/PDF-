@echo off
setlocal

:: ============================================================
::  PDF Analyzer - One Click Publish
::  Self-contained x64 Single File
::  Usage: double-click or run in terminal
::  Output: publish\PdfAnalyzer.App.exe
:: ============================================================

set "SLN_DIR=%~dp0"
set "PROJECT=%SLN_DIR%src\PdfAnalyzer.App\PdfAnalyzer.App.csproj"
set "PUBLISH_DIR=%SLN_DIR%publish"

echo.
echo  ========================================
echo   PDF Analyzer - One Click Publish (x64)
echo  ========================================
echo.

:: Step 0: Check dotnet SDK
where dotnet >nul 2>&1
if %errorlevel% neq 0 (
    echo  [ERROR] dotnet SDK not found. Please install .NET 8 SDK.
    echo  https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)

echo  [1/3] Cleaning old publish output...
if exist "%PUBLISH_DIR%" rd /s /q "%PUBLISH_DIR%"

echo  [2/3] Building and publishing (Release x64 self-contained)...
echo.
dotnet publish "%PROJECT%" -c Release -o "%PUBLISH_DIR%"
if %errorlevel% neq 0 (
    echo.
    echo  [ERROR] Publish failed. Check errors above.
    pause
    exit /b 1
)

echo.
echo  [3/3] Publish succeeded!
echo.
echo  Output: %PUBLISH_DIR%
echo.
pause
explorer "%PUBLISH_DIR%"
