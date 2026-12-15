namespace Task2_1
{
    public enum FigureType
    {
        /// площадь прямоугольника по сторонам
        Rectangle = 1,

        /// площадь треугольника по стороне и высоте
        Triangle = 2
    }

    class Program
    {

        /// запрашивает у пользователя вещественное число и проверяет корректность ввода.
        /// "prompt" текст приглашения к вводу
        /// "mustBePositive" если true, значение должно быть строго больше нуля
        /// введённое вещественное число
        static double ReadDouble(string prompt, bool mustBePositive = true)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Ошибка: введите корректное вещественное число.");
                    continue;
                }

                if (mustBePositive && value <= 0)
                {
                    Console.WriteLine("Ошибка: значение должно быть больше нуля.");
                    continue;
                }

                return value;
            }
        }

        /// запрашивает у пользователя выбор фигуры и возвращает соответствующий элемент перечисления
        /// выбранный тип фигуры
        static FigureType ReadFigureType()
        {
            while (true)
            {
                Console.WriteLine("Выберите, что вычислить:");
                Console.WriteLine("  1 — площадь прямоугольника по сторонам");
                Console.WriteLine("  2 — площадь треугольника по стороне и высоте");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) &&
                    Enum.IsDefined(typeof(FigureType), choice))
                {
                    return (FigureType)choice;
                }

                Console.WriteLine("Ошибка: введите 1 или 2.");
            }
        }

        /// вычисляет площадь прямоугольника по двум сторонам
        /// "a" первая сторона прямоугольника
        /// "b" вторая сторона прямоугольника
        /// площадь прямоугольника
        static double RectangleArea(double a, double b)
        {
            return a * b;
        }

        /// вычисляет площадь треугольника по стороне и высоте, проведённой к этой стороне
        /// "a" сторона треугольника
        /// "h" высота, проведённая к стороне a
        /// площадь треугольника
        static double TriangleArea(double a, double h)
        {
            return 0.5 * a * h;
        }

        /// аыводит результат вычисления на экран
        /// "figure" тип фигуры
        /// "area" вычисленная площадь
        static void PrintResult(FigureType figure, double area)
        {
            string name = figure == FigureType.Rectangle
                ? "прямоугольника"
                : "треугольника";

            Console.WriteLine();
            Console.WriteLine($"Площадь {name}: {area:F4}");
        }

        static void Main(string[] args)
        {
            FigureType figure = ReadFigureType();
            double area;

            switch (figure)
            {
                case FigureType.Rectangle:
                    double a = ReadDouble("Введите сторону a: ");
                    double b = ReadDouble("Введите сторону b: ");
                    area = RectangleArea(a, b);
                    break;

                case FigureType.Triangle:
                    double side = ReadDouble("Введите сторону a: ");
                    double height = ReadDouble("Введите высоту h, проведённую к стороне a: ");
                    area = TriangleArea(side, height);
                    break;

                default:
                    Console.WriteLine("Неизвестный тип фигуры.");
                    Console.ReadKey();
                    return;
            }

            PrintResult(figure, area);
        }
    }
}