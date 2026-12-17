namespace Test1Sorting.Sorting;

static class SelectionSorter
{
    private const int SwapMoveCount = 2;

    public static void Sort(int[] array, OperationCounter? counter = null)
    {
        Sort(array, 0, array.Length - 1, counter);
    }

    // Сортировка выбором участка [left, right].
    public static void Sort(int[] array, int left, int right, OperationCounter? counter = null)
    {
        for (int i = left; i < right; i++)
        {
            // Ищем минимум в неотсортированной части.
            int minIndex = i;
            for (int j = i + 1; j <= right; j++)
            {
                counter?.AddComparison();
                if (array[j] < array[minIndex])
                {
                    minIndex = j;
                }
            }

            if (minIndex != i)
            {
                (array[i], array[minIndex]) = (array[minIndex], array[i]);
                counter?.AddMove(SwapMoveCount);
            }
        }
    }
}
