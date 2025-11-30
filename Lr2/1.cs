using System;

public class Rectangle
{
    private double side1;
    private double side2;

    public Rectangle(double side1, double side2)
    {
        this.side1 = side1;
        this.side2 = side2;
    }

    public double CalculateArea()
    {
        return side1 * side2;
    }

    public double CalculatePerimeter()
    {
        return 2 * (side1 + side2);
    }

    public double Area
    {
        get { return CalculateArea(); }
    }

    public double Perimeter
    {
        get { return CalculatePerimeter(); }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Введіть довжину першої сторони прямокутника:");
            double side1 = GetPositiveDoubleFromConsole();

            Console.WriteLine("Введіть довжину другої сторони прямокутника:");
            double side2 = GetPositiveDoubleFromConsole();

            Rectangle rectangle = new Rectangle(side1, side2);

            Console.WriteLine("\nРезультати розрахунків:");
            Console.WriteLine($"Площа прямокутника: {rectangle.Area:F2}");
            Console.WriteLine($"Периметр прямокутника: {rectangle.Perimeter:F2}");

            Console.WriteLine("\nДемонстрація роботи властивостей:");
            Console.WriteLine($"Властивість Area: {rectangle.Area:F2}");
            Console.WriteLine($"Властивість Perimeter: {rectangle.Perimeter:F2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }

        Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }

    private static double GetPositiveDoubleFromConsole()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (double.TryParse(input, out double result) && result > 0)
            {
                return result;
            }
            Console.WriteLine("Помилка! Будь ласка, введіть коректне додатне число:");
        }
    }
}