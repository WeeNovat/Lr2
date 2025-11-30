using System;

// Клас Point для представлення точки
public class Point
{
    private double x;
    private double y;
    private string name;

    // Власний конструктор
    public Point(double x, double y, string name)
    {
        this.x = x;
        this.y = y;
        this.name = name;
    }

    // Властивості з методом доступу get
    public double X
    {
        get { return x; }
    }

    public double Y
    {
        get { return y; }
    }

    public string Name
    {
        get { return name; }
    }
}

// Клас Figure для представлення багатокутника
public class Figure
{
    private Point[] points;
    private string name;
    private double perimeter;

    // Конструктори для 3-5 точок
    public Figure(Point point1, Point point2, Point point3)
    {
        points = new Point[] { point1, point2, point3 };
        name = "Трикутник";
        CalculatePerimeter();
    }

    public Figure(Point point1, Point point2, Point point3, Point point4)
    {
        points = new Point[] { point1, point2, point3, point4 };
        name = "Чотирикутник";
        CalculatePerimeter();
    }

    public Figure(Point point1, Point point2, Point point3, Point point4, Point point5)
    {
        points = new Point[] { point1, point2, point3, point4, point5 };
        name = "П'ятикутник";
        CalculatePerimeter();
    }

    // Метод для обчислення довжини сторони
    public double GetSideLength(Point A, Point B)
    {
        double deltaX = B.X - A.X;
        double deltaY = B.Y - A.Y;
        return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
    }

    // Метод для обчислення периметра
    public void CalculatePerimeter()
    {
        perimeter = 0;

        // Обчислюємо суму довжин всіх сторін
        for (int i = 0; i < points.Length; i++)
        {
            Point currentPoint = points[i];
            Point nextPoint = points[(i + 1) % points.Length]; // Замикаємо на першу точку

            double sideLength = GetSideLength(currentPoint, nextPoint);
            perimeter += sideLength;
        }
    }

    // Властивість для отримання периметра
    public double Perimeter
    {
        get { return perimeter; }
    }

    // Властивість для отримання назви
    public string Name
    {
        get { return name; }
    }

    // Метод для виведення інформації про фігуру
    public void DisplayInfo()
    {
        Console.WriteLine($"Фігура: {name}");
        Console.WriteLine($"Кількість вершин: {points.Length}");
        Console.WriteLine("Координати вершин:");

        for (int i = 0; i < points.Length; i++)
        {
            Console.WriteLine($"  {points[i].Name}({points[i].X:F1}, {points[i].Y:F1})");
        }

        Console.WriteLine($"Периметр: {perimeter:F2}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Демонстрація роботи класів Point та Figure");

            Point A = new Point(0, 0, "A");
            Point B = new Point(3, 0, "B");
            Point C = new Point(0, 4, "C");

            Figure triangle = new Figure(A, B, C);
            triangle.DisplayInfo();

            Console.WriteLine("\n" + new string('-', 40) + "\n");

            Point P1 = new Point(0, 0, "P1");
            Point P2 = new Point(4, 0, "P2");
            Point P3 = new Point(4, 3, "P3");
            Point P4 = new Point(0, 3, "P4");

            Figure rectangle = new Figure(P1, P2, P3, P4);
            rectangle.DisplayInfo();

            Console.WriteLine("\n" + new string('-', 40) + "\n");

            Point Q1 = new Point(0, 0, "Q1");
            Point Q2 = new Point(2, 0, "Q2");
            Point Q3 = new Point(3, 2, "Q3");
            Point Q4 = new Point(1, 4, "Q4");
            Point Q5 = new Point(-1, 2, "Q5");

            Figure pentagon = new Figure(Q1, Q2, Q3, Q4, Q5);
            pentagon.DisplayInfo();

            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("Створення власної фігури:");

            CreateCustomFigure();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }

        Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }

    private static void CreateCustomFigure()
    {
        try
        {
            Console.WriteLine("Скільки точок має фігура? (3, 4 або 5):");
            int pointCount = GetValidPointCount();

            Point[] points = new Point[pointCount];

            for (int i = 0; i < pointCount; i++)
            {
                Console.WriteLine($"\nТочка {i + 1}:");
                Console.Write("Введіть ім'я точки: ");
                string name = Console.ReadLine();

                Console.Write("Введіть координату X: ");
                double x = GetValidDouble();

                Console.Write("Введіть координату Y: ");
                double y = GetValidDouble();

                points[i] = new Point(x, y, name);
            }

            Figure customFigure;
            switch (pointCount)
            {
                case 3:
                    customFigure = new Figure(points[0], points[1], points[2]);
                    break;
                case 4:
                    customFigure = new Figure(points[0], points[1], points[2], points[3]);
                    break;
                case 5:
                    customFigure = new Figure(points[0], points[1], points[2], points[3], points[4]);
                    break;
                default:
                    throw new InvalidOperationException("Непідтримувана кількість точок");
            }

            Console.WriteLine("\nВаша фігура:");
            customFigure.DisplayInfo();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка при створенні фігури: {ex.Message}");
        }
    }

    private static int GetValidPointCount()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int result) && result >= 3 && result <= 5)
            {
                return result;
            }
            Console.WriteLine("Будь ласка, введіть 3, 4 або 5:");
        }
    }

    private static double GetValidDouble()
    {
        while (true)
        {
            if (double.TryParse(Console.ReadLine(), out double result))
            {
                return result;
            }
            Console.WriteLine("Будь ласка, введіть коректне число:");
        }
    }
}