using System.Text;

namespace ProjectContextAnalyser
{
    internal static class AnalysisOrchestrator
    {
        internal static void Run(List<ProjectFile> projectFiles, JsonConfiguration config)
        {
            
            StringBuilder sb = new();

            var procConfig = config.ProcessedConfig;

            var orderedFiles = 
                projectFiles
                            .OrderBy(f => f.Path)
                            .ThenBy(f => f.NameOnlyWithExtension)
                            .ToList();

            if (procConfig.RunStructure)
            {
                var orderedProjectFilesToUse = 
                    procConfig.IgnoreInStructure
                        ? PreAnalysisFiltering.FilterIgnoredProjectFiles(orderedFiles, procConfig)
                        : orderedFiles;
                    

                StructureAnalysis.Run(sb, orderedProjectFilesToUse, config);
            }

            if (procConfig.RunContent)
            {
                var orderedProjectFilesToUse =
                    procConfig.IgnoreInContent
                        ? PreAnalysisFiltering.FilterIgnoredProjectFiles(orderedFiles, procConfig)
                        : orderedFiles;

                ContentAnalysis.Run(sb, orderedProjectFilesToUse, config);
            }

            WriteProjectContextFile(sb, config.Output!.OutputFileName); // Validation elsewhere guarantees Output is not null. 
        }

        private static void WriteProjectContextFile(StringBuilder sb, string? fileName)
        {
            string outputFile =
                String.IsNullOrWhiteSpace(fileName) 
                    ? "Analysis.txt"
                    : fileName;

            File.WriteAllText(outputFile, sb.ToString());
        }

    }
}