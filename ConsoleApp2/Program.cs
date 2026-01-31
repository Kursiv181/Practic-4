using System;

// Пользовательское исключение
class InvalidFunctionArgumentException : Exception
{
    public double InvalidValue { get; }

    public InvalidFunctionArgumentException(string message, double value)
        : base(message)
    {
        InvalidValue = value;
    }
}

class CustomExceptionsDemo
{
    static double SafeCalculate(double x)
    {
        // Проверка аргументов
        if (x < 0)
            throw new InvalidFunctionArgumentException(
                "Аргумент не может быть отрицательным", x);

        if (Math.Abs(x) < 0.001)
            throw new InvalidFunctionArgumentException(
                "Аргумент слишком близок к нулю", x);

        return Math.Log(x) / Math.Sqrt(x);
    }

    static void Main()
    {
        Console.WriteLine("=== Демонстрация пользовательских исключений ===");

        double[] testValues = { -5, 0.0005, 1, 2, 10 };

        foreach (double x in testValues)
        {
            try
            {
                double result = SafeCalculate(x);
                Console.WriteLine($"f({x}) = {result:F6}");
            }
            catch (InvalidFunctionArgumentException ex)
            {
                Console.WriteLine($"Ошибка для x={ex.InvalidValue}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Общая ошибка: {ex.Message}");
            }
        }
    }
}
