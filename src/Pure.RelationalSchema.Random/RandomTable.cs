using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

public sealed record RandomTable : ITable
{
    private readonly Lazy<IEnumerable<IColumn>> _lazyColumns;

    private readonly Lazy<IEnumerable<IIndex>> _lazyIndexes;

    public RandomTable()
        : this(Random.Shared) { }

    public RandomTable(Random random)
        : this(new RandomColumnsCollection(random), random) { }

    public RandomTable(
        RandomColumnsCollection randomColumns,
        RandomIndexesCollection randomIndexes
    )
        : this(randomColumns, randomIndexes, Random.Shared) { }

    public RandomTable(RandomColumnsCollection randomColumns)
        : this(randomColumns, Random.Shared) { }

    public RandomTable(RandomColumnsCollection randomColumns, Random random)
        // Stryker disable once linq
        : this(new RandomName(random), randomColumns.AsEnumerable(), random) { }

    public RandomTable(RandomIndexesCollection randomIndexes)
        : this(randomIndexes, Random.Shared) { }

    public RandomTable(RandomIndexesCollection randomIndexes, Random random)
        : this(
            new RandomName(random),
            new Lazy<IEnumerable<IIndex>>(randomIndexes.ToArray)
        )
    { }

    public RandomTable(
        RandomColumnsCollection randomColumns,
        RandomIndexesCollection randomIndexes,
        Random random
    )
        // Stryker disable once linq
        : this(
            new RandomName(random),
            randomColumns.AsEnumerable(),
            randomIndexes.AsEnumerable()
        )
    { }

    public RandomTable(
        RandomString randomName,
        RandomColumnsCollection randomColumns,
        RandomIndexesCollection randomIndexes
    )
        // Stryker disable once linq
        : this(randomName, randomColumns.AsEnumerable(), randomIndexes.AsEnumerable()) { }

    internal RandomTable(IString name, IEnumerable<IColumn> columns, Random random)
        : this(name, new Lazy<IEnumerable<IColumn>>(columns.ToArray), random) { }

    internal RandomTable(
        IString name,
        IEnumerable<IColumn> columns,
        IEnumerable<IIndex> indexes
    )
        : this(
            name,
            new Lazy<IEnumerable<IColumn>>(columns.ToArray),
            new Lazy<IEnumerable<IIndex>>(indexes.ToArray)
        )
    { }

    private RandomTable(
        IString name,
        Lazy<IEnumerable<IColumn>> lazyColumns,
        Random random
    )
        : this(
            name,
            lazyColumns,
            new Lazy<IEnumerable<IIndex>>(() =>
                new RandomTableIndexes(lazyColumns.Value, random).ToArray()
            )
        )
    { }

    private RandomTable(IString name, Lazy<IEnumerable<IIndex>> lazyIndexes)
        : this(
            name,
            new Lazy<IEnumerable<IColumn>>(() =>
                [.. lazyIndexes
                    .Value.SelectMany(x => x.Columns)
                    .DistinctBy(x => x.Name.TextValue, StringComparer.Ordinal)]
            ),
            lazyIndexes
        )
    { }

    private RandomTable(
        IString name,
        Lazy<IEnumerable<IColumn>> lazyColumns,
        Lazy<IEnumerable<IIndex>> lazyIndexes
    )
    {
        Name = name;
        _lazyColumns = lazyColumns;
        _lazyIndexes = lazyIndexes;
    }

    public IString Name { get; }

    public IEnumerable<IColumn> Columns => _lazyColumns.Value;

    public IEnumerable<IIndex> Indexes => _lazyIndexes.Value;

    public bool Equals(RandomTable? other)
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
