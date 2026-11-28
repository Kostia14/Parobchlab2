
using System;
using System.Text;

class Program
{
    const long INF = long.MaxValue / 4;

    static int n;
    static long[,] original;
    static long[,] dist;
    static int[,] next;

    static bool graphLoaded = false;
    static bool negativeCycle = false;

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n====================================");
            Console.WriteLine("       АЛГОРИТМ ФЛОЙДА-ВОРШЕЛЛА");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Ввести матрицю відстаней");
            Console.WriteLine("2. Показати граф");
            Console.WriteLine("3. Знайти шляхи для всіх вершин");
            Console.WriteLine("4. Знайти шлях між двома вершинами");
            Console.WriteLine("0. Вихід");
            Console.Write("\nВаш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    InputMatrix();
                    if (graphLoaded)
                        FloydWarshall();
                    break;

                case "2":
                    if (CheckGraph())
                        ShowGraph();
                    break;

                case "3":
                    if (CheckGraph())
                    {
                        if (!negativeCycle)
                        {
                            ShowDistanceMatrix();
                            ShowNextMatrix();
                        }
                    }
                    break;

                case "4":
                    if (CheckGraph())
                    {
                        if (!negativeCycle)
                            FindPath();
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Помилка! Невірний пункт меню.");
                    break;
            }
        }
    }

    //Введення матриці відстаней
    static void InputMatrix()
    {
        Console.Write("Введіть кількість вершин (2-100): ");

        if (!int.TryParse(Console.ReadLine(), out n) ||
            n < 2 || n > 100)
        {
            Console.WriteLine("Помилка! Кількість вершин повинна бути від 2 до 100.");
            graphLoaded = false;
            return;
        }

        original = new long[n, n];
        dist = new long[n, n];
        next = new int[n, n];

        Console.WriteLine("\nВведіть матрицю відстаней.");
        Console.WriteLine("∞ або inf - відсутність ребра.");
        Console.WriteLine("Кожен рядок вводьте окремо.\n");

        for (int i = 0; i < n; i++)
        {
            while (true)
            {
                Console.Write($"Рядок {i + 1}: ");

                string[] values = Console.ReadLine().Split(
                    new char[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (values.Length != n)
                {
                    Console.WriteLine("Помилка! Потрібно ввести " + n + " значень.");
                    continue;
                }

                bool valid = true;

                for (int j = 0; j < n; j++)
                {
                    string value = values[j].ToLower();

                    if (value == "∞" || value == "inf")
                    {
                        original[i, j] = INF;
                    }
                    else if (long.TryParse(value, out long number)
                             && number >= -1000000000
                             && number <= 1000000000)
                    {
                        original[i, j] = number;
                    }
                    else
                    {
                        valid = false;
                        break;
                    }
                }

                if (!valid)
                {
                    Console.WriteLine("Помилка! Некоректні значення матриці.");
                    continue;
                }

                if (original[i, i] != 0)
                {
                    Console.WriteLine("На головній діагоналі повинні бути нулі.");
                    continue;
                }

                break;
            }
        }

        //Створення робочої копії матриці
        Array.Copy(original, dist, n * n);

        graphLoaded = true;

        Console.WriteLine("\nМатрицю успішно введено!");
    }

    //Алгоритм Флойда-Воршелла
    static void FloydWarshall()
    {
        negativeCycle = false;

        //Початкове заповнення матриці наступних вершин
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (dist[i, j] != INF)
                    next[i, j] = j;
                else
                    next[i, j] = -1;
            }
        }

        //Основна частина алгоритму
        for (int k = 0; k < n; k++)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (dist[i, k] != INF && dist[k, j] != INF)
                    {
                        long newDistance = dist[i, k] + dist[k, j];

                        if (newDistance < dist[i, j])
                        {
                            dist[i, j] = newDistance;
                            next[i, j] = next[i, k];
                        }
                    }
                }
            }
        }

        //Перевірка на від'ємний цикл
        for (int i = 0; i < n; i++)
        {
            if (dist[i, i] < 0)
            {
                negativeCycle = true;
                break;
            }
        }

        Console.WriteLine("\nАлгоритм Флойда-Воршелла виконано!");

        if (negativeCycle)
        {
            Console.WriteLine("Увага! Виявлено від'ємний цикл.");
            Console.WriteLine("Найкоротші шляхи для такого графа не визначені.");
        }
    }

    //Виведення матриці мінімальних відстаней
    static void ShowDistanceMatrix()
    {
        Console.WriteLine("\nМАТРИЦЯ МІНІМАЛЬНИХ ВІДСТАНЕЙ");

        Console.Write("      ");

        for (int j = 0; j < n; j++)
            Console.Write((j + 1).ToString().PadLeft(7));

        Console.WriteLine();

        for (int i = 0; i < n; i++)
        {
            Console.Write((i + 1).ToString().PadLeft(6));

            for (int j = 0; j < n; j++)
            {
                string value = dist[i, j] == INF
                    ? "∞"
                    : dist[i, j].ToString();

                Console.Write(value.PadLeft(7));
            }

            Console.WriteLine();
        }
    }

    //Виведення матриці наступних вершин
    static void ShowNextMatrix()
    {
        Console.WriteLine("\nМАТРИЦЯ НАСТУПНИХ ВЕРШИН");

        Console.Write("      ");

        for (int j = 0; j < n; j++)
            Console.Write((j + 1).ToString().PadLeft(7));

        Console.WriteLine();

        for (int i = 0; i < n; i++)
        {
            Console.Write((i + 1).ToString().PadLeft(6));

            for (int j = 0; j < n; j++)
            {
                string value = next[i, j] == -1
                    ? "-"
                    : (next[i, j] + 1).ToString();

                Console.Write(value.PadLeft(7));
            }

            Console.WriteLine();
        }

        Console.WriteLine("\nПримітка: числа позначають наступні вершини шляху.");
    }

    //Виведення графа у вигляді списку суміжності
    static void ShowGraph()
    {
        Console.WriteLine("\nГРАФ (СПИСОК СУМІЖНОСТІ)");

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Вершина {i + 1}: ");

            bool hasEdges = false;

            for (int j = 0; j < n; j++)
            {
                if (i != j && original[i, j] != INF)
                {
                    Console.Write($"{j + 1} (вага: {original[i, j]})  ");
                    hasEdges = true;
                }
            }

            if (!hasEdges)
                Console.Write("немає з'єднань");

            Console.WriteLine();
        }
    }

    //Пошук шляху між двома вершинами
    static void FindPath()
    {
        Console.Write("Початкова вершина: ");

        if (!int.TryParse(Console.ReadLine(), out int start) ||
            start < 1 || start > n)
        {
            Console.WriteLine("Помилка! Невірний номер вершини.");
            return;
        }

        Console.Write("Кінцева вершина: ");

        if (!int.TryParse(Console.ReadLine(), out int end) ||
            end < 1 || end > n)
        {
            Console.WriteLine("Помилка! Невірний номер вершини.");
            return;
        }

        //Перехід до індексів масиву
        start--;
        end--;

        if (dist[start, end] == INF)
        {
            Console.WriteLine("\nШляху між вершинами не існує.");
            return;
        }

        Console.Write("\nНайкоротший шлях: ");

        int current = start;

        Console.Write(current + 1);

        int steps = 0;

        while (current != end)
        {
            current = next[current, end];

            if (current == -1 || ++steps > n)
            {
                Console.WriteLine("\nНе вдалося відновити шлях.");
                return;
            }

            Console.Write(" -> " + (current + 1));
        }

        Console.WriteLine();
        Console.WriteLine("Мінімальна відстань: " + dist[start, end]);
    }

    //Перевірка наявності графа
    static bool CheckGraph()
    {
        if (!graphLoaded)
        {
            Console.WriteLine("\nСпочатку потрібно ввести матрицю відстаней!");
            return false;
        }

        if (negativeCycle)
        {
            Console.WriteLine("\nНеможливо виконати операцію через від'ємний цикл.");
            return false;
        }

        return true;
    }
}