namespace Test1Sorting.Sorting;

internal enum SubarraySortMethod
{
    Insertion,
    Selection
}

internal static class HybridQuickSorter
{
    private const int SwapMoveCount = 2;

    public static void Sort(int[] array, int threshold, OperationCounter? counter = null)
    {
        Sort(array, threshold, SubarraySortMethod.Insertion, counter);
    }

    // threshold — порог длины участка для перехода к простому методу.
    public static void Sort(
        int[] array,
        int threshold,
        SubarraySortMethod method,
        OperationCounter? counter = null)
    {
        if (array.Length <= 1)
        {
            return;
        }

        SortRange(array, 0, array.Length - 1, threshold, method, counter);
    }

    private static void SortRange(
        int[] array,
        int left,
        int right,
        int threshold,
        SubarraySortMethod method,
        OperationCounter? counter)
    {
        if (left >= right)
        {
            return;
        }

        // Малый участок сортируем без дальнейшего разделения.
        if (right - left + 1 < threshold)
        {
            SortSmall(array, left, right, method, counter);
            return;
        }

        int split = Partition(array, left, right, counter);
        SortRange(array, left, split, threshold, method, counter);
        SortRange(array, split + 1, right, threshold, method, counter);
    }

    private static void SortSmall(
        int[] array,
        int left,
        int right,
        SubarraySortMethod method,
        OperationCounter? counter)
    {
        if (method == SubarraySortMethod.Insertion)
        {
            InsertionSorter.Sort(array, left, right, counter);
        }
        else
        {
            SelectionSorter.Sort(array, left, right, counter);
        }
    }

    // Разбиение Хоара: указатели i и j идут навстречу друг другу.
    private static int Partition(int[] array, int left, int right, OperationCounter? counter)
    {
        int pivot = array[left + ((right - left) / 2)];
        int i = left - 1;
        int j = right + 1;
        while (true)
        {
            do
            {
                i++;
                counter?.AddComparison();
            }
            while (array[i] < pivot);

            do
            {
                j--;
                counter?.AddComparison();
            }
            while (array[j] > pivot);

            if (i >= j)
            {
                return j;
            }

            Swap(array, i, j, counter);
        }
    }

    private static void Swap(int[] array, int first, int second, OperationCounter? counter)
    {
        (array[first], array[second]) = (array[second], array[first]);
        counter?.AddMove(SwapMoveCount);
    }
}
