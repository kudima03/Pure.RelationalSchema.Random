using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

public sealed record RandomSchema : ISchema
{
    private readonly Lazy<IEnumerable<ITable>> _tables;

    private readonly Lazy<IEnumerable<IForeignKey>> _foreignKeys;

    public RandomSchema()
        : this(Random.Shared) { }

    public RandomSchema(Random random)
        : this(new RandomTablesCollection(random), random) { }

    public RandomSchema(RandomString name)
        : this(name, Random.Shared) { }

    public RandomSchema(RandomString name, Random random)
        : this(name, new RandomTablesCollection(random), random) { }

    public RandomSchema(RandomString name, RandomTablesCollection randomTables)
        : this(name, randomTables, Random.Shared) { }

    public RandomSchema(RandomTablesCollection randomTables)
        : this(randomTables, Random.Shared) { }

    public RandomSchema(RandomTablesCollection randomTables, Random random)
        // Stryker disable once linq
        : this(new RandomName(random), randomTables.AsEnumerable(), random) { }

    public RandomSchema(
        RandomTablesCollection randomTables,
        RandomForeignKeysCollection randomForeignKeys
    )
        : this(randomTables, randomForeignKeys, Random.Shared) { }

    public RandomSchema(
        RandomTablesCollection randomTables,
        RandomForeignKeysCollection randomForeignKeys,
        Random random
    )
        // Stryker disable once linq
        : this(
            new RandomName(random),
            randomTables.AsEnumerable(),
            randomForeignKeys.AsEnumerable()
        )
    { }

    public RandomSchema(
        RandomString name,
        RandomTablesCollection randomTables,
        Random random
    )
        // Stryker disable once linq
        : this(name, randomTables.AsEnumerable(), random) { }

    public RandomSchema(
        RandomString name,
        RandomTablesCollection tables,
        RandomForeignKeysCollection foreignKeys
    )
        // Stryker disable once linq
        : this(name, tables.AsEnumerable(), foreignKeys.AsEnumerable()) { }

    internal RandomSchema(IString name, IEnumerable<ITable> tables, Random random)
        : this(name, new RandomRelatedTables(tables, random)) { }

    internal RandomSchema(
        IString name,
        IEnumerable<ITable> tables,
        IEnumerable<IForeignKey> foreignKeys
    )
        : this(
            name,
            new Lazy<IEnumerable<ITable>>(tables.ToArray),
            new Lazy<IEnumerable<IForeignKey>>(foreignKeys.ToArray)
        )
    { }

    private RandomSchema(IString name, RandomRelatedTables relatedTables)
        : this(
            name,
            new Lazy<IEnumerable<ITable>>(() => relatedTables.Tables),
            new Lazy<IEnumerable<IForeignKey>>(() => relatedTables.ForeignKeys)
        )
    { }

    private RandomSchema(
        IString name,
        Lazy<IEnumerable<ITable>> tables,
        Lazy<IEnumerable<IForeignKey>> foreignKeys
    )
    {
        Name = name;
        _tables = tables;
        _foreignKeys = foreignKeys;
    }

    public IString Name { get; }

    public IEnumerable<ITable> Tables => _tables.Value;

    public IEnumerable<IForeignKey> ForeignKeys => _foreignKeys.Value;

    public bool Equals(RandomSchema? other)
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
