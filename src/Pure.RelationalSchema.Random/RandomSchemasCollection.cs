using System.Collections;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

public sealed record RandomSchemasCollection : IEnumerable<ISchema>
{
    private readonly IEnumerable<ISchema> _schemas;

    public RandomSchemasCollection()
        : this(Random.Shared) { }

    public RandomSchemasCollection(Random random)
        : this(new RandomUShort(new UShort(1), new UShort(10), random), random) { }

    public RandomSchemasCollection(INumber<ushort> count)
        : this(count, Random.Shared) { }

    public RandomSchemasCollection(INumber<ushort> count, Random random)
        : this(
            new RandomUniqueNames(count, random).Select(name => new RandomSchema(
                name,
                new RandomTablesCollection(random),
                random
            ))
        )
    { }

    public RandomSchemasCollection(
        INumber<ushort> count,
        RandomStringCollection randomNames,
        IEnumerable<RandomTablesCollection> randomTables,
        IEnumerable<RandomForeignKeysCollection> randomForeignKeys
    )
        : this(Zip(count, randomNames, randomTables, randomForeignKeys)) { }

    private RandomSchemasCollection(IEnumerable<ISchema> schemas)
    {
        _schemas = schemas;
    }

    public IEnumerator<ISchema> GetEnumerator()
    {
        return _schemas.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private static IEnumerable<ISchema> Zip(
        INumber<ushort> count,
        IEnumerable<IString> names,
        IEnumerable<IEnumerable<ITable>> tables,
        IEnumerable<IEnumerable<IForeignKey>> foreignKeys
    )
    {
        using IEnumerator<IString> namesEnumerator = names.GetEnumerator();

        using IEnumerator<IEnumerable<ITable>> tablesEnumerator = tables.GetEnumerator();

        using IEnumerator<IEnumerable<IForeignKey>> foreignKeysEnumerator =
            foreignKeys.GetEnumerator();

        for (int i = 0; i < count.NumberValue; i++)
        {
            yield return !namesEnumerator.MoveNext()
            || !tablesEnumerator.MoveNext()
            || !foreignKeysEnumerator.MoveNext()
                ? throw new ArgumentException(
                    "Fewer names, tables or foreign keys than count.",
                    nameof(count)
                )
                : new RandomSchema(
                    namesEnumerator.Current,
                    tablesEnumerator.Current,
                    foreignKeysEnumerator.Current
                );
        }
    }

    public bool Equals(RandomSchemasCollection? other)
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
