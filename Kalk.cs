

using System.IO.Pipelines;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace Testbed;

public class Kalk()
{
    private string op = "+, -, / eller *";
    private double x = 0;
    private double y = 0;
    public void Menu()
    {
        Fstage();
        
        
        Console.Write("Enter the first number: ");
        double.TryParse(Console.ReadLine(), out x);
        
        Console.Write("Enter the first number: ");
        double.TryParse(Console.ReadLine(), out y);

        Console.WriteLine(result);

    }
    string result => op switch
    {
        "+" => $"The sum of {x} plus {y} is: {x + y}",
        "-" => $"The differential of {x} minus {y} is: { x - y}",
        "/" => $"The quotient of {x} divided by {y} is: {x / y}",
        "*" => $"The Product of {x} times {y} is: {x * y}",
         _  => "Wrong operation"
    };


    string? Fstage()
    {
        Console.Write($"Enter the action you wish to do, current option is: ");
        
        ConsoleColor defaultC = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(op);
        Console.ForegroundColor = defaultC;
        
        return op = Console.ReadLine();      
    }


    // public double Actions()
    // {
    //     Func<double, double> sum = x => x + y;

    // }

    
}
