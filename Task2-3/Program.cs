namespace Task2_3
{
    public enum PointPosition
    {
        /// точка строго внутри треугольника
        Inside = 1,

        /// точка на границе (стороне или вершине)
        OnBorder = 2,

        /// точка снаружи треугольника
        Outside = 3,

        /// треугольник вырожден (вершины на одной прямой)
        Degenerate = 4
    }

    class Program
    {
        /// безопасно читает вещественное число через TryParse
        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Ошибка: введите корректное число.");
                    continue;
                }

                if (double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Ошибка: число вне допустимого диапазона.");
                    continue;
                }

                return value;
            }
        }

        /// вычисляет косое произведение векторов (P1->P2) и (P1->P3)
        static double Cross(double x1, double y1,
                            double x2, double y2,
                            double x3, double y3)
        {
            return (x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1);
        }

        /// проверяет положение точки M относительно треугольника ABC
        static PointPosition CheckPosition(
            double xA, double yA,
            double xB, double yB,
            double xC, double yC,
            double xM, double yM)
        {
            /// 1. проверка вырожденности треугольника
            double area2 = Cross(xA, yA, xB, yB, xC, yC);
            if (Math.Abs(area2) < 1e-12)
                return PointPosition.Degenerate;

            /// 2. косые произведения для трёх сторон
            double d1 = Cross(xA, yA, xB, yB, xM, yM);
            double d2 = Cross(xB, yB, xC, yC, xM, yM);
            double d3 = Cross(xC, yC, xA, yA, xM, yM);

            /// 3. проверка границы (с допуском на погрешность)
            const double eps = 1e-9;
            bool onBorder =
                (Math.Abs(d1) < eps && d2 * d3 > 0) ||
                (Math.Abs(d2) < eps && d1 * d3 > 0) ||
                (Math.Abs(d3) < eps && d1 * d2 > 0);

            if (onBorder)
                return PointPosition.OnBorder;

            /// 4. проверка строгого внутреннего положения
            bool allPositive = d1 > eps && d2 > eps && d3 > eps;
            bool allNegative = d1 < -eps && d2 < -eps && d3 < -eps;

            if (allPositive || allNegative)
                return PointPosition.Inside;

            return PointPosition.Outside;
        }

        /// аыводит результат проверки
        static void PrintResult(PointPosition pos)
        {
            switch (pos)
            {
                case PointPosition.Inside:
                    Console.WriteLine("Точка M лежит ВНУТРИ треугольника.");
                    break;
                case PointPosition.OnBorder:
                    Console.WriteLine("Точка M лежит НА ГРАНИЦЕ треугольника.");
                    break;
                case PointPosition.Outside:
                    Console.WriteLine("Точка M лежит СНАРУЖИ треугольника.");
                    break;
                case PointPosition.Degenerate:
                    Console.WriteLine("Вершины лежат на одной прямой.");
                    break;
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine();

            double xA = ReadDouble("Введите xA: ");
            double yA = ReadDouble("Введите yA: ");
            double xB = ReadDouble("Введите xB: ");
            double yB = ReadDouble("Введите yB: ");
            double xC = ReadDouble("Введите xC: ");
            double yC = ReadDouble("Введите yC: ");
            double xM = ReadDouble("Введите xM: ");
            double yM = ReadDouble("Введите yM: ");

            PointPosition pos = CheckPosition(xA, yA, xB, yB, xC, yC, xM, yM);

            Console.WriteLine();
            PrintResult(pos);
        }
    }
}