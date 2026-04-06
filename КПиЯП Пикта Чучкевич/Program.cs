using System;
using System.Collections.Generic;
using System.Linq;

namespace PracticalWork0404
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Меню задач ===");
                Console.WriteLine("1. Диагональ матрицы");
                Console.WriteLine("2. Перемещение нулей");
                Console.WriteLine("3. Улитка (Snail)");
                Console.WriteLine("4. Система лайков");
                Console.WriteLine("5. Перестановка символов");
                Console.WriteLine("6. Маги (LINQ)");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите пункт: ");

                if (!int.TryParse(Console.ReadLine(), out int choice)) continue;
                if (choice == 0) break;

                RunTask(choice);

                Console.WriteLine("\nНажмите любую клавишу...");
                Console.ReadKey();
            }
        }

        static void RunTask(int taskNumber)
        {
            switch (taskNumber)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 4: Task4(); break;
                case 5: Task5(); break;
                case 6: Task6(); break;
                default: Console.WriteLine("Неверный пункт."); break;
            }
        }

        static void Task1()
        {
            Console.Write("Введите размер квадратной матрицы: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return;

            int[,] matrix = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Введите {n} чисел для строки {i + 1} через пробел: ");
                var row = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < n; j++)
                    matrix[i, j] = (row != null && j < row.Length && int.TryParse(row[j], out int val)) ? val : 0;
            }

            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += matrix[i, i];
                matrix[i, i] = 0;
            }

             Console.WriteLine($"\nСумма главной диагонали: {sum} [cite: 9]");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write(matrix[i, j].ToString().PadRight(3));
                Console.WriteLine();
            }
        }

        static void Task2()
        {
            Console.Write("Введите числа массива через пробел: ");
            var input = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s, out int n) ? n : 0).ToArray();

            if (input == null) return;

            var result = input.Where(x => x != 0).Concat(input.Where(x => x == 0)).ToArray();
            Console.WriteLine("Результат: " + string.Join(", ", result) + " [cite: 9]");
        }

        static void Task3()
        {
            Console.Write("Введите размер матрицы (n): ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return;

            int[][] array = new int[n][];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Строка {i + 1} ({n} чисел): ");
                array[i] = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.TryParse(s, out int v) ? v : 0).Take(n).ToArray();
            }

            List<int> result = new List<int>();
            int t = 0, b = n - 1, l = 0, r = n - 1;

            while (t <= b && l <= r)
            {
                for (int i = l; i <= r; i++) result.Add(array[t][i]); t++;
                for (int i = t; i <= b; i++) result.Add(array[i][r]); r--;
                if (t <= b) { for (int i = r; i >= l; i--) result.Add(array[b][i]); b--; }
                if (l <= r) { for (int i = b; i >= t; i--) result.Add(array[i][l]); l++; }
            }
             Console.WriteLine("Результат (улитка): " + string.Join(", ", result) + " [cite: 10]");
        }

        static void Task4()
        {
            Console.Write("Введите имена через запятую: ");
            string[] names = Console.ReadLine()?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim()).ToArray() ?? Array.Empty<string>();

            string msg = names.Length switch
            {
                0 => "no one likes this",
                1 => $"{names[0]} likes this",
                2 => $"{names[0]} and {names[1]} like this",
                3 => $"{names[0]}, {names[1]} and {names[2]} like this",
                _ => $"{names[0]}, {names[1]} and {names.Length - 2} others like this"
            };
            Console.WriteLine(msg + " [cite: 10]");
        }

        static void Task5()
        {
            Console.Write("Введите строку 1: ");
            string s1 = Console.ReadLine()?.ToLower() ?? "";
            Console.Write("Введите строку 2: ");
            string s2 = Console.ReadLine()?.ToLower() ?? "";

            bool res = s2.All(c => s1.Count(x => x == c) >= s2.Count(x => x == c));
          Console.WriteLine($"Можно составить: {res} [cite: 10]");
        }

        static void Task6()
        {
            List<Magician> mages = new List<Magician>();
            Console.WriteLine("Введите данные магов (Имя Школа Сила). Для завершения введите 'exit':");

            while (true)
            {
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input) || input == "exit") break;

                var parts = input.Split(' ');
                if (parts.Length == 3 && int.TryParse(parts[2], out int p))
                    mages.Add(new Magician { Name = parts[0], School = parts[1], Power = p });
            }

            if (!mages.Any()) return;

            var stats = mages.GroupBy(m => m.School).Select(g => new {
                School = g.Key,
                Avg = g.Average(m => m.Power),
                Total = g.Sum(m => m.Power),
                Percent = (double)g.Count() / mages.Count * 100
            }).ToList();

            foreach (var s in stats)
              Console.WriteLine($"Школа {s.School}: Средняя сила = {s.Avg:F1}, Общая = {s.Total}, Процент = {s.Percent:F1}% [cite: 11]");

            var topMag = mages.OrderByDescending(m => m.Power).First();
            Console.WriteLine($"\nСамый могущественный: {topMag.Name} ({topMag.Power}) [cite: 11]");

            var topSchool = stats.OrderByDescending(s => s.Avg).First().School;
            Console.WriteLine($"Самая могущественная школа: {topSchool} [cite: 11]");
        }
    }

    class Magician { public string Name; public string School; public int Power; }
}