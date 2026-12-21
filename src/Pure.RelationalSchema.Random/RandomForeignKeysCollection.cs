using System.Collections;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Number;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

public sealed record RandomForeignKeysCollection : IEnumerable<IForeignKey>
{
    private readonly IEnumerable<IForeignKey> _foreignKeys;

    public RandomForeignKeysCollection()
        : this(Random.Shared) { }

    public RandomForeignKeysCollection(Random random)
        : this(new RandomUShort(new UShort(1), new UShort(10), random), random) { }

    public RandomForeignKeysCollection(INumber<ushort> count)
        : this(count, Random.Shared) { }

    public RandomForeignKeysCollection(INumber<ushort> count, Random random)
        : this(Generate(count, random)) { }

    public RandomForeignKeysCollection(
        INumber<ushort> count,
        RandomTablesCollection randomReferencingTables,
        IEnumerable<RandomColumnsCollection> randomReferencingColumns,
        RandomTablesCollection randomReferencedTables,
        IEnumerable<RandomColumnsCollection> randomReferencedColumns
    )
        : this(
            Zip(
                count,
                randomReferencingTables,
                randomReferencingColumns,
                randomReferencedTables,
                randomReferencedColumns
            )
        )
    { }

    private RandomForeignKeysCollection(IEnumerable<IForeignKey> foreignKeys)
    {
        _foreignKeys = foreignKeys;
    }

    public IEnumerator<IForeignKey> GetEnumerator()
    {
        return _foreignKeys.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private static IEnumerable<IForeignKey> Generate(INumber<ushort> count, Random random)
    {
        for (int i = 0; i < count.NumberValue; i++)
        {
            yield return new RandomForeignKey(random);
        }
    }

    private static IEnumerable<IForeignKey> Zip(
        INumber<ushort> count,
        IEnumerable<ITable> referencingTables,
        IEnumerable<IEnumerable<IColumn>> referencingColumns,
        IEnumerable<ITable> referencedTables,
        IEnumerable<IEnumerable<IColumn>> referencedColumns
    )
    {
        using IEnumerator<ITable> referencingTablesEnumerator =
            referencingTables.GetEnumerator();

        using IEnumerator<IEnumerable<IColumn>> referencingColumnsEnumerator =
            referencingColumns.GetEnumerator();

        using IEnumerator<ITable> referencedTablesEnumerator =
            referencedTables.GetEnumerator();

        using IEnumerator<IEnumerable<IColumn>> referencedColumnsEnumerator =
            referencedColumns.GetEnumerator();

        for (int i = 0; i < count.NumberValue; i++)
        {
            yield return !referencingTablesEnumerator.MoveNext()
            || !referencingColumnsEnumerator.MoveNext()
            || !referencedTablesEnumerator.MoveNext()
            || !referencedColumnsEnumerator.MoveNext()
                ? throw new ArgumentException(
                    "Fewer tables or columns than count.",
                    nameof(count)
                )
                : new RandomForeignKey(
                    referencingTablesEnumerator.Current,
                    referencingColumnsEnumerator.Current,
                    referencedTablesEnumerator.Current,
                    referencedColumnsEnumerator.Current
                );
        }
    }

    public bool Equals(RandomForeignKeysCollection? other)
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
