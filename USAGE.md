# Usage Guide

## Command Syntax

```bash
yamlizr generate -pat <PAT-Token> -org <Organization-URL> -proj <Project-Name> -out <Output-Directory>
```

## Parameters

| Parameter | Short | Description | Example |
|-----------|-------|-------------|----------|
| `--pat` | `-p` | Azure DevOps Personal Access Token | `ghp_xxxx` |
| `--org` | `-o` | Organization URL | `https://dev.azure.com/myorg` |
| `--proj` | `-j` | Project name | `MyProject` |
| `--out` | `-o` | Output directory | `./output` |

## Examples

### Basic Usage

```bash
yamlizr generate -pat "ghp_abc123" -org "https://dev.azure.com/myorg" -proj "MyProject" -out "./output"
```

### Absolute Path

```bash
yamlizr generate -pat "ghp_abc123" -org "https://dev.azure.com/myorg" -proj "MyProject" -out "/home/user/conversions"
```

### Using Environment Variables

```bash
export YAMLIZR_PAT="ghp_abc123"
export YAMLIZR_ORG="https://dev.azure.com/myorg"
export YAMLIZR_PROJECT="MyProject"

yamlizr generate -pat "$YAMLIZR_PAT" -org "$YAMLIZR_ORG" -proj "$YAMLIZR_PROJECT" -out "./output"
```

## Output Structure

After successful conversion:

```
output/
├── AzureDevOpsBuilds/
│   ├── MyBuildPipeline-123.yaml
│   ├── MyBuildPipeline2-456.yaml
│   └── ...
├── AzureDevOpsReleases/
│   ├── MyReleasePipeline-789.yaml
│   ├── MyReleasePipeline2-101.yaml
│   └── ...
└── Scenario3Unified/
    ├── MyReleasePipeline-789-UNIFIED.yaml
    ├── MyReleasePipeline2-101-UNIFIED.yaml
    └── ...
```

## File Naming Convention

### Classic Pipelines
- **Build**: `{PipelineName}-{DefinitionId}.yaml`
- **Release**: `{PipelineName}-{DefinitionId}.yaml`

### Unified Pipelines (Scenario 3)
- **Unified**: `{ReleaseName}-{DefinitionId}-UNIFIED.yaml`

## What Each Folder Contains

### AzureDevOpsBuilds/
Converted build pipeline YAMLs from classic format.

### AzureDevOpsReleases/
Converted release pipeline YAMLs from classic format.

### Scenario3Unified/
Merged CI/CD pipelines ready for immediate use in Azure DevOps.

## Using Converted Pipelines

1. **Review the YAML files** in `Scenario3Unified/`
2. **Commit to your repository**:
   ```bash
   cd your-repo
   mkdir -p .azure-pipelines
   cp output/Scenario3Unified/* .azure-pipelines/
   git add .
   git commit -m "Add converted CI/CD pipelines"
   ```
3. **Create new YAML pipelines** in Azure DevOps using these files
4. **Test before disabling** classic pipelines

## Scenario 3 Details

Yamlizr implements Scenario 3 by:

1. **Detecting all artifacts** in release pipelines
2. **Matching artifacts** to corresponding build pipelines
3. **Preserving artifact order** from the original release pipeline
4. **Merging CI stages** (build) with CD stages (release)
5. **Creating unified YAML** files ready to use

### Single Artifact Example

```yaml
# MyReleasePipeline-789-UNIFIED.yaml

# CI: Build Pipeline
stages:
- stage: Build
  jobs:
  - job: BuildJob
    steps:
    - script: echo Build...

# CD: Release Pipeline  
stages:
- stage: Deploy
  jobs:
  - deployment: DeployJob
    steps:
    - script: echo Deploy...
```

### Multi-Artifact Example

```yaml
# MyReleasePipeline-101-UNIFIED.yaml

# CI: First Build Pipeline
stages:
- stage: BuildBackend
  jobs:
  - job: BuildJob
    steps:
    - script: echo Build backend...

# CI: Second Build Pipeline
stages:
- stage: BuildFrontend
  jobs:
  - job: BuildJob
    steps:
    - script: echo Build frontend...

# CD: Release Pipeline
stages:
- stage: Deploy
  jobs:
  - deployment: DeployJob
    steps:
    - script: echo Deploy...
```
