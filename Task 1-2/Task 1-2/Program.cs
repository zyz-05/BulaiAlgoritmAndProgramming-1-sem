namespace Task_1_2
{
    class Program
    {
        // Подпрограмма для ввода вещественного числа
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
            // Оглавление
            Console.WriteLine("=== Вычисление суммы, разности, произведения и частного ===");

            // Ввод данных
            double x = ReadDouble("Введите x: ");
            double y = ReadDouble("Введите y: ");

            // Вычисления
            double sum = x + y;
            double diff = x - y;
            double prod = x * y;

            // Вывод результатов
            Console.WriteLine();
            Console.WriteLine($"x = {x}");
            Console.WriteLine($"y = {y}");
            Console.WriteLine($"Сумма:       x + y = {sum}");
            Console.WriteLine($"Разность:    x - y = {diff}");
            Console.WriteLine($"Произведение: x * y = {prod}");

            // Проверка деления на ноль
            if (y == 0)
            {
                Console.WriteLine("Частное:     x / y — делить на ноль нельзя");
            }
            else
            {
                double quot = x / y;
                Console.WriteLine($"Частное:     x / y = {quot}");
            }
        }
    }
}