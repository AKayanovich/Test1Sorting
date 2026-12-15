namespace Test1Sorting.Sorting;

internal static class HybridMergeSorter
{
    public static void Sort(int[] array, int threshold, OperationCounter? counter = null)
    {
        if (array.Length <= 1)      
        {
            return;
        }

        int[] buffer = new int[array.Length];
        SortRange(array, buffer, 0, array.Length - 1, threshold, counter);
    }

    private static void SortRange(
        int[] array,
        int[] buffer,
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

        int middle = left + ((right - left) / 2);
        SortRange(array, buffer, left, middle, threshold, counter);
        SortRange(array, buffer, middle + 1, right, threshold, counter);
        Merge(array, buffer, left, middle, right, counter);
    }

    private static void Merge(
        int[] array,
        int[] buffer,
        int left,
        int middle,
        int right,
        OperationCounter? counter)
    {
        int leftIndex = left;
        int rightIndex = middle + 1;
        int bufferIndex = left;
        while (leftIndex <= middle && rightIndex <= right)
        {
            counter?.AddComparison();
            if (array[leftIndex] <= array[rightIndex])
            {
                buffer[bufferIndex] = array[leftIndex];
                leftIndex++;
            }
            else
            {
                buffer[bufferIndex] = array[rightIndex];
                rightIndex++;
            }

            counter?.AddMove();
            bufferIndex++;
        }

        CopyRemaining(array, buffer, leftIndex, middle, ref bufferIndex, counter);
        CopyRemaining(array, buffer, rightIndex, right, ref bufferIndex, counter);
        int length = right - left + 1;
        Array.Copy(buffer, left, array, left, length);
        counter?.AddMove(length);
    }

    private static void CopyRemaining(
        int[] array,
        int[] buffer,
        int index,
        int end,
        ref int bufferIndex,
        OperationCounter? counter)
    {
        while (index <= end)
        {
            buffer[bufferIndex] = array[index];
            counter?.AddMove();
            index++;
            bufferIndex++;
        }
    }
}
