using System.Collections;
using Pure.Primitives.Random.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

internal sealed record RandomTableIndexes : IEnumerable<IIndex>
{
    private readonly IEnumerable<IColumn> _tableColumns;

    private readonly Random _random;

    public RandomTableIndexes(IEnumerable<IColumn> tableColumns, Random random)
    {
        _tableColumns = tableColumns;
        _random = random;
    }

    public IEnumerator<IIndex> GetEnumerator()
    {
        IColumn[] columns = [.. _tableColumns];
        int count = columns.Length == 0 ? 0 : _random.Next(1, 10);
        List<IIndex> produced = [];
        for (int i = 0; i < count; i++)
        {
            IIndex index = new RandomIndex(
                new RandomBool(_random),
                new RandomColumnsSubset(columns, _random)
            );
            if (!produced.Any(x => new SameIndex(x, index).BoolValue))
            {
                produced.Add(index);
                yield return index;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
