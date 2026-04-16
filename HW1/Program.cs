
using System;

namespace HW;

class Program
{
    static void Main()
    {
        // Задача 1 
        Console.WriteLine(" Задача 1 ");
        Console.Write("Введите A: ");
        int A1 = int.Parse(Console.ReadLine());
        Console.Write("Введите B: ");
        int B1 = int.Parse(Console.ReadLine());
        Console.Write("Введите C: ");
        int C1 = int.Parse(Console.ReadLine());
        if (C1 > A1 || C1 > B1)
            Console.WriteLine("Квадрат не помещается.");
        else
        {
            int sq = (A1 / C1) * (B1 / C1);
            Console.WriteLine($"Квадратов: {sq}, свободная площадь: {A1 * B1 - sq * C1 * C1}");
        }
        Console.WriteLine("Нажмите любую клавишу для продолжения..."); Console.ReadKey(); Console.Clear();



        // Задача 2 
        Console.WriteLine(" Задача 2 ");
        Console.Write("Введите процент P (0<P<25): "); double P = double.Parse(Console.ReadLine());
        double S = 10000; int K = 0;
        while (S <= 11000) { S += S * P / 100; K++; }
        Console.WriteLine($"Месяцев: {K}, сумма: {S:F2}");
        Console.WriteLine("Нажмите любую клавишу..."); Console.ReadKey(); Console.Clear();

        //  Задача 3 
        Console.WriteLine(" Задача 3 ");
        Console.Write("Введите A (целое, меньше B): "); int A3 = int.Parse(Console.ReadLine());
        Console.Write("Введите B (целое, больше A): "); int B3 = int.Parse(Console.ReadLine());
        if (A3 >= B3)
        {
            Console.WriteLine("Ошибка: A должно быть меньше B");
        }
        else
        {
            for (int i = A3; i <= B3; i++)
            {
                for (int j = 0; j < i; j++) Console.Write(i + " ");
                Console.WriteLine();
            }
        }
        Console.WriteLine("Нажмите любую клавишу..."); Console.ReadKey(); Console.Clear();

        // Задача 4 
        Console.WriteLine("Задача 4 ");
        Console.Write("Введите целое положительное число N: "); int N = int.Parse(Console.ReadLine());
        int rev = 0, temp = N;
        while (temp > 0) { rev = rev * 10 + temp % 10; temp /= 10; }
        Console.WriteLine($"Перевёртыш: {rev}");
        Console.WriteLine("Готово. Нажмите любую клавишу для выхода.");
        Console.ReadKey();
    }
}
