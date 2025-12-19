using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите целое число:");
        int number = int.Parse(Console.ReadLine());

        Console.WriteLine("\n=== Задача 1: Проверка вхождения цифры ===");
        Console.WriteLine("Введите цифру для проверки (0-9):");
        int digit = int.Parse(Console.ReadLine());

        bool containsDigit = ContainsDigit(number, digit);
        Console.WriteLine($"Цифра {digit} {(containsDigit ? "входит" : "не входит")} в запись числа {number}");

        Console.WriteLine("\n=== Задача 2: Число с обратным порядком цифр ===");
        int reversedNumber = ReverseNumber(number);
        Console.WriteLine($"Исходное число: {number}");
        Console.WriteLine($"Число с обратным порядком цифр: {reversedNumber}");

        Console.WriteLine("\n=== Задача 3: Проверка на число Фибоначчи ===");
        bool isFibonacci = IsFibonacci(number);
        Console.WriteLine($"Число {number} {(isFibonacci ? "является" : "не является")} числом Фибоначчи");
    }

    // Задача 1: Проверка вхождения цифры в число
    static bool ContainsDigit(int number, int digit)
    {
        if (digit < 0 || digit > 9)
        {
            Console.WriteLine("Ошибка: цифра должна быть от 0 до 9");
            return false;
        }

        // Обрабатываем случай, когда число равно 0
        if (number == 0)
        {
            return digit == 0;
        }

        // Работаем с абсолютным значением числа
        int absNumber = Math.Abs(number);

        while (absNumber > 0)
        {
            if (absNumber % 10 == digit)
            {
                return true;
            }
            absNumber /= 10;
        }

        return false;
    }

    // Задача 2: Формирование числа с обратным порядком цифр
    static int ReverseNumber(int number)
    {
        // Сохраняем знак числа
        int sign = Math.Sign(number);
        int absNumber = Math.Abs(number);

        // Обрабатываем случай, когда число равно 0
        if (absNumber == 0)
        {
            return 0;
        }

        int reversed = 0;

        while (absNumber > 0)
        {
            int lastDigit = absNumber % 10;
            reversed = reversed * 10 + lastDigit;
            absNumber /= 10;
        }

        // Возвращаем число с учетом знака
        return sign * reversed;
    }

    // Задача 3: Проверка, является ли число числом Фибоначчи
    static bool IsFibonacci(int number)
    {
        if (number < 0)
        {
            return false; // Отрицательные числа не могут быть числами Фибоначчи
        }

        // Первые два числа Фибоначчи
        if (number == 0 || number == 1)
        {
            return true;
        }

        // Генерируем числа Фибоначчи, пока не превысим заданное число
        int a = 0;
        int b = 1;

        while (true)
        {
            int next = a + b;

            if (next == number)
            {
                return true;
            }
            else if (next > number)
            {
                return false;
            }

            a = b;
            b = next;
        }
    }
}