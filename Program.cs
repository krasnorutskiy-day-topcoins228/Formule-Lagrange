using System;
using System.Globalization;

class Program
{
    static double[] Basis(double[] xs, double x) // значения ℓᵢ в точке x
    {
        double[] li = new double[xs.Length];
        for (int i = 0; i < xs.Length; i++)
        {
            li[i] = 1;
            for (int j = 0; j < xs.Length; j++)
                if (j != i) // свой узел пропускается
                    li[i] *= (x - xs[j]) / (xs[i] - xs[j]);
        }
        return li;
    }

    static double Lagrange(double[] xs, double[] ys, double x) // сборка P(x)
    {
        double[] li = Basis(xs, x);
        double p = 0;
        for (int i = 0; i < xs.Length; i++)
            p += ys[i] * li[i];
        return p;
    }

    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        // === Часть 1. Программа Lagrange ===
        Console.WriteLine("=== Часть 1 ===");

        // 1. Прогон на заданной таблице
        double[] xs1 = { 1, 2, 4 };
        double[] ys1 = { 3.5, 4.6, 6.7 };

        double[] basisAt3 = Basis(xs1, 3);
        double basisSum = 0;
        Console.WriteLine("1. Базисные значения в точке x = 3:");
        for (int i = 0; i < basisAt3.Length; i++)
        {
            Console.WriteLine($"   l_{i}(3) = {basisAt3[i]:F6}");
            basisSum += basisAt3[i];
        }
        Console.WriteLine($"   Сумма базисных значений: {basisSum:F6}");
        Console.WriteLine($"   P(3) = {Lagrange(xs1, ys1, 3):F4}\n");

        // 2. Проверка совпадения в узлах
        Console.WriteLine("2. Проверка совпадения в узлах (P(xs[i]) - ys[i]):");
        for (int i = 0; i < xs1.Length; i++)
        {
            double diff = Lagrange(xs1, ys1, xs1[i]) - ys1[i];
            Console.WriteLine($"   x = {xs1[i]}: разность = {diff:E2}");
        }
        Console.WriteLine();

        // 3. Парабола y = x^2
        double[] xsPara = { 2, 3, 5 };
        double[] ysPara = { 4, 9, 25 };
        double[] testPointsPara = { 2.5, 3.8, 4.4 };
        Console.WriteLine("3. Парабола (узлы 2, 3, 5; значения 4, 9, 25):");
        foreach (double x in testPointsPara)
        {
            double p = Lagrange(xsPara, ysPara, x);
            double exact = x * x;
            Console.WriteLine($"   x = {x:F1}: P(x) = {p:F6}, x^2 = {exact:F6}, |P(x) - x^2| = {Math.Abs(p - exact):E2}");
        }
        Console.WriteLine();

        // === Часть 2. Эксперименты за компьютером ===
        Console.WriteLine("=== Часть 2 ===");

        // 1. Четвёртая точка
        double[] xs4 = { 1, 2, 4, 6 };
        double[] ys4 = { 3.5, 4.6, 6.7, 9.8 };
        double[] comparePoints = { 1.5, 2.5, 3.0, 3.5, 5.0 };

        Console.WriteLine("1. Сравнение P по 3 узлам (1, 2, 4) и 4 узлам (1, 2, 4, 6):");
        foreach (double x in comparePoints)
        {
            double p3 = Lagrange(xs1, ys1, x);
            double p4 = Lagrange(xs4, ys4, x);
            Console.WriteLine($"   x = {x,4:F1}: P3 = {p3:F4}, P4 = {p4:F4}, разница = {p4 - p3:+0.0000;-0.0000;0.0000}");
        }
        Console.WriteLine();

        /*
         * Комментарий к эксперименту с четвёртой точкой:
         * Добавление четвёртого узла (6; 9.8) не меняет значения многочлена в старых узлах (1, 2, 4),
         * но слегка сдвигает оценки между ними (например, в x = 3 с 5.6667 до 5.6100,
         * в x = 1.5 с 4.0542 до 4.0719, в x = 3.5 с 6.1875 до 6.1344), так как степень многочлена
         * возрастает с 2 (парабола) до 3 (кубическая кривая).
         * В точке x = 5 наблюдается большой разрыв (7.7000 против 8.0400): для таблицы из трёх узлов
         * (1, 2, 4) точка x = 5 находится за пределами таблицы — это экстраполяция, где погрешность
         * не контролируется; с добавлением узла 6 точка x = 5 попадает внутрь таблицы и становится
         * задачей интерполяции.
         */

        // 2 и 3. Погрешность между узлами для sin(x) (3 и 4 узла)
        double[] sinXs3 = { 0.0, 0.5, 1.0 };
        double[] sinYs3 = new double[sinXs3.Length];
        for (int i = 0; i < sinXs3.Length; i++)
            sinYs3[i] = Math.Sin(sinXs3[i]);

        double[] sinXs4 = { 0.0, 0.5, 1.0, 1.5 };
        double[] sinYs4 = new double[sinXs4.Length];
        for (int i = 0; i < sinXs4.Length; i++)
            sinYs4[i] = Math.Sin(sinXs4[i]);

        Console.WriteLine("2-3. Погрешность |P(x) - sin(x)| на сетке с шагом 0.1:");
        Console.WriteLine("   x     | 3 узла    | 4 узла");
        Console.WriteLine("   ------+-----------+----------");

        double maxErr3 = 0;
        double maxErr4 = 0;

        for (int k = 0; k <= 15; k++)
        {
            double x = Math.Round(k * 0.1, 1);
            double err3 = Math.Abs(Lagrange(sinXs3, sinYs3, x) - Math.Sin(x));
            double err4 = Math.Abs(Lagrange(sinXs4, sinYs4, x) - Math.Sin(x));

            if (x <= 1.0)
            {
                if (err3 > maxErr3) maxErr3 = err3;
                if (err4 > maxErr4) maxErr4 = err4;
            }

            Console.WriteLine($"   {x,4:F1}  | {err3:F5}   | {err4:F5}");
        }

        Console.WriteLine($"\n   Максимум ошибки на [0; 1]: 3 узла = {maxErr3:F5}, 4 узла = {maxErr4:F5}");
    }
}
