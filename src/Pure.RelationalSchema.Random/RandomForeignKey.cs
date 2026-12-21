using Pure.Primitives.Number;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

public sealed record RandomForeignKey : IForeignKey
{
    private readonly Lazy<ITable> _lazyReferencingTable;

    private readonly Lazy<IEnumerable<IColumn>> _lazyReferencingColumns;

    private readonly Lazy<ITable> _lazyReferencedTable;

    private readonly Lazy<IEnumerable<IColumn>> _lazyReferencedColumns;

    public RandomForeignKey()
        : this(Random.Shared) { }

    public RandomForeignKey(Random random)
        : this(
            new RandomRelatedTables(
                new RandomUniqueNames(new UShort(2), random).Select(name =>
                    new RandomTable(name, new RandomColumnsCollection(random), random)
                ),
                [(0, 1)],
                random
            )
        )
    { }

    public RandomForeignKey(
        RandomTable randomReferencingTable,
        RandomColumnsCollection randomReferencingColumns,
        RandomTable randomReferencedTable,
        RandomColumnsCollection randomReferencedColumns
    )
        : this(
            randomReferencingTable,
            // Stryker disable once linq
            randomReferencingColumns.AsEnumerable(),
            randomReferencedTable,
            // Stryker disable once linq
            randomReferencedColumns.AsEnumerable()
        )
    { }

    internal RandomForeignKey(
        ITable referencingTable,
        IEnumerable<IColumn> referencingColumns,
        ITable referencedTable,
        IEnumerable<IColumn> referencedColumns
    )
        : this(
            new Lazy<ITable>(() => referencingTable),
            new Lazy<IEnumerable<IColumn>>(referencingColumns.ToArray),
            new Lazy<ITable>(() => referencedTable),
            new Lazy<IEnumerable<IColumn>>(referencedColumns.ToArray)
        )
    { }

    private RandomForeignKey(RandomRelatedTables relatedTables)
        : this(new Lazy<IForeignKey>(() => relatedTables.ForeignKeys.ToArray()[0])) { }

    private RandomForeignKey(Lazy<IForeignKey> foreignKey)
        : this(
            new Lazy<ITable>(() => foreignKey.Value.ReferencingTable),
            new Lazy<IEnumerable<IColumn>>(() => foreignKey.Value.ReferencingColumns),
            new Lazy<ITable>(() => foreignKey.Value.ReferencedTable),
            new Lazy<IEnumerable<IColumn>>(() => foreignKey.Value.ReferencedColumns)
        )
    { }

    private RandomForeignKey(
        Lazy<ITable> referencingTable,
        Lazy<IEnumerable<IColumn>> referencingColumns,
        Lazy<ITable> referencedTable,
        Lazy<IEnumerable<IColumn>> referencedColumns
    )
    {
        _lazyReferencingTable = referencingTable;
        _lazyReferencingColumns = referencingColumns;
        _lazyReferencedTable = referencedTable;
        _lazyReferencedColumns = referencedColumns;
    }

    public ITable ReferencingTable => _lazyReferencingTable.Value;

    public IEnumerable<IColumn> ReferencingColumns => _lazyReferencingColumns.Value;

    public ITable ReferencedTable => _lazyReferencedTable.Value;

    public IEnumerable<IColumn> ReferencedColumns => _lazyReferencedColumns.Value;

    public bool Equals(RandomForeignKey? other)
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
