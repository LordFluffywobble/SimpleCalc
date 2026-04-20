using System;
using System.Linq;
using System.IO;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.X509Certificates;

namespace Testbed;

partial class Program
{
    static void Main(string[] args)
    {
        // double input = double.Parse(Console.ReadLine());
        // Console.WriteLine($"The sum is: {sum(input)}");
        // Console.WriteLine($"The square of {input} is: {squared(input)}");
        // Console.WriteLine($"The area of the circle is {cArea(input)}");
        // Console.WriteLine($"The hypotenuse of {input} and {input} is:  {pyt(input)}");

        // Console.WriteLine( input * input);;
        Kalk myCalk = new ();
        myCalk.Menu();
    }

//Lambda fun
//    static Func<double, double> sum = x => x + x;
//    static Func<double, double> squared = x => x * x;
//    static Func<double, double> cArea = x => Math.PI * x;
//    static Func<double, double> pyt = x => Math.Sqrt(sum(squared(x)));
}
