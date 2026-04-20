using System.Linq.Expressions;

namespace Testbed;
partial class Program
{
    static void lsFiles(string[] args)
    {
        string path = "."; //The current directory by default
        // path provided by the user
        if (args.Length > 0)
        {
            path = args[0];
        }

    try
        {
            string[] files = Directory.GetFiles(path);
            string[] directories = Directory.GetDirectories(path);

            //Show text in blue color
            foreach (string dir in directories)
            {
                string dirName = Path.GetFileName(dir);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine(dirName + "/");
            }

        //Show files in default color
        Console.ResetColor();
        foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                Console.WriteLine(fileName);
            }

        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }
         
    } 

}