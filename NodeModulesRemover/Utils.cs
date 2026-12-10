namespace NodeModulesRemover;
internal static class Utils
{

    public static List<string> nodeModulesPaths = new List<string>();

    public static void DeleteNode(List<string> paths)
    {
        foreach (string path in paths)
        {
            Directory.Delete(path, true);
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

     public static void Search(string path)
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
                continue;
            }
            if (Path.GetFileName(dir) == ".git")
                continue;
            Search(dir);
        }
    }
}