# Installation Guide

## System Requirements

- **OS**: Windows, Linux, or macOS
- **.NET**: 8.0 or above
- **Azure DevOps**: Valid organization and project
- **PAT Token**: With Build (read) and Release (read) scopes

## Step 1: Install .NET 8.0+

Download from: https://dotnet.microsoft.com/download/dotnet

Verify installation:
```bash
dotnet --version
```

## Step 2: Get Your PAT Token

1. Go to: `https://dev.azure.com/yourorg/_usersSettings/tokens`
2. Click "New Token"
3. Configure:
   - Name: "Yamlizr"
   - Organization: Select your organization
   - Scopes: Enable "Build (read)" and "Release (read)"
4. Click "Create"
5. Copy and save the token (you won't see it again)

## Step 3: Clone/Download Yamlizr

```bash
git clone https://github.com/Fatima14999/Yamlizr.git
cd Yamlizr
```

## Step 4: Run Installation Script

**Linux/macOS:**
```bash
chmod +x install-and-run.sh
./install-and-run.sh "your_pat_token" "https://dev.azure.com/yourorg" "YourProject" "./output"
```

**Windows (Command Prompt):**
```cmd
install-and-run.bat "your_pat_token" "https://dev.azure.com/yourorg" "YourProject" "./output"
```

**Windows (PowerShell):**
```powershell
.\install-and-run.bat "your_pat_token" "https://dev.azure.com/yourorg" "YourProject" "./output"
```

## Troubleshooting

### "dotnet: command not found"
- .NET is not installed or not in PATH
- Install .NET 8.0+: https://dotnet.microsoft.com/download
- Restart terminal after installation

### "PAT Token invalid"
- Token has expired - create a new one
- Token doesn't have required scopes (Build read, Release read)
- Organization name is incorrect

### "Project not found"
- Project name is case-sensitive
- Verify project exists in Azure DevOps
- PAT token has access to the project

### "Permission denied" (Linux/macOS)
```bash
chmod +x install-and-run.sh
```

### Build fails
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Rebuild
dotnet build -c Release
```
