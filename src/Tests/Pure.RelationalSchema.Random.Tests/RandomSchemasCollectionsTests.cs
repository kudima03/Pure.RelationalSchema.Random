using System.Collections;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomSchemasCollectionsTests
{
    [Fact]
    public void DefaultConstructorProduce1To9Values()
    {
        IEnumerable<int> counts = Enumerable
            .Range(0, 300)
            .Select(_ => new RandomSchemasCollection().Count());

        Assert.Equal(Enumerable.Range(1, 9), counts.Distinct().Order());
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        const ushort count = 10;

        IEnumerable randoms = new RandomSchemasCollection(new UShort(count));

        ICollection<ISchema> casted = [];

        foreach (object item in randoms)
        {
            ISchema castedItem = (ISchema)item;
            casted.Add(castedItem);
        }

        Assert.Equal(count, casted.Count);
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        IEnumerable<ISchema> randoms = new RandomSchemasCollection(
            new UShort(10),
            new Random()
        );

        IEnumerable<ISchema> randomsWithNotEmptyFields =
        [
            .. randoms.Where(x => x.ForeignKeys.Any() && x.Tables.Any() && x.Name.Any()),
        ];

        Assert.Equal(
            randomsWithNotEmptyFields.Count(),
            randomsWithNotEmptyFields
                .Select(x => new SchemaHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceRandomValues()
    {
        IEnumerable<ISchema> randoms = new RandomSchemasCollection(new UShort(10));

        IEnumerable<ISchema> randomsWithNotEmptyFields =
        [
            .. randoms.Where(x => x.ForeignKeys.Any() && x.Tables.Any() && x.Name.Any()),
        ];

        Assert.Equal(
            randomsWithNotEmptyFields.Count(),
            randomsWithNotEmptyFields
                .Select(x => new SchemaHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceValidSchemas()
    {
        Assert.All(Enumerable.Range(0, 50), seed =>
        {
            ISchema[] schemas = [.. new RandomSchemasCollection(new Random(seed))];
            StructuralRules.AssertUniqueNames(schemas.Select(x => x.Name));
            Assert.All(schemas, StructuralRules.AssertSchema);
        });
    }

    [Fact]
    public void ProduceUniqueNamesForLargeCount()
    {
        IEnumerable<ISchema> schemas = new RandomSchemasCollection(
            new UShort(5000),
            new Random(1)
        );

        StructuralRules.AssertUniqueNames(schemas.Select(x => x.Name));
    }

    [Fact]
    public void ProduceEmptyCollectionFromZeroCount()
    {
        Assert.Empty(new RandomSchemasCollection(new UShort(0)));
    }

    [Fact]
    public void ProduceSchemasFromGivenParts()
    {
        IEnumerable<ISchema> schemas = new RandomSchemasCollection(
            new UShort(2),
            new RandomStringCollection(new UShort(2)),
            [new RandomTablesCollection(), new RandomTablesCollection()],
            [new RandomForeignKeysCollection(), new RandomForeignKeysCollection()]
        );

        Assert.Equal(2, schemas.Count());
    }

    [Fact]
    public void ThrowsExceptionWhenNamesCountLess()
    {
        IEnumerable<ISchema> schemas = new RandomSchemasCollection(
            new UShort(2),
            new RandomStringCollection(new UShort(1)),
            [new RandomTablesCollection(), new RandomTablesCollection()],
            [new RandomForeignKeysCollection(), new RandomForeignKeysCollection()]
        );

        ArgumentException exception = Assert.Throws<ArgumentException>(() =>
            schemas.Count()
        );

        Assert.Equal("count", exception.ParamName);
        Assert.StartsWith(
            "Fewer names, tables or foreign keys than count.",
            exception.Message
        );
    }

    [Fact]
    public void ThrowsExceptionWhenTablesCountLess()
    {
        IEnumerable<ISchema> schemas = new RandomSchemasCollection(
            new UShort(2),
            new RandomStringCollection(new UShort(2)),
            [new RandomTablesCollection()],
            [new RandomForeignKeysCollection(), new RandomForeignKeysCollection()]
        );

        _ = Assert.Throws<ArgumentException>(() => schemas.Count());
    }

    [Fact]
    public void ThrowsExceptionWhenForeignKeysCountLess()
    {
        IEnumerable<ISchema> schemas = new RandomSchemasCollection(
            new UShort(2),
            new RandomStringCollection(new UShort(2)),
            [new RandomTablesCollection(), new RandomTablesCollection()],
            [new RandomForeignKeysCollection()]
        );

        _ = Assert.Throws<ArgumentException>(() => schemas.Count());
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomSchemasCollection().Equals(new RandomSchemasCollection())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomSchemasCollection().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomSchemasCollection().GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomSchemasCollection().ToString()
        );
    }
}
