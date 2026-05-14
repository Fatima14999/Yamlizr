using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommandLine;
using Microsoft.TeamFoundation.Build.WebApi;
using Microsoft.TeamFoundation.Release.WebApi;
using Microsoft.VisualStudio.Services.Common;
using Microsoft.VisualStudio.Services.WebApi;
using Serilog;
using Yamlizr.Commands;
using Yamlizr.Services;

namespace Yamlizr
{
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            // Initialize Serilog
            InitializeLogging();

            Log.Information("╔════════════════════════════════════════════════════════╗");
            Log.Information("║          YAMLIZR - Azure DevOps Pipeline Converter     ║");
            Log.Information("║                      v1.0.0                           ║");
            Log.Information("╚═══════════════════════════════════��════════════════════╝");

            try
            {
                var parser = new Parser(with => with.HelpWriter = Console.Out);
                var result = parser.ParseArguments<GenerateOptions>(args);

                return await result
                    .MapResult(
                        async opts => await RunGenerateAsync(opts),
                        errs => Task.FromResult(1)
                    );
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "An unexpected error occurred: {Message}", ex.Message);
                return 1;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        static async Task<int> RunGenerateAsync(GenerateOptions opts)
        {
            try
            {
                Log.Information("Starting YAML conversion process...");
                Log.Information("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

                // Validate inputs
                ValidateInputs(opts);

                // Create output directory
                var outputDir = Path.GetFullPath(opts.OutputDirectory);
                Directory.CreateDirectory(outputDir);
                Log.Information("✓ Output directory: {OutputDir}", outputDir);

                // Initialize Azure DevOps connection
                Log.Information("Connecting to Azure DevOps...");
                using (var connection = InitializeConnection(opts))
                {
                    // Get build and release clients
                    var buildClient = connection.GetClient<BuildHttpClient>();
                    var releaseClient = connection.GetClient<ReleaseHttpClient>();

                    Log.Information("✓ Connected to Azure DevOps");

                    // Create conversion service
                    var conversionService = new PipelineConversionService(
                        buildClient,
                        releaseClient,
                        opts.ProjectName,
                        outputDir,
                        Log.Logger
                    );

                    // Step 1: Convert pipelines to YAML
                    Log.Information("\n📋 STEP 1: Converting Classic Pipelines to YAML");
                    Log.Information("──────────────────────────────────────────────────");
                    await conversionService.ConvertPipelinesToYamlAsync();

                    // Step 2: Implement Scenario 3
                    Log.Information("\n🔗 STEP 2: Implementing Scenario 3 - Unified CI/CD Workflow");
                    Log.Information("──────────────────────────────────────────────────");
                    await conversionService.ImplementScenario3Async();

                    // Step 3: Generate summary report
                    Log.Information("\n📊 STEP 3: Generating Summary Report");
                    Log.Information("──────────────────────────────────────────────────");
                    var summary = await conversionService.GenerateSummaryReportAsync();

                    // Display summary
                    DisplaySummary(summary, outputDir);

                    Log.Information("\n✅ CONVERSION COMPLETED SUCCESSFULLY!");
                    Log.Information("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                    Log.Information("📁 Output files located in: {OutputDir}", outputDir);

                    return 0;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Conversion failed: {Message}", ex.Message);
                return 1;
            }
        }

        static VssConnection InitializeConnection(GenerateOptions opts)
        {
            var uri = new Uri(opts.Organization);
            var credentials = new VssBasicCredential(string.Empty, opts.PatToken);
            return new VssConnection(uri, credentials);
        }

        static void ValidateInputs(GenerateOptions opts)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(opts.PatToken))
                errors.Add("PAT Token is required");

            if (string.IsNullOrWhiteSpace(opts.Organization))
                errors.Add("Organization URL is required");

            if (string.IsNullOrWhiteSpace(opts.ProjectName))
                errors.Add("Project name is required");

            if (string.IsNullOrWhiteSpace(opts.OutputDirectory))
                errors.Add("Output directory is required");

            if (!Uri.TryCreate(opts.Organization, UriKind.Absolute, out _))
                errors.Add("Invalid organization URL format");

            if (errors.Any())
            {
                Log.Error("❌ Input Validation Failed:");
                foreach (var error in errors)
                    Log.Error("   • {Error}", error);
                throw new InvalidOperationException(string.Join(Environment.NewLine, errors));
            }

            Log.Information("✓ Input validation passed");
            Log.Information("  Organization: {Org}", opts.Organization);
            Log.Information("  Project: {Proj}", opts.ProjectName);
        }

        static void DisplaySummary(Dictionary<string, object> summary, string outputDir)
        {
            Log.Information("\n╔════════════════════════════════════════════════════════╗");
            Log.Information("║                    CONVERSION SUMMARY                  ║");
            Log.Information("╚════════════════════════════════════════════════════════╝");

            if (summary.ContainsKey("ClassicBuildPipelines"))
                Log.Information("📦 Classic Build Pipelines Converted: {Count}", summary["ClassicBuildPipelines"]);

            if (summary.ContainsKey("ClassicReleasePipelines"))
                Log.Information("🚀 Classic Release Pipelines Converted: {Count}", summary["ClassicReleasePipelines"]);

            if (summary.ContainsKey("YamlBuildPipelines"))
                Log.Information("✅ YAML Build Pipelines Created: {Count}", summary["YamlBuildPipelines"]);

            if (summary.ContainsKey("YamlReleasePipelines"))
                Log.Information("✅ YAML Release Pipelines Created: {Count}", summary["YamlReleasePipelines"]);

            if (summary.ContainsKey("UnifiedPipelines"))
                Log.Information("🔗 Unified CI/CD Pipelines (Scenario 3): {Count}", summary["UnifiedPipelines"]);

            Log.Information("\n📂 Output Structure:");
            Log.Information("   ├── AzureDevOpsBuilds/");
            Log.Information("   │   └── [converted build YAMLs]");
            Log.Information("   ├── AzureDevOpsReleases/");
            Log.Information("   │   └── [converted release YAMLs]");
            Log.Information("   └── Scenario3Unified/");
            Log.Information("       └── [merged CI/CD YAMLs]");
        }

        static void InitializeLogging()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console(
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }
    }
}
