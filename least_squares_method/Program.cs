using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        //вихідні дані (x = рік, y = значення)
        var dataPoints = new List<Tuple<double, double>>
        {
            new Tuple<double, double>(2019, 100),
            new Tuple<double, double>(2020, 110),
            new Tuple<double, double>(2021, 125),
            new Tuple<double, double>(2022, 140)
        };

        int n = dataPoints.Count;

        //розрахунок сум
        double sumX = dataPoints.Sum(p => p.Item1);
        double sumY = dataPoints.Sum(p => p.Item2);
        double sumXY = dataPoints.Sum(p => p.Item1 * p.Item2);
        double sumX2 = dataPoints.Sum(p => p.Item1 * p.Item1);

        //вивід вихідних даних
        Console.WriteLine("Вихідні дані (x, y):");
        foreach (var p in dataPoints)
            Console.WriteLine($"x = {p.Item1}, y = {p.Item2}");
        Console.WriteLine();

        //вивід проміжних сум
        Console.WriteLine($"n     = {n}");
        Console.WriteLine($"Σx    = {sumX}");
        Console.WriteLine($"Σy    = {sumY}");
        Console.WriteLine($"Σxy   = {sumXY}");
        Console.WriteLine($"Σx²   = {sumX2}");
        Console.WriteLine();

        //коефіцієнти прямої y = a + b*x
        double b = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
        double a = (sumY - b * sumX) / n;

        Console.WriteLine("Формули:");
        Console.WriteLine("b = (n*Σxy - Σx*Σy) / (n*Σx² - (Σx)²)");
        Console.WriteLine("a = (Σy - b*Σx) / n");
        Console.WriteLine();

        Console.WriteLine($"b = {b:F4}");
        Console.WriteLine($"a = {a:F4}");
        Console.WriteLine();

        Console.WriteLine($"Рівняння регресії: y = {a:F2} + {b:F2}*x");
        Console.WriteLine();

        //прогноз на 2025 рік
        double futureX = 2025;
        double forecast = a + b * futureX;
        Console.WriteLine($"Прогноз на {futureX}: {forecast:F2}");

        Console.ReadLine();
    }
}