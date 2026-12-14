using System;

namespace Task_1_1
{

    internal static class Program
    {
        static void Main(string[] args)
        {
            const double a = 2;
            const double b = 1;
            const double c = 3;

            double x = GetNumber("Введите x = ");

            double y = GetResult(a, b, c, x);

            Console.WriteLine($"x = {x}; y = {y}");
         }

        static double GetNumber(string message = "")
        {
            Console.Write(message);
            string input = Console.ReadLine();
    
            return double.Parse(input);
        }

        static double GetResult(double a, double b, double c, double x)
        {
            return (a * Math.Abs(x * x * x) + 5.0 / 2.0 * b * Math.Sqrt(x * x + 1)) /
            (c + Math.Sin(x) * Math.Cos(x));
        }
    }
}
