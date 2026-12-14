using System.IO.Compression;

namespace NodeModulesRemover;
internal static class Utils
{

    public static List<string> nodeModulesPaths = new List<string>();

    public static void DeleteNode(List<string> paths, bool shouldLog)
    {
        if (paths.Count == 0 && shouldLog)
        {
            Console.WriteLine("No node_modules found");
            return;
        }
        foreach (string path in paths)
        {
            Directory.Delete(path, true);
            if(shouldLog)
                Console.WriteLine($"Removed {path}");
        }
    }

    public static long GetSize(string path)
    {
        long size = 0;
        string[] files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
        foreach (string file in files)
        {
            var info = new FileInfo(file);
            size += info.Length;
        }
        return size;
    }

     public static void Search(string path, bool shouldLog)
    {
        string[] dirs;
        try
        {
            dirs = Directory.GetDirectories(path);
        }
        catch
        {
            Console.WriteLine($"Unable to access {path}");
            return;
        }

        foreach (string dir in dirs)
        {
            if (Path.GetFileName(dir) == "node_modules")
            {
                nodeModulesPaths.Add(dir);
                if (shouldLog)
                    Console.WriteLine($"found node_modules at: {dir} size: {GetSize(dir) / 1000000}MB");
                continue;
            }
            if (Path.GetFileName(dir) == ".git")
                continue;
            Search(dir, shouldLog);
        }
     }

    public static void Zip(string path, bool shouldLog)
    {
        Console.WriteLine($"Zipping: {path}");
        string fullPath = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar);
        string zipPath = fullPath + ".zip";

        if (File.Exists(zipPath))
            File.Delete(zipPath);

        ZipFile.CreateFromDirectory(
            fullPath,
            zipPath,
            CompressionLevel.Optimal,
            includeBaseDirectory: true);

        if (shouldLog)
            Console.WriteLine($"Created {zipPath}");
    }
}