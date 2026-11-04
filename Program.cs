using System.Text.Json;

namespace ProjectContextAnalyser
{
    internal static class Program
    {
        internal static void Main(string[] args)
        {
            Console.WriteLine("Starting project analysis...");
            Console.WriteLine("...");
            RetrievedInputInformation info = GetConfigurationFromInputs(args);

            // validation
            bool validationIndicatesError = ConfigurationValidation.Validate(info);

            if (validationIndicatesError)
            {
                WaitForExit();
                return;
            }

            JsonConfiguration configuration = info.Config!;

            Console.WriteLine("Analysing project:");
            Console.WriteLine($"{configuration.ProjectFolderPath}");

            configuration = ConfigurationPreprocessing.PreProcess(configuration); // Validation above guarantees configuration is not null here.

            List<ProjectFile> projectFiles = GetProjectFileInformation(configuration);

            AnalysisOrchestrator.Run(projectFiles, configuration);
            
            Console.WriteLine();
            Console.WriteLine($"Wrote project analysis to:");
            Console.WriteLine($"{configuration.ProcessedConfig.ProcOutputFileName}");
            Console.WriteLine();

            Console.WriteLine("Finished project analysis");

            WaitForExit();

        }

        private static RetrievedInputInformation GetConfigurationFromInputs(string[] args)
        {
            RetrievedInputInformation info = new();
            
            if (args.Length == 0)
            {
                Console.WriteLine("Please provide a JSON configuration file.");
                info.Config = null;
                return info;
            }

            string configFileName = args[0];
            
            info.ConfigFileName =  configFileName;

            string json = File.ReadAllText(info.ConfigFileName);

            JsonConfiguration? configuration = JsonSerializer.Deserialize<JsonConfiguration>(json);

            info.Config = configuration;
            
            return info;
        }
        
        private static List<ProjectFile> GetProjectFileInformation(JsonConfiguration configuration)
        {
            string projectFolderPath = configuration.ProjectFolderPath;

            string[] files = Directory.GetFiles(projectFolderPath, "*", SearchOption.AllDirectories);

            List<ProjectFile> projectFiles = new();
            
            foreach (var file in files)
            {
                ProjectFile projectFile = new();

                projectFile.FullName = file;

                string? thisPath = Path.GetDirectoryName(file);
                if (thisPath != null)
                {
                    projectFile.Path = Path.GetRelativePath(
                        configuration.ProjectFolderPath,
                        thisPath
                        ) + Path.DirectorySeparatorChar;
                }

                projectFile.NameOnlyWithExtension = Path.GetFileName(file);
                projectFile.NameOnlyWithoutExtension = Path.GetFileNameWithoutExtension(file);

                projectFile.Extension = Path.GetExtension(file);

                projectFiles.Add(projectFile);
            }

            return projectFiles;
        }

        private static void WaitForExit()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}