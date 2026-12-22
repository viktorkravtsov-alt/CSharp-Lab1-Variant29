using System;

namespace Progression
{
    class Program
    {
        static void Main()
        {
            var a = new ArithmeticProgression(2, 3);
            var b = new ArithmeticProgression(5, -1);

            Console.WriteLine("A = " + a);
            Console.WriteLine("B = " + b);

            Console.WriteLine("A + B = " + a.Add(b));
            Console.WriteLine("A - B = " + a.Subtract(b));

            Console.WriteLine("A * 2 = " + a.Multiply(2));
            Console.WriteLine("A + 5 = " + a.AddNumber(5));

            Console.WriteLine("a5 = " + a.GetTerm(5));
            Console.WriteLine("S5 = " + a.Sum(5));
        }
    }
}
