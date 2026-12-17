namespace Test1Sorting.Sorting;

static class InsertionSorter
{
    public static void Sort(int[] array, OperationCounter? counter = null)
    {
        Sort(array, 0, array.Length - 1, counter);
    }

    // Сортировка вставками участка [left, right].
    public static void Sort(int[] array, int left, int right, OperationCounter? counter = null)
    {
        for (int i = left + 1; i <= right; i++)
        {
            int key = array[i];
            int j = i - 1;
            while (j >= left)
            {
                counter?.AddComparison();
                if (array[j] <= key)
                {
                    break;
                }

                // Сдвигаем элементы больше key вправо.
                array[j + 1] = array[j];
                counter?.AddMove();
                j--;
            }

            array[j + 1] = key;
            counter?.AddMove();
        }
    }
}
