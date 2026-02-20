using System;
public class Calculator
{
    public int Add(int a, int b)
    {
        return a+b;
    }
    public double Add(double a, double b)
    {
        return a+b;
    }
    public int Add(int a, int b, int c)
    {
        return a+b+c;
    }
    public int Add(params int[] numbers)
    {
        int sum=0;
        foreach (int n in numbers)
        {
            sum += n;
        }
        return sum;
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        Calculator casio = new Calculator();
        Console.Write("Enter two integers: ");
        int a1 = int.Parse(Console.ReadLine());
        //int b1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Sum: "+ casio.Add(a1, b1));
        Console.Write("Enter two doubles: ");
        double c1 = double.Parse(Console.ReadLine());
        double d1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Sum: " + casio.Add(c1, d1));
        Console.Write("Enter three integers: ");
        int e1 = int.Parse(Console.ReadLine());
        int f1 = int.Parse(Console.ReadLine());
        int g1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Sum: " + casio.Add(e1, f1, g1));
        Console.WriteLine("Enter multiple integers: ");
        string[] input = Console.ReadLine().Split(' ');
        int[] numbers = Array.ConvertAll(input, int.Parse);
        Console.WriteLine("Sum: " + casio.Add(numbers));
    }
}