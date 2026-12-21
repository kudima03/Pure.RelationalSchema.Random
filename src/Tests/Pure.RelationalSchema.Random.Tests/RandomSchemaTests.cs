using Pure.HashCodes;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomSchemaTests
{
    [Fact]
    public void DefaultConstructorProduceNameLessThan100Symbols()
    {
        IEnumerable<ISchema> randoms = Enumerable
            .Range(0, 100)
            .Select(_ => new RandomSchema());

        Assert.True(randoms.All(x => x.Name.TextValue.Length < 10));
    }

    [Fact]
    public void InitializeNameAsCached()
    {
        ISchema schema = new RandomSchema();

        Assert.Equal(
            new DeterminedHash(schema.Name),
            new DeterminedHash(schema.Name),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void InitializeTablesAsCached()
    {
        ISchema schema = new RandomSchema();

        Assert.Equal(
            new DeterminedHash(schema.Tables.Select(x => new TableHash(x))),
            new DeterminedHash(schema.Tables.Select(x => new TableHash(x))),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void InitializeForeignKeysAsCached()
    {
        ISchema schema = new RandomSchema();

        Assert.Equal(
            new DeterminedHash(schema.ForeignKeys.Select(x => new ForeignKeyHash(x))),
            new DeterminedHash(schema.ForeignKeys.Select(x => new ForeignKeyHash(x))),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        Random random = new Random();

        IEnumerable<ISchema> randoms = Enumerable
            .Range(0, 5)
            .Select(_ => new RandomSchema(random));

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
        IEnumerable<ISchema> randoms = Enumerable
            .Range(0, 5)
            .Select(_ => new RandomSchema());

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
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomSchema().Equals(new RandomSchema())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomSchema().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomSchema().GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomSchema().ToString());
    }
}
