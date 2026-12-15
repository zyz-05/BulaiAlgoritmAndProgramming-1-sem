using System;

namespace Task_1_3
{
    class Program
    {
        static double ReadDouble(string prompt)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out value))
                    return value;
            }
        }


        static void Main(string[] args)
        {
            Console.WriteLine("=== Изменение температуры при остывании ===");

            // Ввод данных
            double m = ReadDouble("Введите массу тела m (кг): ");
            double Q = ReadDouble("Введите количество теплоты Q (Дж): ");
            double c = ReadDouble("Введите удельную теплоёмкость c (Дж/(кг·°C)): ");

            // Проверка корректности исходных данных
            if (m <= 0 || c <= 0 || Q < 0)
            {
                Console.WriteLine("Масса и теплоёмкость должны быть больше нуля, Q — неотрицательным.");
                Console.ReadKey();
                return;
            }

            // Вычисление изменения температуры
            double t = Q / (c * m);

            // Вывод результата
            Console.WriteLine();
            Console.WriteLine($"m = {m} кг");
            Console.WriteLine($"Q = {Q} Дж");
            Console.WriteLine($"c = {c} Дж/(кг·°C)");
            Console.WriteLine($"ΔT = Q / (c * m) = {t:F2} °C");
            Console.WriteLine($"Температура тела понизилась на {t:F2} °C.");
        }
    }
}