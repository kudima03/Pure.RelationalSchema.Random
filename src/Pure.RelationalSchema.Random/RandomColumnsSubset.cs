using System.Collections;
using Pure.RelationalSchema.Abstractions.Column;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

internal sealed record RandomColumnsSubset : IEnumerable<IColumn>
{
    private readonly IReadOnlyCollection<IColumn> _columns;

    private readonly Random _random;

    public RandomColumnsSubset(IReadOnlyCollection<IColumn> columns, Random random)
    {
        _columns = columns;
        _random = random;
    }

    public IEnumerator<IColumn> GetEnumerator()
    {
        List<IColumn> remaining = [.. _columns];
        int count = _random.Next(1, remaining.Count + 1);
        for (int i = 0; i < count; i++)
        {
            int index = _random.Next(remaining.Count);
            yield return remaining[index];
            remaining.RemoveAt(index);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
