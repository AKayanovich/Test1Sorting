using Test1Sorting.Sorting;

namespace Test1Sorting;

internal static class ConsoleUi
{
    private const int SmallArrayLimit = 20;
    private const int MaxThreshold = 32;
    private const int PureQuickThreshold = 1;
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
                    RunQuickComparison();
                    break;
                default:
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
        Console.WriteLine("4 - Сравнение быстрой сортировки Хоара с модификациями");
        Console.WriteLine("0 - Выход");
    }

    // Подбор k по минимуму элементарных операций на R массивах.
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
            OperationCounter counter = CountOperations(
                arrays,
                (array, operationCounter) => sortAction(array, threshold, operationCounter));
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

    // Суммирует операции по копиям исходных массивов.
    private static OperationCounter CountOperations(
        int[][] arrays,
        Action<int[], OperationCounter?> sortAction)
    {
        OperationCounter total = new();
        foreach (int[] source in arrays)
        {
            int[] copy = (int[])source.Clone();
            OperationCounter counter = new();
            sortAction(copy, counter);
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

    private static void RunQuickComparison()
    {
        Console.WriteLine("Задание 4: Сравнение быстрой сортировки Хоара с модификациями");
        BenchmarkParameters parameters = ReadBenchmarkParameters();
        int threshold = ConsoleInput.ReadPositiveInt("Введите k (порог для модификаций): ");
        int[][] arrays = ArrayGenerator.GenerateArrays(parameters.Count, parameters.Length, parameters.MaxValue);
        // При k = 1 модификация не срабатывает — чистая сортировка Хоара.
        OperationCounter hoare = CountOperations(
            arrays,
            (array, counter) => HybridQuickSorter.Sort(array, PureQuickThreshold, counter));
        OperationCounter insertion = CountOperations(
            arrays,
            (array, counter) => HybridQuickSorter.Sort(array, threshold, SubarraySortMethod.Insertion, counter));
        OperationCounter selection = CountOperations(
            arrays,
            (array, counter) => HybridQuickSorter.Sort(array, threshold, SubarraySortMethod.Selection, counter));
        Console.WriteLine("Рекурсивная быстрая сортировка Хоара");
        PrintOperationDetails(hoare);
        Console.WriteLine($"Модификация (а): быстрая сортировка + простые вставки (k = {threshold})");
        PrintOperationDetails(insertion);
        Console.WriteLine($"Модификация (б): быстрая сортировка + простой выбор (k = {threshold})");
        PrintOperationDetails(selection);
        PrintBestVariant(hoare, insertion, selection);
    }

    private static void PrintBestVariant(
        OperationCounter hoare,
        OperationCounter insertion,
        OperationCounter selection)
    {
        string winner;
        if (insertion.Total <= hoare.Total && insertion.Total <= selection.Total)
        {
            winner = "модификация (а)";
        }
        else if (selection.Total <= hoare.Total && selection.Total <= insertion.Total)
        {
            winner = "модификация (б)";
        }
        else
        {
            winner = "рекурсивная быстрая сортировка Хоара";
        }

        Console.WriteLine($"Меньшее число операций: {winner}");
    }

    private static BenchmarkParameters ReadBenchmarkParameters()
    {
        int length = ConsoleInput.ReadPositiveInt("Введите N (длина массива): ");
        int count = ConsoleInput.ReadPositiveInt("Введите R (количество массивов): ");
        int maxValue = ConsoleInput.ReadMaxValue("Введите M (максимальное значение): ");
        return new BenchmarkParameters(length, count, maxValue);
    }

    private static void PrintOperationDetails(OperationCounter counter)
    {
        Console.WriteLine($"Сравнений: {counter.Comparisons}");
        Console.WriteLine($"Перемещений: {counter.Moves}");
        Console.WriteLine($"Всего операций: {counter.Total}");
    }

    private readonly record struct BenchmarkParameters(int Length, int Count, int MaxValue);
}
