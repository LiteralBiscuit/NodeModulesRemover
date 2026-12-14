using System.CommandLine;
namespace NodeModulesRemover;
internal class Program
{
    static int Main(string[] args)
    {
        Option<bool> logOption = new("--log")
        {
            Description = "Log output",
            DefaultValueFactory = _ => true
        };

        Option<bool> zipOption = new("--zip")
        {
            Description = "Zip after",
            DefaultValueFactory = _ => true
        };

        Argument<string> locationArgument = new("location")
        {
            Description = "Target directory path (default: this)",
            DefaultValueFactory = _ => Directory.GetCurrentDirectory()
        };

        Option<bool> deleteOption = new("--delete", "-d")
        {
            Description = "Delete dirs (default: true)",
            DefaultValueFactory = _ => true
        };

        RootCommand rootCommand = new("Removes node_modules")
        {
            locationArgument,
            deleteOption,
            logOption,
            zipOption
        };

        rootCommand.SetAction(parseResult =>
        {
            string location = parseResult.GetValue(locationArgument)!;
            bool shouldDelete = parseResult.GetValue(deleteOption);
            bool shouldLog = parseResult.GetValue(logOption);
            bool shouldZip = parseResult.GetValue(zipOption);

            if (shouldLog)
                Console.WriteLine($"Scanning: {location} (Delete mode: {shouldDelete})");

            Utils.Search(location, shouldLog);
            if (shouldDelete)
                Utils.DeleteNode(Utils.nodeModulesPaths, shouldLog);
            if (shouldZip)
                Utils.Zip(location, shouldZip);
            

        });
        int exitCode = rootCommand.Parse(args).Invoke();
        return exitCode;
    }
}
