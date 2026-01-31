using System;
using System.Numerics;

class BigIntAddition
{
    static void Main()
    {
        Console.WriteLine("=== Программа сложения больших целых чисел ===");

        try
        {
            Console.Write("Введите первое число: ");
            string input1 = Console.ReadLine();

            Console.Write("Введите второе число: ");
            string input2 = Console.ReadLine();

            // Проверка на пустоту
            if (string.IsNullOrWhiteSpace(input1) || string.IsNullOrWhiteSpace(input2))
            {
                throw new ArgumentException("Введена пустая строка.");
            }

            // Парсинг больших чисел
            BigInteger num1 = BigInteger.Parse(input1);
            BigInteger num2 = BigInteger.Parse(input2);

            // Выполнение сложения
            BigInteger result = num1 + num2;

            Console.WriteLine($"\nРезультат сложения:");
            Console.WriteLine($"{num1} + {num2} = {result}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: Введены некорректные данные. Введите целое число.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Ошибка: Число превышает допустимые пределы.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nРабота программы завершена.");
        }
    }
}