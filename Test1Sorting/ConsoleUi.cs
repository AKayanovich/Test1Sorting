using Test1Sorting.Sorting;

namespace Test1Sorting;

internal static class ConsoleUi
{
    private const int SmallArrayLimit = 20;
    private const int MaxThreshold = 32;
    private const int MinMenuChoice = 0;
    private const int MaxMenuChoice = 4;

    public static void Run()
    {
        try
        {
            RunMenu();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
        }
    }

    private static void RunMenu()
    {
        bool running = true;
        while (running)
        {
            PrintMenu();
            int choice = ConsoleInput.ReadInt("Выберите задание (0-4): ", MinMenuChoice, MaxMenuChoice);
            switch (choice)
            {
                case 0:
                    running = false;
                    break;
                case 1:
                    RunThresholdTask("Задание 1: QuickSort + InsertionSort", HybridQuickSorter.Sort);
                    break;
                case 2:
                    RunThresholdTask("Задание 2: MergeSort + InsertionSort", HybridMergeSorter.Sort);
                    break;
                case 3:
                    RunInsertionOperations();
                    break;
                case 4:
                    RunShellComparison();
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("Выберите задание:");
        Console.WriteLine("1 - QuickSort + InsertionSort, подбор k");
        Console.WriteLine("2 - MergeSort + InsertionSort, подбор k");
        Console.WriteLine("3 - Подсчёт операций сортировки вставками");
        Console.WriteLine("4 - Сравнение модификаций сортировки Шелла");
        Console.WriteLine("0 - Выход");
    }

    private static void RunThresholdTask(string title, Action<int[], int, OperationCounter?> sortAction)
    {
        Console.WriteLine(title);
        BenchmarkParameters parameters = ReadBenchmarkParameters();
        int[][] arrays = ArrayGenerator.GenerateArrays(parameters.Count, parameters.Length, parameters.MaxValue);
        int maxThreshold = Math.Min(parameters.Length, MaxThreshold);
        int bestThreshold = 1;
        long bestOperations = long.MaxValue;
        for (int threshold = 1; threshold <= maxThreshold; threshold++)
        {
            OperationCounter counter = CountHybridOperations(arrays, threshold, sortAction);
            Console.WriteLine($"k = {threshold}: всего операций {counter.Total} (сравнений: {counter.Comparisons}, перемещений: {counter.Moves})");
            if (counter.Total < bestOperations)
            {
                bestOperations = counter.Total;
                bestThreshold = threshold;
            }
        }

        Console.WriteLine($"Проверенный диапазон k: 1..{maxThreshold}");
        Console.WriteLine($"Оптимальное k: {bestThreshold}");
        Console.WriteLine($"Всего операций: {bestOperations}");
    }

    private static OperationCounter CountHybridOperations(
        int[][] arrays,
        int threshold,
        Action<int[], int, OperationCounter?> sortAction)
    {
        OperationCounter total = new();
        foreach (int[] source in arrays)
        {
            int[] copy = (int[])source.Clone();
            OperationCounter counter = new();
            sortAction(copy, threshold, counter);
            total.Add(counter);
        }

        return total;
    }

    private static void RunInsertionOperations()
    {
        Console.WriteLine("Задание 3: Подсчёт элементарных операций сортировки вставками");
        int length = ConsoleInput.ReadPositiveInt("Введите N (длина массива): ");
        int maxValue = ConsoleInput.ReadMaxValue("Введите M (максимальное значение): ");
        int[] array = ArrayGenerator.Generate(length, maxValue);
        OperationCounter counter = new();
        InsertionSorter.Sort(array, counter);
        Console.WriteLine("Элементарная операция: сравнение элементов или запись в массив.");
        PrintOperationDetails(counter);
        if (length <= SmallArrayLimit)
        {
            Console.WriteLine($"Отсортированный массив: {string.Join(", ", array)}");
        }
    }

    private static void RunShellComparison()
    {
        Console.WriteLine("Задание 4: Сравнение модификаций сортировки Шелла");
        BenchmarkParameters parameters = ReadBenchmarkParameters();
        int[][] arrays = ArrayGenerator.GenerateArrays(parameters.Count, parameters.Length, parameters.MaxValue);
        OperationCounter threePlusOne = CountShellOperations(arrays, ShellGapSequence.ThreePlusOne);
        OperationCounter twoPlusOne = CountShellOperations(arrays, ShellGapSequence.TwoPlusOne);
        PrintShellResult("Вариант (а): h(k-1) = 3h(k) + 1", threePlusOne);
        PrintShellResult("Вариант (б): h(k-1) = 2h(k) + 1", twoPlusOne);
        string winner = threePlusOne.Total <= twoPlusOne.Total ? "вариант (а)" : "вариант (б)";
        Console.WriteLine($"Меньшее число операций: {winner}");
    }

    private static OperationCounter CountShellOperations(int[][] arrays, ShellGapSequence sequence)
    {
        OperationCounter total = new();
        foreach (int[] source in arrays)
        {
            int[] copy = (int[])source.Clone();
            OperationCounter counter = new();
            ShellSorter.Sort(copy, sequence, counter);
            total.Add(counter);
        }

        return total;
    }

    private static BenchmarkParameters ReadBenchmarkParameters()
    {
        int length = ConsoleInput.ReadPositiveInt("Введите N (длина массива): ");
        int count = ConsoleInput.ReadPositiveInt("Введите R (количество массивов): ");
        int maxValue = ConsoleInput.ReadMaxValue("Введите M (максимальное значение): ");
        return new BenchmarkParameters(length, count, maxValue);
    }

    private static void PrintShellResult(string title, OperationCounter counter)
    {
        Console.WriteLine(title);
        PrintOperationDetails(counter);
    }

    private static void PrintOperationDetails(OperationCounter counter)
    {
        Console.WriteLine($"Сравнений: {counter.Comparisons}");
        Console.WriteLine($"Перемещений: {counter.Moves}");
        Console.WriteLine($"Всего операций: {counter.Total}");
    }

    private readonly record struct BenchmarkParameters(int Length, int Count, int MaxValue);
}
