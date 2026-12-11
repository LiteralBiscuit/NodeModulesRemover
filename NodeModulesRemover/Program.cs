namespace NodeModulesRemover;
using System.CommandLine;
internal class Program
{
    static void Main(string[] args)
    {
        Option<bool> logOption = new Option<bool>("--log")
        {
            Description = "Log shit"
        };

        Option<string> locationOption = new Option<string>("--locatation")
        {
            Description = "Set éocation of program"
        };
    }
}
