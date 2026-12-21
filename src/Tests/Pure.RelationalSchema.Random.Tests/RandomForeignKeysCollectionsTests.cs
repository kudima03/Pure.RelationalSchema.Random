using System.Collections;
using Pure.Primitives.Number;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomForeignKeysCollectionsTests
{
    [Fact]
    public void DefaultConstructorProduceLessThan100Values()
    {
        IEnumerable<IForeignKey> randoms = new RandomForeignKeysCollection();

        Assert.True(randoms.Count() < 10);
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
