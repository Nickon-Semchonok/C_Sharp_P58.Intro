using System;
using System.Text;

namespace C_Sharp_P58
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("Платформа Microsoft .NET та мова програмування C#");

            new Intro.Task1().Run();
            Console.WriteLine("\n=====================\n");
            new Intro.Task2().Run();
            Console.WriteLine("\n=====================\n");
            new Intro.Task3().Run();
            Console.WriteLine("\n=====================\n");
            new Intro.Task4().Run();
            Console.WriteLine("\n=====================\n");
            new Intro.Task5().Run();
            Console.WriteLine("\n=====================\n");
            new Intro.Task6().Run();
            Console.WriteLine("\n=====================\n");
            new Intro.Task7().Run();
            Console.WriteLine("\n=====================\n");
            new Intro.Task8().Run();
            Console.WriteLine("\n=====================\n");
            new Intro.Task9().Run();
        }
    }
}