using System;
class Program
{
    static Random rand = new Random();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Выберите задачу:");
            Console.WriteLine("1 - Задача 1: Столбцы с максимальной и минимальной суммой");
            Console.WriteLine("2 - Задача 2: Сравнение суммы главной и побочной диагоналей");
            Console.WriteLine("3 - Задача 3: Селекционер растений");
            Console.WriteLine("0 - Выход");
            Console.Write("Введите номер: ");
            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice)) //смотрю, что пользователь ввёл именно число, а не текст/другой некорректный символ
            {
                Console.WriteLine("Некорректный ввод. Попробуйте снова.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Task1();
                    break;
                case 2:
                    Task2();
                    break;
                case 3:
                    Task3();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Некорректный номер задачи. Попробуйте снова.");
                    break;
            }
            Console.WriteLine("\n-----------------------------------\n");
        }
    }

    static int Sum(int a, int b) { return a + b; }

    static int Max(int a, int b) { return a > b ? a : b; }

    static int Min(int a, int с) { return a < с ? a : с; }

    // Задача 1: Найти столбец с наибольшей и наименьшей суммой элементов. Вывести на печать найденные столбцы и суммы их элементов.
    static void Task1()
    {
        int rows = 4, cols = 5;
        int[,] matrix = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rand.Next(0, 21); //случайные числа от 0 до 20
            }
        }

        Console.WriteLine("Массив:");
        PrintMatrix(matrix);

        int maxColIndex = 0, minColIndex = 0;
        int maxSum = int.MinValue; int minSum = int.MaxValue;

        for (int j = 0; j < cols; j++)
        {
            int colSum = 0;
            for (int i = 0; i < rows; i++)
            {
                colSum += matrix[i, j];
            }
            if (colSum > maxSum)
            {
                maxSum = colSum;
                maxColIndex = j;
            }
            if (colSum < minSum)
            {
                minSum = colSum;
                minColIndex = j;
            }
        }

        Console.WriteLine($"Столбец с наибольшей суммой ({maxSum}):");
        PrintColumn(matrix, maxColIndex);
        Console.WriteLine($"Столбец с наименьшей суммой ({minSum}):");
        PrintColumn(matrix, minColIndex);
    }

    static void PrintMatrix(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j],3} ");
            }
            Console.WriteLine();
        }
    }

    static void PrintColumn(int[,] matrix, int colIndex)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            Console.WriteLine(matrix[i, colIndex]);
        }
    }

    // Задача 2: Сравнить сумму элементов матрицы на главной и побочной диагоналях.
    static void Task2()
    {
        int size;
        Console.Write("Введите размер квадратной матрицы: ");
        while (!int.TryParse(Console.ReadLine(), out size) || size <= 0) //смотрю, что пользователь ввёл именно число, а не текст/другой некорректный символ и введенное число, если это число, больше нуля
        {
            Console.WriteLine("Некорректный ввод. Попробуйте снова.");
        }

        int[,] matrix = new int[size, size];

        // Инициализация массива с клавиатуры
        Console.WriteLine("Введите элементы матрицы:");
        for (int i = 0; i < size; i++)
        {
            Console.WriteLine($"Строка {i + 1} (через пробел):");
            string input = Console.ReadLine();
            string[] parts = input.Split(' ');
            if (parts.Length != size)
            {
                Console.WriteLine("Некорректное количество элементов. Попробуйте снова.");
                i--;
                continue;
            }
            for (int j = 0; j < size; j++)
            {
                if (!int.TryParse(parts[j], out matrix[i, j]))
                {
                    Console.WriteLine("Некорректный ввод. Попробуйте снова.");
                    i--;
                    break;
                }
            }
        }

        PrintMatrix(matrix);

        int mainDiagSum = 0;
        int secDiagSum = 0;
        int index = 0;

        while (index < size)
        {
            mainDiagSum += matrix[index, index]; // главная диагональ
            secDiagSum += matrix[index, size - index - 1]; // побочная диагональ
            index++;
        }

        Console.WriteLine($"Сумма элементов главной диагонали: {mainDiagSum}");
        Console.WriteLine($"Сумма элементов побочной диагонали: {secDiagSum}");

        if (mainDiagSum > secDiagSum)
        {
            Console.WriteLine("Сумма элементов главной диагонали больше побочной.");
        }
        else if (mainDiagSum < secDiagSum)
        {
            Console.WriteLine("Сумма элементов побочной диагонали больше главной.");
        }
        else
        {
            Console.WriteLine("Суммы диагоналей равны.");
        }
    }

    // Задача 3: Селекционер растений
    static void Task3()
    {
        int rows, cols;
        Console.Write("Введите количество грядок (строк): ");
        while (!int.TryParse(Console.ReadLine(), out rows) || rows <= 0)
        {
            Console.WriteLine("Некорректный ввод. Попробуйте снова.");
        }
        Console.Write("Введите количество видов растений (столбцов): ");
        while (!int.TryParse(Console.ReadLine(), out cols) || cols <= 0)
        {
            Console.WriteLine("Некорректный ввод. Попробуйте снова.");
        }

        int[,] beds = new int[rows, cols];
        Random rand = new Random();

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                beds[i, j] = rand.Next(0, 10);
            }
        }

        Console.WriteLine("Учёт растений на грядках:");
        PrintMatrix(beds);

        int[] plantCounts = new int[10]; //10 - количество видов растений
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int plantType = beds[i, j];
                plantCounts[plantType]++;
            }
        }

        // Находим топ 3 значений и их виды
        for (int k = 0; k < 3; k++)
        {
            int maxCount = -1;
            int maxIndex = -1;

            for (int n = 0; n < plantCounts.Length; n++)
            {
                if (plantCounts[n] > maxCount)
                {
                    maxCount = plantCounts[n];
                    maxIndex = n;
                }
            }

            Console.WriteLine($"Топ {k + 1} вид: {maxIndex} — {maxCount} раз");

            plantCounts[maxIndex] = -1;
        }
    }
}