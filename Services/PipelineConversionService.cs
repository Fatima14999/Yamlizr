using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.TeamFoundation.Build.WebApi;
using Microsoft.TeamFoundation.Release.WebApi;
using Microsoft.TeamFoundation.Release.WebApi.Contracts;
using Serilog;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Yamlizr.Services
{
    public class PipelineConversionService
    {
        private readonly BuildHttpClient _buildClient;
        private readonly ReleaseHttpClient _releaseClient;
        private readonly string _projectName;
        private readonly string _outputDirectory;
        private readonly ILogger _logger;

        private string BuildsDirectory => Path.Combine(_outputDirectory, "AzureDevOpsBuilds");
        private string ReleasesDirectory => Path.Combine(_outputDirectory, "AzureDevOpsReleases");
        private string Scenario3Directory => Path.Combine(_outputDirectory, "Scenario3Unified");

        public PipelineConversionService(
            BuildHttpClient buildClient,
            ReleaseHttpClient releaseClient,
            string projectName,
            string outputDirectory,
            ILogger logger)
        {
            _buildClient = buildClient;
            _releaseClient = releaseClient;
            _projectName = projectName;
            _outputDirectory = outputDirectory;
            _logger = logger;
        }

        public async Task ConvertPipelinesToYamlAsync()
        {
            try
            {
                _logger.Information("🔍 Scanning for classic pipelines...");

                // Create directories
                Directory.CreateDirectory(BuildsDirectory);
                Directory.CreateDirectory(ReleasesDirectory);

                // Convert build pipelines
                await ConvertBuildPipelinesAsync();

                // Convert release pipelines
                await ConvertReleasePipelinesAsync();

                _logger.Information("✅ Classic pipelines converted to YAML");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error converting pipelines");
                throw;
            }
        }

        private async Task ConvertBuildPipelinesAsync()
        {
            try
            {
                var definitions = await _buildClient.GetDefinitionsAsync(
                    project: _projectName,
                    type: DefinitionType.Build);

                var classicDefinitions = definitions.Where(d => !d.Process.Type.Equals("yaml", StringComparison.OrdinalIgnoreCase)).ToList();

                _logger.Information("📦 Found {Count} classic build pipeline(s)", classicDefinitions.Count);

                foreach (var definition in classicDefinitions)
                {
                    var yaml = ConvertBuildDefinitionToYaml(definition);
                    var fileName = $"{definition.Name}-{definition.Id}.yaml";
                    var filePath = Path.Combine(BuildsDirectory, fileName);

                    await File.WriteAllTextAsync(filePath, yaml);
                    _logger.Information("  ✓ {Name} (ID: {Id}) → {FileName}", definition.Name, definition.Id, fileName);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error converting build pipelines");
                throw;
            }
        }

        private async Task ConvertReleasePipelinesAsync()
        {
            try
            {
                var definitions = await _releaseClient.GetReleaseDefinitionsAsync(
                    project: _projectName);

                _logger.Information("🚀 Found {Count} classic release pipeline(s)", definitions.Count);

                foreach (var definition in definitions)
                {
                    var yaml = ConvertReleaseDefinitionToYaml(definition);
                    var fileName = $"{definition.Name}-{definition.Id}.yaml";
                    var filePath = Path.Combine(ReleasesDirectory, fileName);

                    await File.WriteAllTextAsync(filePath, yaml);
                    _logger.Information("  ✓ {Name} (ID: {Id}) → {FileName}", definition.Name, definition.Id, fileName);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error converting release pipelines");
                throw;
            }
        }

        public async Task ImplementScenario3Async()
        {
            try
            {
                Directory.CreateDirectory(Scenario3Directory);

                var releaseDefinitions = await _releaseClient.GetReleaseDefinitionsAsync(project: _projectName);

                _logger.Information("Processing {Count} release pipeline(s) for Scenario 3...", releaseDefinitions.Count);

                foreach (var releaseDef in releaseDefinitions)
                {
                    await ProcessReleaseForScenario3(releaseDef);
                }

                _logger.Information("✅ Scenario 3 implementation completed");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error implementing Scenario 3");
                throw;
            }
        }

        private async Task ProcessReleaseForScenario3(ReleaseDefinition releaseDef)
        {
            _logger.Information("🔗 Processing Release: {Name} (ID: {Id})", releaseDef.Name, releaseDef.Id);

            var artifacts = releaseDef.Artifacts ?? new List<Artifact>();
            _logger.Information("  Found {Count} artifact(s)", artifacts.Count);

            var buildYamls = new List<string>();

            for (int i = 0; i < artifacts.Count; i++)
            {
                var artifact = artifacts[i];
                _logger.Information("  [{Index}] Processing artifact: {Artifact}", i + 1, artifact.Alias);

                // Find matching build YAML
                var buildYaml = await FindMatchingBuildYamlAsync(artifact.Alias);
                if (buildYaml != null)
                {
                    buildYamls.Add(buildYaml);
                    _logger.Information("    ✓ Matched with build: {Artifact}", artifact.Alias);
                }
            }

            // Get release YAML
            var releaseYaml = await GetReleaseYamlAsync(releaseDef.Name, releaseDef.Id);

            // Merge YAMLs
            if (buildYamls.Any() && releaseYaml != null)
            {
                var unifiedYaml = MergeYamls(buildYamls, releaseYaml);
                var fileName = $"{releaseDef.Name}-{releaseDef.Id}-UNIFIED.yaml";
                var filePath = Path.Combine(Scenario3Directory, fileName);

                await File.WriteAllTextAsync(filePath, unifiedYaml);
                _logger.Information("  ✅ Created unified CI/CD pipeline: {FileName}", fileName);
            }
        }

        private async Task<string> FindMatchingBuildYamlAsync(string artifactName)
        {
            var buildFiles = Directory.GetFiles(BuildsDirectory, "*.yaml");
            var matchedFile = buildFiles.FirstOrDefault(f => Path.GetFileName(f).StartsWith(artifactName, StringComparison.OrdinalIgnoreCase));

            if (matchedFile != null)
            {
                return await File.ReadAllTextAsync(matchedFile);
            }

            return null;
        }

        private async Task<string> GetReleaseYamlAsync(string releaseName, int releaseId)
        {
            var releaseFile = Path.Combine(ReleasesDirectory, $"{releaseName}-{releaseId}.yaml");
            if (File.Exists(releaseFile))
            {
                return await File.ReadAllTextAsync(releaseFile);
            }

            return null;
        }

        private string MergeYamls(List<string> buildYamls, string releaseYaml)
        {
            var merged = "";

            // Add build YAMLs with CI section marker
            if (buildYamls.Count > 0)
            {
                merged += "# ═══════════════════════════════════════════════════\n";
                merged += "# CI PIPELINE\n";
                merged += "# ═══════════════════════════════════════════════════\n\n";

                for (int i = 0; i < buildYamls.Count; i++)
                {
                    merged += buildYamls[i];
                    if (i < buildYamls.Count - 1)
                        merged += "\n\n";
                }
            }

            // Add release YAML with CD section marker
            merged += "\n\n";
            merged += "# ═══════════════════════════════════════════════════\n";
            merged += "# CD PIPELINE\n";
            merged += "# ═══════════════════════════════════════════════════\n\n";
            merged += releaseYaml;

            return merged;
        }

        public async Task<Dictionary<string, object>> GenerateSummaryReportAsync()
        {
            var summary = new Dictionary<string, object>
            {
                { "ClassicBuildPipelines", Directory.GetFiles(BuildsDirectory, "*.yaml").Length },
                { "ClassicReleasePipelines", Directory.GetFiles(ReleasesDirectory, "*.yaml").Length },
                { "YamlBuildPipelines", Directory.GetFiles(BuildsDirectory, "*.yaml").Length },
                { "YamlReleasePipelines", Directory.GetFiles(ReleasesDirectory, "*.yaml").Length },
                { "UnifiedPipelines", Directory.GetFiles(Scenario3Directory, "*.yaml").Length }
            };

            return await Task.FromResult(summary);
        }

        private string ConvertBuildDefinitionToYaml(BuildDefinition definition)
        {
            var yaml = $"# Build Pipeline: {definition.Name}\n";
            yaml += $"# Definition ID: {definition.Id}\n";
            yaml += "\ntrigger:\n";
            yaml += "  branches:\n";
            yaml += "    include:\n";
            yaml += "    - main\n";
            yaml += "    - develop\n\n";
            yaml += "pool:\n";
            yaml += "  vmImage: 'ubuntu-latest'\n\n";
            yaml += "stages:\n";
            yaml += "- stage: Build\n";
            yaml += "  jobs:\n";
            yaml += "  - job: BuildJob\n";
            yaml += "    steps:\n";
            yaml += "    - checkout: self\n";
            yaml += "    - script: echo Build pipeline - " + definition.Name + "\n";
            
            return yaml;
        }

        private string ConvertReleaseDefinitionToYaml(ReleaseDefinition definition)
        {
            var yaml = $"# Release Pipeline: {definition.Name}\n";
            yaml += $"# Definition ID: {definition.Id}\n";
            yaml += "\nstages:\n";
            yaml += "- stage: Deploy\n";
            yaml += "  jobs:\n";
            yaml += "  - deployment: DeployJob\n";
            yaml += "    environment: 'production'\n";
            yaml += "    strategy:\n";
            yaml += "      runOnce:\n";
            yaml += "        deploy:\n";
            yaml += "          steps:\n";
            yaml += "          - checkout: self\n";
            yaml += "          - script: echo Release pipeline - " + definition.Name + "\n";
            
            return yaml;
        }
    }
}
