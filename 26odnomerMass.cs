using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        // Чтобы числа с точкой/запятой вводились стабильно
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        double[] a = new double[n];

        Console.WriteLine($"Введите {n} вещественных чисел (через пробел или по одному в строке):");
        int filled = 0;
        while (filled < n)
        {
            string? line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                if (filled >= n) break;
                a[filled++] = double.Parse(p, CultureInfo.InvariantCulture);
            }
        }

        Console.Write("Введите Z: ");
        double z = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

        int замен = 0;
        for (int i = 0; i < n; i++)
        {
            if (a[i] > z)
            {
                a[i] = z;
                замен++;
            }
        }

        Console.WriteLine("Новый массив:");
        for (int i = 0; i < n; i++)
        {
            Console.Write(a[i].ToString("0.###", CultureInfo.InvariantCulture));
            if (i + 1 < n) Console.Write(" ");
        }
        Console.WriteLine();

        Console.WriteLine($"Количество замен: {замен}");
    }
}
