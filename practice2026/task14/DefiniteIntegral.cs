using System;
using System.Threading;

namespace task14
{
    public static class DefiniteIntegral
    {
        private static readonly object _lock = new object();

        
        public static double Solve(double a, double b, Func<double, double> function, double step, int threadsNumber)
        {
            if (threadsNumber <= 0)
                throw new ArgumentException("Количество потоков должно быть больше 0", nameof(threadsNumber));

            if (step <= 0)
                throw new ArgumentException("Шаг должен быть больше 0", nameof(step));

            if (a >= b)
                throw new ArgumentException("Левая граница должна быть меньше правой", nameof(a));

            double totalResult = 0;
            double totalLength = b - a;
            double segmentLength = totalLength / threadsNumber;
            var threads = new Thread[threadsNumber];

            for (int i = 0; i < threadsNumber; i++)
            {
                double segmentStart = a + i * segmentLength;
                double segmentEnd = a + (i + 1) * segmentLength;

                
                if (i == threadsNumber - 1)
                    segmentEnd = b;

                threads[i] = new Thread(() =>
                {
                    double localResult = CalculateTrapezoidal(segmentStart, segmentEnd, function, step);
                    lock (_lock)
                    {
                        totalResult += localResult;
                    }
                });

                threads[i].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            return totalResult;
        }

       //однопоточная версия для таска 15
        public static double SolveSingleThread(double a, double b, Func<double, double> function, double step)
        {
            if (step <= 0)
                throw new ArgumentException("Шаг должен быть больше 0", nameof(step));

            if (a >= b)
                throw new ArgumentException("Левая граница должна быть меньше правой", nameof(a));

            double result = 0;
            double x = a;

            while (x < b)
            {
                double nextX = Math.Min(x + step, b);
                double y1 = function(x);
                double y2 = function(nextX);
                double h = nextX - x;
                result += (y1 + y2) / 2 * h;
                x = nextX;
            }

            return result;
        }

        private static double CalculateTrapezoidal(double a, double b, Func<double, double> function, double step)
        {
            if (a == b)
                return 0;

            int n = (int)Math.Ceiling((b - a) / step);
            double h = (b - a) / n;
            double sum = 0;

            for (int i = 1; i < n; i++)
            {
                double x = a + i * h;
                sum += function(x);
            }

            sum += (function(a) + function(b)) / 2;
            return sum * h;
        }
    }
}

