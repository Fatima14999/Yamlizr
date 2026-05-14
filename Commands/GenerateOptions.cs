using CommandLine;

namespace Yamlizr.Commands
{
    [Verb("generate", HelpText = "Generate YAML pipelines from classic Azure DevOps pipelines")]
    public class GenerateOptions
    {
        [Option('p', "pat", Required = true, HelpText = "Azure DevOps Personal Access Token")]
        public string PatToken { get; set; }

        [Option('o', "org", Required = true, HelpText = "Azure DevOps Organization URL (e.g., https://dev.azure.com/yourorg)")]
        public string Organization { get; set; }

        [Option('j', "proj", Required = true, HelpText = "Azure DevOps Project Name")]
        public string ProjectName { get; set; }

        [Option('o', "out", Required = true, HelpText = "Output directory path")]
        public string OutputDirectory { get; set; }
    }
}
