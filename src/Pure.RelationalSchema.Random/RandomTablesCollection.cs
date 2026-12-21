using System.Collections;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

public sealed record RandomTablesCollection : IEnumerable<ITable>
{
    private readonly IEnumerable<ITable> _tables;

    public RandomTablesCollection()
        : this(Random.Shared) { }

    public RandomTablesCollection(Random random)
        : this(new RandomUShort(new UShort(1), new UShort(10), random), random) { }

    public RandomTablesCollection(INumber<ushort> count)
        : this(count, Random.Shared) { }

    public RandomTablesCollection(INumber<ushort> count, Random random)
        : this(
            new RandomUniqueNames(count, random).Select(name => new RandomTable(
                name,
                new RandomColumnsCollection(random),
                random
            ))
        )
    { }

    public RandomTablesCollection(
        INumber<ushort> count,
        IEnumerable<RandomColumnsCollection> columns,
        IEnumerable<RandomIndexesCollection> indexes
    )
        : this(count, columns, indexes, Random.Shared) { }

    public RandomTablesCollection(
        INumber<ushort> count,
        IEnumerable<RandomColumnsCollection> columns,
        IEnumerable<RandomIndexesCollection> indexes,
        Random random
    )
        : this(count, new RandomUniqueNames(count, random), columns, indexes) { }

    public RandomTablesCollection(
        INumber<ushort> count,
        RandomStringCollection randomNames,
        IEnumerable<RandomColumnsCollection> randomColumns,
        IEnumerable<RandomIndexesCollection> randomIndexes
    )
        // Stryker disable once linq
        : this(count, randomNames.AsEnumerable(), randomColumns, randomIndexes) { }

    private RandomTablesCollection(
        INumber<ushort> count,
        IEnumerable<IString> names,
        IEnumerable<IEnumerable<IColumn>> columns,
        IEnumerable<IEnumerable<IIndex>> indexes
    )
        : this(Zip(count, names, columns, indexes)) { }

    private RandomTablesCollection(IEnumerable<ITable> tables)
    {
        _tables = tables;
    }

    public IEnumerator<ITable> GetEnumerator()
    {
        return _tables.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private static IEnumerable<ITable> Zip(
        INumber<ushort> count,
        IEnumerable<IString> names,
        IEnumerable<IEnumerable<IColumn>> columns,
        IEnumerable<IEnumerable<IIndex>> indexes
    )
    {
        using IEnumerator<IString> namesEnumerator = names.GetEnumerator();
        using IEnumerator<IEnumerable<IColumn>> columnsEnumerator =
            columns.GetEnumerator();
        using IEnumerator<IEnumerable<IIndex>> indexesEnumerator =
            indexes.GetEnumerator();
        for (int i = 0; i < count.NumberValue; i++)
        {
            yield return !namesEnumerator.MoveNext()
            || !columnsEnumerator.MoveNext()
            || !indexesEnumerator.MoveNext()
                ? throw new ArgumentException(
                    "Fewer names, columns or indexes than count.",
                    nameof(count)
                )
                : new RandomTable(
                    namesEnumerator.Current,
                    columnsEnumerator.Current,
                    indexesEnumerator.Current
                );
        }
    }

    public bool Equals(RandomTablesCollection? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
