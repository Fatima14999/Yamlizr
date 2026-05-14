# 🎯 Yamlizr - Azure DevOps Pipeline Converter

**Convert your Azure DevOps classic CI/CD pipelines to YAML format automatically!**

## ✨ Features

✅ **Converts classic pipelines to YAML** - One-time conversion at project level  
✅ **Organized output structure** - Separate folders for builds, releases, and unified pipelines  
✅ **Scenario 3 support** - Automatic CI/CD pipeline merging  
✅ **Single & multi-artifact handling** - Works with any release configuration  
✅ **Cross-platform** - Windows, Linux, macOS  
✅ **Comprehensive logging** - Detailed progress reporting  

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 or above
- Azure DevOps Organization
- Personal Access Token (PAT) with Build (read) and Release (read) scopes

### Installation & Run (All-in-One)

**Linux/macOS:**
```bash
chmod +x install-and-run.sh
./install-and-run.sh "your_pat_token" "https://dev.azure.com/yourorg" "YourProject" "./output"
```

**Windows:**
```cmd
install-and-run.bat "your_pat_token" "https://dev.azure.com/yourorg" "YourProject" "./output"
```

## 📦 Output Structure

```
output/
├── AzureDevOpsBuilds/
│   ├── Pipeline1-123.yaml
│   └── Pipeline2-456.yaml
├── AzureDevOpsReleases/
│   ├── Release1-789.yaml
│   └── Release2-101.yaml
└── Scenario3Unified/
    ├── Release1-789-UNIFIED.yaml  ← Ready-to-use merged CI/CD
    └── Release2-101-UNIFIED.yaml  ← Ready-to-use merged CI/CD
```

## 🔄 Scenario 3: Unified CI/CD

Yamlizr automatically merges build and release pipelines:

- **Single artifact releases** - Combines 1 build + 1 release  
- **Multi-artifact releases** - Combines multiple builds (in order) + 1 release  
- **Naming convention** - `{ReleaseName}-{DefinitionId}-UNIFIED.yaml`  

## 📋 Prerequisites

1. **Azure DevOps Account** - Organization and project access
2. **PAT Token** - Create at: https://dev.azure.com/yourorg/_usersSettings/tokens
3. **.NET 8.0+** - Download from https://dotnet.microsoft.com/download

## 📝 License

MIT License - See LICENSE file for details
