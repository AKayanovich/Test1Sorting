namespace Test1Sorting.Sorting;

sealed class OperationCounter
{
    public long Comparisons { get; private set; }

    public long Moves { get; private set; }

    public long Total => Comparisons + Moves;

    public void AddComparison()
    {
        Comparisons++;
    }

    public void AddMove(long count = 1)
    {
        Moves += count;
    }

    public void Add(OperationCounter other)
    {
        Comparisons += other.Comparisons;
        Moves += other.Moves;
    }
}
