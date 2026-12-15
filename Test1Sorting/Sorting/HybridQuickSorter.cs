namespace Test1Sorting.Sorting;

internal static class HybridQuickSorter
{
    private const int SwapMoveCount = 2;

    public static void Sort(int[] array, int threshold, OperationCounter? counter = null)
    {
        if (array.Length <= 1)
        {
            return;
        }

        SortRange(array, 0, array.Length - 1, threshold, counter);
    }

    private static void SortRange(
        int[] array,
        int left,
        int right,
        int threshold,
        OperationCounter? counter)
    {
        if (left >= right)
        {
            return;
        }

        if (right - left + 1 < threshold)
        {
            InsertionSorter.Sort(array, left, right, counter);
            return;
        }

        int split = Partition(array, left, right, counter);
        SortRange(array, left, split, threshold, counter);
        SortRange(array, split + 1, right, threshold, counter);
    }

    private static int Partition(int[] array, int left, int right, OperationCounter? counter)
    {
        int pivot = array[left + ((right - left) / 2)];
        int i = left - 1;
        int j = right + 1;
        while (true)
        {
            while (true)
            {
                i++;
                counter?.AddComparison();
                if (array[i] >= pivot)
                {
                    break;
                }
            }

            while (true)
            {
                j--;
                counter?.AddComparison();
                if (array[j] <= pivot)
                {
                    break;
                }
            }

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
