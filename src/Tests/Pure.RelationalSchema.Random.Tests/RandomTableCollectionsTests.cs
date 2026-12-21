using System.Collections;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomTableCollectionsTests
{
    [Fact]
    public void DefaultConstructorProduce1To9Values()
    {
        IEnumerable<int> counts = Enumerable
            .Range(0, 300)
            .Select(_ => new RandomTablesCollection().Count());

        Assert.Equal(Enumerable.Range(1, 9), counts.Distinct().Order());
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        const ushort count = 10;

        IEnumerable randoms = new RandomTablesCollection(new UShort(count));

        ICollection<ITable> castedIndexes = [];

        foreach (object index in randoms)
        {
            ITable castedIndex = (ITable)index;
            castedIndexes.Add(castedIndex);
        }

        Assert.Equal(count, castedIndexes.Count);
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        IEnumerable<ITable> randoms = new RandomTablesCollection(
            new UShort(5),
            new Random()
        );

        IEnumerable<ITable> randomsWithNotEmptyFields =
        [
            .. randoms.Where(x => x.Columns.Any() && x.Indexes.Any() && x.Name.Any()),
        ];

        Assert.Equal(
            randomsWithNotEmptyFields.Count(),
            randomsWithNotEmptyFields
                .Select(x => new TableHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceRandomValues()
    {
        IEnumerable<ITable> randoms = new RandomTablesCollection(new UShort(5));

        IEnumerable<ITable> randomsWithNotEmptyFields =
        [
            .. randoms.Where(x => x.Columns.Any() && x.Indexes.Any() && x.Name.Any()),
        ];

        Assert.Equal(
            randomsWithNotEmptyFields.Count(),
            randomsWithNotEmptyFields
                .Select(x => new TableHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceValidTables()
    {
        Assert.All(Enumerable.Range(0, 300), seed =>
        {
            ITable[] tables = [.. new RandomTablesCollection(new Random(seed))];
            StructuralRules.AssertUniqueNames(tables.Select(x => x.Name));
            Assert.All(tables, StructuralRules.AssertTable);
        });
    }

    [Fact]
    public void ProduceUniqueNamesForLargeCount()
    {
        IEnumerable<ITable> tables = new RandomTablesCollection(
            new UShort(5000),
            new Random(1)
        );

        StructuralRules.AssertUniqueNames(tables.Select(x => x.Name));
    }

    [Fact]
    public void ProduceUniqueNamesFromGivenParts()
    {
        const int count = 5000;

        IEnumerable<ITable> tables = new RandomTablesCollection(
            new UShort(count),
            Enumerable.Range(0, count).Select(_ => new RandomColumnsCollection()),
            Enumerable.Range(0, count).Select(_ => new RandomIndexesCollection()),
            new Random(1)
        );

        StructuralRules.AssertUniqueNames(tables.Select(x => x.Name));
        Assert.All(tables, x => StructuralRules.AssertName(x.Name));
    }

    [Fact]
    public void ProduceTablesFromGivenPartsWithSharedProvider()
    {
        IEnumerable<ITable> tables = new RandomTablesCollection(
            new UShort(2),
            [new RandomColumnsCollection(), new RandomColumnsCollection()],
            [new RandomIndexesCollection(), new RandomIndexesCollection()]
        );

        Assert.Equal(2, tables.Count());
    }

    [Fact]
    public void ProduceEmptyCollectionFromZeroCount()
    {
        Assert.Empty(new RandomTablesCollection(new UShort(0)));
    }

    [Fact]
    public void ThrowsExceptionWhenColumnsCountLess()
    {
        IEnumerable<ITable> tables = new RandomTablesCollection(
            new UShort(2),
            [new RandomColumnsCollection()],
            [new RandomIndexesCollection(), new RandomIndexesCollection()]
        );

        ArgumentException exception = Assert.Throws<ArgumentException>(() =>
            tables.Count()
        );

        Assert.Equal("count", exception.ParamName);
        Assert.StartsWith(
            "Fewer names, columns or indexes than count.",
            exception.Message
        );
    }

    [Fact]
    public void ThrowsExceptionWhenIndexesCountLess()
    {
        IEnumerable<ITable> tables = new RandomTablesCollection(
            new UShort(2),
            [new RandomColumnsCollection(), new RandomColumnsCollection()],
            [new RandomIndexesCollection()]
        );

        _ = Assert.Throws<ArgumentException>(() => tables.Count());
    }

    [Fact]
    public void ThrowsExceptionWhenNamesCountLess()
    {
        IEnumerable<ITable> tables = new RandomTablesCollection(
            new UShort(2),
            new RandomStringCollection(new UShort(1)),
            [new RandomColumnsCollection(), new RandomColumnsCollection()],
            [new RandomIndexesCollection(), new RandomIndexesCollection()]
        );

        _ = Assert.Throws<ArgumentException>(() => tables.Count());
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomTablesCollection().Equals(new RandomTablesCollection())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomTablesCollection().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomTablesCollection().GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomTablesCollection().ToString()
        );
    }
}
