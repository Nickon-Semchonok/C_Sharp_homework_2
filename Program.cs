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

            new Types.PractTasks().Run();
        }
    }
}