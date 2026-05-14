# Scenario 3: Unified CI/CD Workflow Implementation

## Overview

Scenario 3 is Yamlizr's advanced feature that automatically:
- Analyzes classic release pipelines
- Discovers all associated build artifacts
- Merges build YAMLs with release YAMLs
- Creates production-ready unified CI/CD pipelines

## Workflow

### Step 1: Discovery

**Input:**
```
Azure DevOps Classic Pipelines:
├── Build: MyApp-Build (Definition ID: 123)
├── Build: MyLib-Build (Definition ID: 456)  
└── Release: MyApp-Release (Definition ID: 789)
    └── Artifacts:
        ├── [1] MyApp-Build (uses Build 123)
        └── [2] MyLib-Build (uses Build 456)
```

### Step 2: Conversion

Yamlizr converts each pipeline to YAML:

```
AzureDevOpsBuilds/
├── MyApp-Build-123.yaml
└── MyLib-Build-456.yaml

AzureDevOpsReleases/
└── MyApp-Release-789.yaml
```

### Step 3: Matching

Yamlizr matches artifacts to builds:

```
Artifact [1] "MyApp-Build" → Matched to MyApp-Build-123.yaml
Artifact [2] "MyLib-Build" → Matched to MyLib-Build-456.yaml
```

### Step 4: Merging

Yamlizr combines CI (builds) and CD (release) in artifact order:

```yaml
# MyApp-Release-789-UNIFIED.yaml

# ═══════════════════════════════════════════════════
# CI PIPELINE - Build 1 (MyApp-Build)
# ═══════════════════════════════════════════════════
stages:
- stage: BuildMyApp
  jobs:
  - job: BuildJob
    steps:
    - script: dotnet build MyApp/

# ═══════════════════════════════════════════════════
# CI PIPELINE - Build 2 (MyLib-Build)
# ═══════════════════════════════════════════════════
stages:
- stage: BuildMyLib
  jobs:
  - job: BuildJob
    steps:
    - script: dotnet build MyLib/

# ═══════════════════════════════════════════════════
# CD PIPELINE - Release (MyApp-Release)
# ═══════════════════════════════════════════════════
stages:
- stage: Deploy
  jobs:
  - deployment: DeployJob
    environment: 'production'
    steps:
    - script: deploy.sh
```

## Implementation Details

### Single Artifact Release

**Input Release Pipeline:**
```
Release: MyApp-Release
├── Artifact: MyApp-Build (ID: 123)
└── Environment: Production
```

**Yamlizr Actions:**
1. Find Release YAML: `MyApp-Release-789.yaml`
2. Find Build YAML for artifact "MyApp-Build": `MyApp-Build-123.yaml`
3. Merge: Build YAML + Release YAML
4. Output: `MyApp-Release-789-UNIFIED.yaml`

### Multi-Artifact Release (2+ Builds)

**Input Release Pipeline:**
```
Release: ServiceRelease
├── Artifact [1]: BackendBuild (ID: 111)
├── Artifact [2]: FrontendBuild (ID: 222)
├── Artifact [3]: DatabaseBuild (ID: 333)
└── Environment: Staging → Production
```

**Yamlizr Actions:**
1. Find Release YAML: `ServiceRelease-555.yaml`
2. For each artifact (in order):
   - Find matching Build YAML
   - [1] `BackendBuild-111.yaml`
   - [2] `FrontendBuild-222.yaml`
   - [3] `DatabaseBuild-333.yaml`
3. Merge all Build YAMLs + Release YAML (in artifact order)
4. Output: `ServiceRelease-555-UNIFIED.yaml`

## Artifact Matching Algorithm

Yamlizr matches artifacts using naming convention:

```
Artifact Name → File Pattern Match
"MyBuild"     → MyBuild-*.yaml
"App-Build"   → App-Build-*.yaml
"Service_CI"  → Service_CI-*.yaml
```

**Matching Priority:**
1. Exact name prefix match
2. Case-insensitive name match
3. If multiple matches, uses first match
4. If no match found, skips artifact (warning logged)

## Output Naming Convention

```
{ReleaseName}-{DefinitionId}-UNIFIED.yaml

Example:
MyApp-Release-789-UNIFIED.yaml
  ├── MyApp-Release = Release pipeline name
  ├── 789 = Release definition ID
  └── UNIFIED = Indicates merged CI/CD
```

## Use Cases

### Use Case 1: Simple CI/CD

**Scenario:**
- 1 build pipeline
- 1 release pipeline
- 1 artifact in release

**Result:** 1 unified YAML file

### Use Case 2: Microservices

**Scenario:**
- Multiple build pipelines (one per service)
- 1 release pipeline (orchestrates all services)
- Multiple artifacts in release (one per service)

**Result:** 1 unified YAML file with all builds + release stages

### Use Case 3: Multi-Environment

**Scenario:**
- Build pipeline (shared)
- Multiple release pipelines (dev, staging, prod)
- Each release has same build artifact

**Result:** 3 unified YAML files (one per environment)

## Validation Checklist

Before using unified pipelines:

- [ ] All artifacts were discovered
- [ ] All builds were matched correctly
- [ ] Artifact order matches original release
- [ ] CI stages have unique names
- [ ] CD stages reference correct artifacts
- [ ] Pipeline is syntactically valid YAML

## Troubleshooting

### Artifact Not Matched

**Problem:** Release has artifact but no matching build found

**Solution:**
1. Verify build pipeline exists in Azure DevOps
2. Check naming convention matches
3. Verify PAT token has access to build pipeline

### Incorrect Artifact Order

**Problem:** Artifacts merged in wrong order

**Solution:**
- Yamlizr preserves exact artifact order from release
- Check release pipeline artifact order in Azure DevOps

### YAML Syntax Error

**Problem:** Generated YAML invalid

**Solution:**
1. Review YAML indentation
2. Check for special characters
3. Validate with YAML linter

## Advanced Features

### Custom Stage Naming

The unified YAML uses convention:
```yaml
stages:
- stage: BuildStage1
  displayName: 'Build: {ArtifactName}'
  
- stage: DeployStage
  displayName: 'Deploy: {ReleaseName}'
```

### Artifact Dependencies

Yamlizr preserves artifact dependencies:
```yaml
stages:
- stage: BuildBackend
  dependsOn: []
  
- stage: BuildFrontend
  dependsOn: [BuildBackend]
  
- stage: Deploy
  dependsOn: [BuildFrontend]
```

## Next Steps

1. Review generated YAML files
2. Test in Azure DevOps YAML pipeline editor
3. Commit to repository
4. Run against test project first
5. Migrate classic pipelines to YAML
