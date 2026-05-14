@echo off
REM Colors and formatting (Windows CMD)
setlocal enabledelayedexpansion

REM Check arguments
if "%4"==" " (
    echo.
    echo ❌ Insufficient arguments
    echo Usage: install-and-run.bat ^<PAT^> ^<Organization^> ^<Project^> ^<OutputDirectory^>
    echo.
    echo Example:
    echo   install-and-run.bat "ghp_xxxx" "https://dev.azure.com/myorg" "MyProject" "./output"
    exit /b 1
)

set PAT_TOKEN=%1
set ORGANIZATION=%2
set PROJECT=%3
set OUTPUT_DIR=%4

echo.
echo ╔════════════════════════════════════════════════════════╗
echo ║        YAMLIZR - Azure DevOps Pipeline Converter       ║
echo ║                  Installation ^& Execution              ║
echo ╚════════════════════════════════════════════════════════╝
echo.

REM Check .NET SDK
echo ℹ️  Checking .NET SDK installation...
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ❌ .NET SDK not found. Please install .NET 8.0 or above
    echo Visit: https://dotnet.microsoft.com/download
    exit /b 1
)

for /f "tokens=*" %%i in ('dotnet --version') do set DOTNET_VERSION=%%i
echo ✅ .NET SDK found: %DOTNET_VERSION%
echo.

REM Validate configuration
echo ℹ️  Validating configuration...
if "%PAT_TOKEN%"==" " (
    echo ❌ PAT Token is required
    exit /b 1
)

if "%ORGANIZATION%"==" " (
    echo ❌ Organization URL is required
    exit /b 1
)

if "%PROJECT%"==" " (
    echo ❌ Project name is required
    exit /b 1
)

if "%OUTPUT_DIR%"==" " (
    echo ❌ Output directory is required
    exit /b 1
)

echo ✅ Configuration validated
echo.

echo 📋 Configuration:
echo   Organization: %ORGANIZATION%
echo   Project: %PROJECT%
echo   Output Directory: %OUTPUT_DIR%
echo.

REM Build project
echo 🔨 Building Yamlizr...
dotnet build -c Release >nul 2>&1
if errorlevel 1 (
    echo ❌ Build failed
    dotnet build -c Release
    exit /b 1
)
echo ✅ Build successful
echo.

REM Create NuGet package
echo 📦 Creating NuGet package...
dotnet pack -c Release -o ./nupkg >nul 2>&1
if errorlevel 1 (
    echo ❌ Package creation failed
    exit /b 1
)
echo ✅ Package created
echo.

REM Install as global tool
echo 📥 Installing Yamlizr as global tool...
dotnet tool install --global --add-source ./nupkg Yamlizr >nul 2>&1
if errorlevel 1 (
    echo ℹ️  Updating existing Yamlizr installation...
    dotnet tool update --global --add-source ./nupkg Yamlizr >nul 2>&1
    echo ✅ Yamlizr updated
) else (
    echo ✅ Yamlizr installation completed
)
echo.

REM Run yamlizr
echo 🚀 Running Yamlizr conversion...
echo.
yamlizr generate -pat "%PAT_TOKEN%" -org "%ORGANIZATION%" -proj "%PROJECT%" -out "%OUTPUT_DIR%"

if errorlevel 1 (
    echo ❌ Conversion failed. Please check the error messages above.
    exit /b 1
)

echo.
echo ✅ Conversion completed successfully!
echo.
echo 📁 Output Structure:
echo   %OUTPUT_DIR%^
    echo   ├── AzureDevOpsBuilds/
echo   │   └── [converted build YAMLs]
echo   ├── AzureDevOpsReleases/
echo   │   └── [converted release YAMLs]
echo   └── Scenario3Unified/
echo       └── [merged CI/CD YAMLs - READY TO USE]
echo.
echo ✅ All files ready for use!
echo.
