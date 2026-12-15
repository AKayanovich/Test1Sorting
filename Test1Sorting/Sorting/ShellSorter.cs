namespace Test1Sorting.Sorting;

internal static class ShellSorter
{
    private const int ThreeBase = 3;
    private const int TwoBase = 2;
    private const int GapOffset = 1;

    public static void Sort(int[] array, ShellGapSequence sequence, OperationCounter? counter = null)
    {
        int baseValue = sequence == ShellGapSequence.ThreePlusOne ? ThreeBase : TwoBase;
        int[] gaps = BuildGaps(array.Length, baseValue);
        foreach (int gap in gaps)
        {
            SortWithGap(array, gap, counter);
        }
    }

    private static int[] BuildGaps(int length, int baseValue)
    {
        int exponent = Math.Max(0, FloorLog(length, baseValue) - 1);
        int[] gaps = new int[exponent + 1];
        gaps[exponent] = 1;
        for (int k = exponent; k >= 1; k--)
        {
            gaps[k - 1] = (baseValue * gaps[k]) + GapOffset;
        }

        return gaps;
    }

    private static int FloorLog(int value, int baseValue)
    {
        int exponent = 0;
        long power = 1;
        while (power * baseValue <= value)
        {
            power *= baseValue;
            exponent++;
        }

        return exponent;
    }

    private static void SortWithGap(int[] array, int gap, OperationCounter? counter)
    {
        for (int i = gap; i < array.Length; i++)
        {
            int key = array[i];
            int j = i - gap;
            while (j >= 0)
            {
                counter?.AddComparison();
                if (array[j] <= key)
                {
                    break;
                }

                array[j + gap] = array[j];
                counter?.AddMove();
                j -= gap;
            }

            array[j + gap] = key;
            counter?.AddMove();
        }
    }
}
