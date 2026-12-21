using Pure.HashCodes;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.ColumnType;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomColumnTypeTests
{
    [Fact]
    public void DefaultConstructorProduceNameOf1To9Symbols()
    {
        IEnumerable<int> lengths = Enumerable
            .Range(0, 300)
            .Select(_ => new RandomColumnType().Name.TextValue.Length);

        Assert.Equal(Enumerable.Range(1, 9), lengths.Distinct().Order());
    }

    [Fact]
    public void InitializeNameAsCached()
    {
        IColumnType columnType = new RandomColumnType();

        Assert.Equal(
            new DeterminedHash(columnType.Name),
            new DeterminedHash(columnType.Name),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        Random random = new Random();

        IEnumerable<IColumnType> randomColumnTypes = Enumerable
            .Range(0, 10)
            .Select(_ => new RandomColumnType(random));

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
    public void ProduceRandomValues()
    {
        const int count = 10;

        IEnumerable<IColumnType> randomColumnTypes = Enumerable
            .Range(0, count)
            .Select(_ => new RandomColumnType());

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
    public void ProduceNameOf1To9SymbolsFromRandom()
    {
        IEnumerable<int> lengths = Enumerable
            .Range(0, 300)
            .Select(seed => new RandomColumnType(new Random(seed)).Name.TextValue.Length);

        Assert.Equal(Enumerable.Range(1, 9), lengths.Distinct().Order());
    }

    [Fact]
    public void InitializeFromRandomName()
    {
        RandomString name = new RandomString(new UShort(5));

        Assert.Same(name, new RandomColumnType(name).Name);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomColumnType().Equals(new RandomColumnType())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomColumnType().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomColumnType().GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomColumnType().ToString());
    }
}
