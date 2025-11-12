using Yarn.Compiler;

class Program
{
    static void Main(string[] args)
    {
        // Replace this with your actual .yarn file paths
        List<string> yarnFilePaths = new List<string>
        {
            "Test.yarn",
        };

        // COMPILE
        var compilationJob = CompilationJob.CreateFromFiles(yarnFilePaths);
        compilationJob.CompilationType = CompilationJob.Type.FullCompilation;
        var result = Compiler.Compile(compilationJob);

        if (result.Diagnostics.Count() > 0)
        {
            foreach (var diagnostic in result.Diagnostics)
            {
                Console.WriteLine($"{diagnostic.Severity}: {diagnostic.Message} at {diagnostic.Range?.Start?.Line}:{diagnostic.Range?.Start?.Character}");
            }

            if (result.Diagnostics.FirstOrDefault(d => d.Severity == Diagnostic.DiagnosticSeverity.Error) != null)
            {
                Console.WriteLine("Compilation failed due to errors.");
                return;
            }
        }
        Console.WriteLine("Compilation succeeded.");

        // RUN
        ConsoleDialogueRunner dialogueRunner = new ConsoleDialogueRunner(result);
        var task = dialogueRunner.Run("Start");
        while(!task.IsCompleted)
        {
            // Wait for the task to complete
        }
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}