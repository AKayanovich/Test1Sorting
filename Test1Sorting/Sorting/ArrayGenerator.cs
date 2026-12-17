namespace Test1Sorting.Sorting;

static class ArrayGenerator
{
    // Случайные числа в диапазоне 0..maxValue.
    public static int[] Generate(int length, int maxValue)
    {
        int[] array = new int[length];
        for (int i = 0; i < length; i++)
        {
            array[i] = Random.Shared.Next(0, maxValue + 1);
        }

        return array;
    }

    public static int[][] GenerateArrays(int count, int length, int maxValue)
    {
        int[][] arrays = new int[count][];
        for (int i = 0; i < count; i++)
        {
            arrays[i] = Generate(length, maxValue);
        }

        return arrays;
    }
}
