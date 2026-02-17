public struct Calculator
{
    public int Sum(int a, int b)
    {
        return a + b;
    }

    public int Sum(int a, int b, int c)
    {
        return a + b + c;
    }

    public double Sum(double a, double b)
    {
        return a + b;
    }

    public string Sum(string a, string b)
    {
        return a + b;
    }
}

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        int result1 = calc.Sum(5, 3);
        int result2 = calc.Sum(5, 3, 2);
        double result3 = calc.Sum(2.5, 3.7);
        string result4 = calc.Sum("Hello", " World");

        Console.WriteLine($"Sum: {result1}");
        Console.WriteLine($"Sum: {result2}");
        Console.WriteLine($"Sum: {result3}");
        Console.WriteLine($"Sum: {result4}");
    }
}