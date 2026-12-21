using System.Collections;
using Pure.Primitives.Number;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomForeignKeysCollectionsTests
{
    [Fact]
    public void DefaultConstructorProduce1To9Values()
    {
        IEnumerable<int> counts = Enumerable
            .Range(0, 300)
            .Select(_ => new RandomForeignKeysCollection().Count());

        Assert.Equal(Enumerable.Range(1, 9), counts.Distinct().Order());
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        const ushort count = 10;

        IEnumerable randoms = new RandomForeignKeysCollection(new UShort(count));

        ICollection<IForeignKey> casted = [];

        foreach (object item in randoms)
        {
            IForeignKey castedItem = (IForeignKey)item;
            casted.Add(castedItem);
        }

        Assert.Equal(count, casted.Count);
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        const int count = 5;

        IEnumerable<IForeignKey> foreignKeys = new RandomForeignKeysCollection(
            new UShort(count),
            new Random()
        );

        Assert.Equal(
            count,
            foreignKeys
                .Select(x => new ForeignKeyHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceRandomValues()
    {
        const int count = 5;

        IEnumerable<IForeignKey> foreignKeys = new RandomForeignKeysCollection(
            new UShort(count)
        );

        Assert.Equal(
            count,
            foreignKeys
                .Select(x => new ForeignKeyHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceValidForeignKeys()
    {
        Assert.All(
            Enumerable
                .Range(0, 100)
                .SelectMany(seed => new RandomForeignKeysCollection(new Random(seed))),
            StructuralRules.AssertStandaloneForeignKey
        );
    }

    [Fact]
    public void ProduceEmptyCollectionFromZeroCount()
    {
        Assert.Empty(new RandomForeignKeysCollection(new UShort(0)));
    }

    [Fact]
    public void ProduceForeignKeysFromGivenParts()
    {
        IEnumerable<IForeignKey> foreignKeys = new RandomForeignKeysCollection(
            new UShort(2),
            new RandomTablesCollection(new UShort(2)),
            [new RandomColumnsCollection(), new RandomColumnsCollection()],
            new RandomTablesCollection(new UShort(2)),
            [new RandomColumnsCollection(), new RandomColumnsCollection()]
        );

        Assert.Equal(2, foreignKeys.Count());
    }

    [Fact]
    public void ThrowsExceptionWhenReferencingTablesCountLess()
    {
        IEnumerable<IForeignKey> foreignKeys = new RandomForeignKeysCollection(
            new UShort(2),
            new RandomTablesCollection(new UShort(1)),
            [new RandomColumnsCollection(), new RandomColumnsCollection()],
            new RandomTablesCollection(new UShort(2)),
            [new RandomColumnsCollection(), new RandomColumnsCollection()]
        );

        ArgumentException exception = Assert.Throws<ArgumentException>(() =>
            foreignKeys.Count()
        );

        Assert.Equal("count", exception.ParamName);
        Assert.StartsWith("Fewer tables or columns than count.", exception.Message);
    }

    [Fact]
    public void ThrowsExceptionWhenReferencingColumnsCountLess()
    {
        IEnumerable<IForeignKey> foreignKeys = new RandomForeignKeysCollection(
            new UShort(2),
            new RandomTablesCollection(new UShort(2)),
            [new RandomColumnsCollection()],
            new RandomTablesCollection(new UShort(2)),
            [new RandomColumnsCollection(), new RandomColumnsCollection()]
        );

        _ = Assert.Throws<ArgumentException>(() => foreignKeys.Count());
    }

    [Fact]
    public void ThrowsExceptionWhenReferencedTablesCountLess()
    {
        IEnumerable<IForeignKey> foreignKeys = new RandomForeignKeysCollection(
            new UShort(2),
            new RandomTablesCollection(new UShort(2)),
            [new RandomColumnsCollection(), new RandomColumnsCollection()],
            new RandomTablesCollection(new UShort(1)),
            [new RandomColumnsCollection(), new RandomColumnsCollection()]
        );

        _ = Assert.Throws<ArgumentException>(() => foreignKeys.Count());
    }

    [Fact]
    public void ThrowsExceptionWhenReferencedColumnsCountLess()
    {
        IEnumerable<IForeignKey> foreignKeys = new RandomForeignKeysCollection(
            new UShort(2),
            new RandomTablesCollection(new UShort(2)),
            [new RandomColumnsCollection(), new RandomColumnsCollection()],
            new RandomTablesCollection(new UShort(2)),
            [new RandomColumnsCollection()]
        );

        _ = Assert.Throws<ArgumentException>(() => foreignKeys.Count());
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomForeignKeysCollection().Equals(new RandomForeignKeysCollection())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomForeignKeysCollection().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomForeignKeysCollection().GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomForeignKeysCollection().ToString()
        );
    }
}
