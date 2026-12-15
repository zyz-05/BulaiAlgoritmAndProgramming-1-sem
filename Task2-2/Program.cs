namespace Task2_2
{
    class Program
    {
        /// запрашивает вещественное число с проверкой через TryParse
        /// "prompt" nекст приглашения
        /// введённое число
        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Введите корректное число.");
                    continue;
                }

                return value;
            }
        }

        /// проверяет, могут ли три числа быть сторонами треугольника
        /// возвращает код результата:
        /// 0 — не треугольник (нарушено неравенство),
        /// 1 — треугольник существует,
        /// 2 — вырожденный случай (сумма двух равна третьей),
        /// 3 — не положительные длины.
        static int CheckTriangle(double a, double b, double c)
        {
            // ОДЗ: стороны должны быть положительными
            if (a <= 0 || b <= 0 || c <= 0)
                return 3;

            // проверка неравенства треугольника
            if (a + b > c && a + c > b && b + c > a)
                return 1;

            // граничный случай: сумма двух сторон равна третьей
            if (a + b == c || a + c == b || b + c == a)
                return 2;

            return 0;
        }

        /// выводит результат проверки в зависимости от кода
        static void PrintResult(int code)
        {
            switch (code)
            {
                case 0:
                    Console.WriteLine("Числа НЕ могут быть сторонами треугольника: нарушено неравенство треугольника.");
                    break;
                case 1:
                    Console.WriteLine("Числа МОГУТ быть сторонами треугольника.");
                    break;
                case 2:
                    Console.WriteLine("Вырожденный случай: сумма двух сторон равна третьей — треугольник с нулевой площадью.");
                    break;
                case 3:
                    Console.WriteLine("Длины сторон должны быть положительными (ОДЗ).");
                    break;
                default:
                    Console.WriteLine("Неизвестный код результата.");
                    break;
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Сумма любых двух сторон должна быть больше третьей.");
            Console.WriteLine();

            double a = ReadDouble("Введите сторону a: ");
            double b = ReadDouble("Введите сторону b: ");
            double c = ReadDouble("Введите сторону c: ");

            int code = CheckTriangle(a, b, c);

            Console.WriteLine();
            PrintResult(code);
        }
    }
}
