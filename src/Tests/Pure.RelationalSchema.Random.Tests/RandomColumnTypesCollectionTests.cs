using System.Collections;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.ColumnType;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomColumnTypesCollectionTests
{
    [Fact]
    public void DefaultConstructorProduce1To9Values()
    {
        IEnumerable<int> counts = Enumerable
            .Range(0, 300)
            .Select(_ => new RandomColumnTypesCollection().Count());

        Assert.Equal(Enumerable.Range(1, 9), counts.Distinct().Order());
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        const int count = 100;

        IEnumerable randomColumnTypes = new RandomColumnTypesCollection(
            new UShort(count)
        );

        ICollection<IColumnType> castedColumnTypes = [];

        foreach (object columnType in randomColumnTypes)
        {
            IColumnType castedColumnType = (IColumnType)columnType;
            castedColumnTypes.Add(castedColumnType);
        }

        Assert.Equal(count, castedColumnTypes.Count);
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        IEnumerable<IColumnType> randomColumnTypes = new RandomColumnTypesCollection(
            new UShort(10)
        );

        IEnumerable<IColumnType> randomColumnTypesWithNotEmptyFields =
        [
            .. randomColumnTypes.Where(x => x.Name.Any()),
        ];

        Assert.Equal(
            randomColumnTypesWithNotEmptyFields.Count(),
            randomColumnTypes
                .Select(x => new ColumnTypeHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceRandomValues()
    {
        IEnumerable<IColumnType> randomColumnTypes = new RandomColumnTypesCollection(
            new UShort(10)
        );

        IEnumerable<IColumnType> randomColumnTypesWithNotEmptyFields =
        [
            .. randomColumnTypes.Where(x => x.Name.Any()),
        ];

        Assert.Equal(
            randomColumnTypesWithNotEmptyFields.Count(),
            randomColumnTypesWithNotEmptyFields
                .Select(x => new ColumnTypeHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void TrowsExceptionWhenNamesCountLess()
    {
        const int count = 100;

        IEnumerable<IColumnType> randomColumnTypes = new RandomColumnTypesCollection(
            new UShort(count),
            new RandomStringCollection(new UShort(count - 1), new UShort(50))
        );

        _ = Assert.Throws<ArgumentException>(() => randomColumnTypes.Count());
    }

    [Fact]
    public void ProduceNamesOf1To9Symbols()
    {
        IEnumerable<int> lengths = Enumerable
            .Range(0, 100)
            .SelectMany(seed => new RandomColumnTypesCollection(new Random(seed)))
            .Select(x => x.Name.TextValue.Length);

        Assert.Equal(Enumerable.Range(1, 9), lengths.Distinct().Order());
    }

    [Fact]
    public void ProduceEmptyCollectionFromZeroCount()
    {
        Assert.Empty(new RandomColumnTypesCollection(new UShort(0)));
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomColumnTypesCollection().Equals(new RandomColumnTypesCollection())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomColumnTypesCollection().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomColumnTypesCollection().GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomColumnTypesCollection().ToString()
        );
    }
}
