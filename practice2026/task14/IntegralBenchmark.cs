using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace task14
{
    public static class IntegralBenchmark
    {
        public static void RunBenchmark()
        {
            Console.WriteLine("=== ИССЛЕДОВАНИЕ ПРОИЗВОДИТЕЛЬНОСТИ ===\n");

            double a = -100;
            double b = 100;
            double sin(double x) => Math.Sin(x);
            double precision = 1e-4;

           
            Console.WriteLine("ШАГ 1: Поиск оптимального шага\n");

            double[] steps = { 1e-1, 1e-2, 1e-3, 1e-4, 1e-5, 1e-6 };
            int threadsForStepTest = 4;
            double optimalStep = 0;

            foreach (var step in steps)
            {
                var result = MeasureSolveTime(a, b, sin, step, threadsForStepTest);
                double error = Math.Abs(result.AverageResult);

                Console.WriteLine($"Шаг: {step:E2} | Время: {result.AverageTime:F2} мс | Ошибка: {error:E4}");

                if (error <= precision)
                {
                    optimalStep = step;
                    Console.WriteLine($" Оптимальный шаг: {step:E2}\n");
                    break;
                }
            }

            if (optimalStep == 0)
            {
                optimalStep = steps.Last();
                Console.WriteLine($"Ни один шаг не дал нужной точности, выбран максимальный: {optimalStep:E2}\n");
            }

            Console.WriteLine("\nШАГ 2: Поиск оптимального числа потоков\n");

            int[] threadCounts = { 1, 2, 4, 8, 16, 32, 64 };
            var results = new List<(int Threads, double TimeMs)>();

            foreach (var threads in threadCounts)
            {
                var result = MeasureSolveTime(a, b, sin, optimalStep, threads);
                results.Add((threads, result.AverageTime));
                Console.WriteLine($"Потоков: {threads,2} | Время: {result.AverageTime:F2} мс");
            }

            var optimal = results.OrderBy(r => r.TimeMs).First();
            Console.WriteLine($"\n Оптимальное число потоков: {optimal.Threads} (время: {optimal.TimeMs:F2} мс)");

          
            Console.WriteLine("\nШАГ 3: Сравнение с однопоточной версией\n");

            var singleResult = MeasureSingleThread(a, b, sin, optimalStep);
            var multiResult = MeasureSolveTime(a, b, sin, optimalStep, optimal.Threads);

            double speedup = singleResult.AverageTime / multiResult.AverageTime;
            double percent = (speedup - 1) * 100;

            Console.WriteLine($"Однопоточная версия: {singleResult.AverageTime:F2} мс");
            Console.WriteLine($"Многопоточная версия: {multiResult.AverageTime:F2} мс");
            Console.WriteLine($"Ускорение: {speedup:F2}x ({percent:F1}%)");

           
            string report = $@"
=== ОТЧЕТ ПО ИССЛЕДОВАНИЮ ===

Функция: sin(x)
Отрезок: [-100, 100]
Точность: {precision:E2}

1. Оптимальный шаг: {optimalStep:E2}
   (минимальный шаг, обеспечивающий точность {precision:E2})

2. Оптимальное число потоков: {optimal.Threads}
   Время выполнения: {optimal.TimeMs:F2} мс

3. Сравнение с однопоточной версией:
   Однопоточная (без потоков): {singleResult.AverageTime:F2} мс
   Многопоточная: {multiResult.AverageTime:F2} мс
   Ускорение: {speedup:F2}x ({percent:F1}%)

4. Вывод:
   Многопоточная версия {(percent >= 15 ? "ЭФФЕКТИВНА ✅" : "НЕЭФФЕКТИВНА ❌")}
   Разница: {percent:F1}%
   {(percent >= 15 ? "Критерий 15% выполнен" : "❌ Критерий 15% НЕ выполнен")}
";

            File.WriteAllText("benchmark_report.txt", report);
            Console.WriteLine("\n Отчёт сохранён в benchmark_report.txt");

            
            string csv = "Threads,TimeMs\n";
            foreach (var r in results)
            {
                csv += $"{r.Threads},{r.TimeMs:F3}\n";
            }
            File.WriteAllText("benchmark_data.csv", csv);
            Console.WriteLine("Данные сохранены в benchmark_data.csv");

        
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("СВОДКА РЕЗУЛЬТАТОВ");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"Оптимальный шаг:    {optimalStep:E2}");
            Console.WriteLine($"Оптимальное потоков: {optimal.Threads}");
            Console.WriteLine($"Время:              {optimal.TimeMs:F2} мс");
            Console.WriteLine($"Ускорение:          {speedup:F2}x ({percent:F1}%)");
            Console.WriteLine($"Статус:             {(percent >= 15 ? "✅ ЭФФЕКТИВНО" : "❌ НЕЭФФЕКТИВНО")}");
            Console.WriteLine(new string('=', 50));
        }

        private static (double AverageTime, double AverageResult) MeasureSolveTime(
            double a, double b, Func<double, double> function, double step, int threads)
        {
            int iterations = 5;
            var times = new List<double>();
            var results = new List<double>();

            for (int i = 0; i < iterations; i++)
            {
                var sw = Stopwatch.StartNew();
                double result = DefiniteIntegral.Solve(a, b, function, step, threads);
                sw.Stop();

                times.Add(sw.Elapsed.TotalMilliseconds);
                results.Add(result);
            }

            return (times.Average(), results.Average());
        }

        private static (double AverageTime, double AverageResult) MeasureSingleThread(
            double a, double b, Func<double, double> function, double step)
        {
            int iterations = 5;
            var times = new List<double>();
            var results = new List<double>();

            for (int i = 0; i < iterations; i++)
            {
                var sw = Stopwatch.StartNew();
                double result = DefiniteIntegral.SolveSingleThread(a, b, function, step);
                sw.Stop();

                times.Add(sw.Elapsed.TotalMilliseconds);
                results.Add(result);
            }

            return (times.Average(), results.Average());
        }
    }
}

