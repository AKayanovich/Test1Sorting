namespace Test1Sorting.Sorting;

internal sealed class OperationCounter
{
    public long Comparisons { get; private set; }

    public long Moves { get; private set; }

    public long Total => Comparisons + Moves;

    public void AddComparison(long count = 1)
    {
        Comparisons += count;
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
