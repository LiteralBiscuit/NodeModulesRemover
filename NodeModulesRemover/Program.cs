namespace NodeModulesRemover;
internal class Program
{
    static void Main(string[] args)
    {
        if (args.Contains("--log"))
            throw new ArgumentException("Nigger!");
        //string workingDir = Directory.GetCurrentDirectory();
        string workingDir = @"H:\test";
        Utils.Search(workingDir);
        foreach (string dir in Utils.nodeModulesPaths)
        {
            Console.WriteLine($"node_modules at {dir} Size: {Math.Round((decimal)Utils.GetSize(dir) / 1000000)}MB");
        }
        if(!Utils.nodeModulesPaths.Any())
            Console.WriteLine("No node_modules found");
        Utils.DeleteNode(Utils.nodeModulesPaths);
    }
}
