using System;

class Program
{
    static double Calc(double a, double b)
    {
        return (Math.Sqrt(a) + a) / (Math.Sqrt(b) + b);
    }

    static void Main()
    {
        double x = Calc(5, 7) + Calc(12, 8) + Calc(19, 2);
        Console.WriteLine("x = " + x);
    }
}
