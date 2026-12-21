using System.Collections;
using Pure.Primitives.Number;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomIndexesCollectionTests
{
    [Fact]
    public void DefaultConstructorProduce1To9Values()
    {
        IEnumerable<int> counts = Enumerable
            .Range(0, 300)
            .Select(_ => new RandomIndexesCollection().Count());

        Assert.Equal(Enumerable.Range(1, 9), counts.Distinct().Order());
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        const int count = 10;

        IEnumerable randoms = new RandomIndexesCollection(new UShort(count));

        ICollection<IIndex> castedIndexes = [];

        foreach (object index in randoms)
        {
            IIndex castedIndex = (IIndex)index;
            castedIndexes.Add(castedIndex);
        }

        Assert.Equal(count, castedIndexes.Count);
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        IEnumerable<IIndex> randoms = new RandomIndexesCollection(
            new UShort(10),
            new Random()
        );

        IEnumerable<IIndex> randomsWithNotEmptyFields =
        [
            .. randoms.Where(x => x.Columns.Any()),
        ];

        Assert.Equal(
            randomsWithNotEmptyFields.Count(),
            randomsWithNotEmptyFields
                .Select(x => new IndexHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceRandomValues()
    {
        IEnumerable<IIndex> randoms = new RandomIndexesCollection(new UShort(10));

        IEnumerable<IIndex> randomsWithNotEmptyFields =
        [
            .. randoms.Where(x => x.Columns.Any()),
        ];

        Assert.Equal(
            randomsWithNotEmptyFields.Count(),
            randomsWithNotEmptyFields
                .Select(x => new IndexHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceIndexesWithColumns()
    {
        Assert.All(
            Enumerable
                .Range(0, 300)
                .SelectMany(seed => new RandomIndexesCollection(new Random(seed))),
            index => StructuralRules.AssertColumns(index.Columns)
        );
    }

    [Fact]
    public void ProduceEmptyCollectionFromZeroCount()
    {
        Assert.Empty(new RandomIndexesCollection(new UShort(0)));
    }

    [Fact]
    public void ProduceIndexesFromGivenColumns()
    {
        IEnumerable<IIndex> indexes = new RandomIndexesCollection(
            new UShort(2),
            [
                new RandomColumnsCollection(new UShort(3)),
                new RandomColumnsCollection(new UShort(4)),
            ]
        );

        Assert.Equal([3, 4], indexes.Select(x => x.Columns.Count()));
    }

    [Fact]
    public void ThrowsExceptionWhenColumnsCountLess()
    {
        IEnumerable<IIndex> indexes = new RandomIndexesCollection(
            new UShort(2),
            [new RandomColumnsCollection()]
        );

        _ = Assert.Throws<ArgumentException>(() => indexes.Count());
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomIndexesCollection().Equals(new RandomIndexesCollection())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomIndexesCollection().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomIndexesCollection().GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomIndexesCollection().ToString()
        );
    }
}
