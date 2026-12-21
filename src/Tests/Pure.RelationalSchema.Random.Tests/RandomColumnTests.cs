using Pure.HashCodes;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomColumnTests
{
    [Fact]
    public void DefaultConstructorProduceNameOf1To9Symbols()
    {
        IEnumerable<int> lengths = Enumerable
            .Range(0, 300)
            .Select(_ => new RandomColumn().Name.TextValue.Length);

        Assert.Equal(Enumerable.Range(1, 9), lengths.Distinct().Order());
    }

    [Fact]
    public void InitializeFromRandomName()
    {
        RandomString randomName = new RandomString(new UShort(10));

        IColumn column = new RandomColumn(randomName);

        Assert.Equal(
            new DeterminedHash(randomName),
            new DeterminedHash(column.Name),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void InitializeFromRandomColumnType()
    {
        RandomColumnType randomColumnType = new RandomColumnType();

        IColumn column = new RandomColumn(randomColumnType);

        Assert.Equal(
            new ColumnTypeHash(randomColumnType),
            new ColumnTypeHash(column.Type),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void InitializeTypeAsCached()
    {
        IColumn column = new RandomColumn();

        Assert.Equal(
            new ColumnTypeHash(column.Type),
            new ColumnTypeHash(column.Type),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void InitializeNameAsCached()
    {
        IColumn column = new RandomColumn();

        Assert.Equal(
            new DeterminedHash(column.Name),
            new DeterminedHash(column.Name),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        Random random = new Random();

        IEnumerable<IColumn> randomColumns = Enumerable
            .Range(0, 10)
            .Select(_ => new RandomColumn(random));

        IEnumerable<IColumn> randomColumnsWithoutEmptyFields =
        [
            .. randomColumns.Where(x => x.Name.Any() && x.Type.Name.Any()),
        ];

        Assert.Equal(
            randomColumnsWithoutEmptyFields.Count(),
            randomColumnsWithoutEmptyFields
                .Select(x => new ColumnHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceRandomValues()
    {
        IEnumerable<IColumn> randomColumns = Enumerable
            .Range(0, 10)
            .Select(_ => new RandomColumn());

        IEnumerable<IColumn> randomColumnsWithoutEmptyFields =
        [
            .. randomColumns.Where(x => x.Name.Any() && x.Type.Name.Any()),
        ];

        Assert.Equal(
            randomColumnsWithoutEmptyFields.Count(),
            randomColumnsWithoutEmptyFields
                .Select(x => new ColumnHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceNamesOf1To9SymbolsFromRandom()
    {
        IColumn[] columns =
        [
            .. Enumerable
                .Range(0, 300)
                .Select(seed => new RandomColumn(new Random(seed))),
        ];

        Assert.Equal(
            Enumerable.Range(1, 9),
            columns.Select(x => x.Name.TextValue.Length).Distinct().Order()
        );
        Assert.Equal(
            Enumerable.Range(1, 9),
            columns.Select(x => x.Type.Name.TextValue.Length).Distinct().Order()
        );
    }

    [Fact]
    public void ProduceNameOf1To9SymbolsFromColumnType()
    {
        IEnumerable<int> lengths = Enumerable
            .Range(0, 300)
            .Select(seed =>
                new RandomColumn(new RandomColumnType(), new Random(seed))
                    .Name
                    .TextValue
                    .Length
            );

        Assert.Equal(Enumerable.Range(1, 9), lengths.Distinct().Order());
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomColumn().Equals(new RandomColumn())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomColumn().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomColumn().GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomColumn().ToString());
    }
}
