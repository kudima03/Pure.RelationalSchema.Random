using Pure.HashCodes;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomTableTests
{
    [Fact]
    public void DefaultConstructorProduceNameOf1To9Symbols()
    {
        IEnumerable<int> lengths = Enumerable
            .Range(0, 300)
            .Select(_ => new RandomTable().Name.TextValue.Length);

        Assert.Equal(Enumerable.Range(1, 9), lengths.Distinct().Order());
    }

    [Fact]
    public void InitializeNameAsCached()
    {
        ITable table = new RandomTable();

        Assert.Equal(
            new DeterminedHash(table.Name),
            new DeterminedHash(table.Name),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void InitializeColumnsAsCached()
    {
        ITable table = new RandomTable();

        Assert.Equal(
            new DeterminedHash(table.Columns.Select(x => new ColumnHash(x))),
            new DeterminedHash(table.Columns.Select(x => new ColumnHash(x))),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void InitializeIndexesAsCached()
    {
        ITable table = new RandomTable();

        Assert.Equal(
            new DeterminedHash(table.Indexes.Select(x => new IndexHash(x))),
            new DeterminedHash(table.Indexes.Select(x => new IndexHash(x))),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        Random random = new Random();

        IEnumerable<ITable> randoms = Enumerable
            .Range(0, 5)
            .Select(_ => new RandomTable(random));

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
        IEnumerable<ITable> randoms = Enumerable
            .Range(0, 5)
            .Select(_ => new RandomTable());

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
            StructuralRules.AssertTable(new RandomTable(new Random(seed)))
        );
    }

    [Fact]
    public void DefaultConstructorProduceValidTables()
    {
        Assert.All(Enumerable.Range(0, 100), _ =>
            StructuralRules.AssertTable(new RandomTable())
        );
    }

    [Fact]
    public void ProduceIndexesOfEverySize()
    {
        ITable[] tables =
        [
            .. Enumerable.Range(0, 300).Select(seed => new RandomTable(new Random(seed))),
        ];

        Assert.Equal(
            Enumerable.Range(1, 9),
            tables.Select(x => x.Indexes.Count()).Distinct().Order()
        );
        Assert.Contains(tables, table =>
            table.Columns.Count() > 1
            && table.Indexes.Any(x => x.Columns.Count() == table.Columns.Count())
        );
        Assert.Contains(tables, table =>
            table.Columns.Count() > 1 && table.Indexes.Any(x => x.Columns.Count() == 1)
        );
        Assert.Equal(
            [false, true],
            tables
                .SelectMany(x => x.Indexes)
                .Select(x => x.IsUnique.BoolValue)
                .Distinct()
                .Order()
        );
    }

    [Fact]
    public void ProduceIndexesInRandomColumnOrder()
    {
        Assert.Contains(
            Enumerable.Range(0, 100).Select(seed => new RandomTable(new Random(seed))),
            table =>
                table.Indexes.Any(index =>
                    !index
                        .Columns.Select(column =>
                            table
                                .Columns.TakeWhile(x => !ReferenceEquals(x, column))
                                .Count()
                        )
                        .SequenceEqual(
                            index
                                .Columns.Select(column =>
                                    table
                                        .Columns.TakeWhile(x =>
                                            !ReferenceEquals(x, column)
                                        )
                                        .Count()
                                )
                                .Order()
                        )
                )
        );
    }

    [Fact]
    public void ProduceIndexesFromGivenColumns()
    {
        Assert.All(Enumerable.Range(0, 100), seed =>
        {
            ITable table = new RandomTable(
                new RandomColumnsCollection(new UShort(3)),
                new Random(seed)
            );
            Assert.Equal(3, table.Columns.Count());
            StructuralRules.AssertTable(table);
        });
    }

    [Fact]
    public void ProduceIndexesFromGivenColumnsWithSharedProvider()
    {
        StructuralRules.AssertTable(new RandomTable(new RandomColumnsCollection()));
    }

    [Fact]
    public void ProduceNoIndexesWithoutColumns()
    {
        ITable table = new RandomTable(new RandomColumnsCollection(new UShort(0)));

        Assert.Empty(table.Columns);
        Assert.Empty(table.Indexes);
    }

    [Fact]
    public void ProduceColumnsFromGivenIndexes()
    {
        Assert.All(Enumerable.Range(0, 100), seed =>
        {
            ITable table = new RandomTable(
                new RandomIndexesCollection(new UShort(3), new Random(seed)),
                new Random(seed)
            );
            StructuralRules.AssertName(table.Name);
            StructuralRules.AssertColumns(table.Columns);
            Assert.Equal(3, table.Indexes.Count());
            Assert.All(table.Indexes, index =>
                StructuralRules.AssertColumnsOf(index.Columns, table.Columns)
            );
            Assert.Equal(
                table.Indexes.Sum(x => x.Columns.Count()),
                table.Columns.Count()
            );
        });
    }

    [Fact]
    public void ProduceColumnsFromGivenIndexesWithSharedProvider()
    {
        ITable table = new RandomTable(new RandomIndexesCollection());

        Assert.All(table.Indexes, index =>
            StructuralRules.AssertColumnsOf(index.Columns, table.Columns)
        );
    }

    [Fact]
    public void ProduceNameOf1To9SymbolsFromGivenParts()
    {
        IEnumerable<int> lengths = Enumerable
            .Range(0, 300)
            .Select(seed =>
                new RandomTable(
                    new RandomColumnsCollection(),
                    new RandomIndexesCollection(),
                    new Random(seed)
                )
                    .Name
                    .TextValue
                    .Length
            );

        Assert.Equal(Enumerable.Range(1, 9), lengths.Distinct().Order());
    }

    [Fact]
    public void KeepGivenColumnsAndIndexes()
    {
        ITable table = new RandomTable(
            new RandomColumnsCollection(new UShort(3)),
            new RandomIndexesCollection(new UShort(4))
        );

        StructuralRules.AssertName(table.Name);
        Assert.Equal(3, table.Columns.Count());
        Assert.Equal(4, table.Indexes.Count());
    }

    [Fact]
    public void KeepGivenNameColumnsAndIndexes()
    {
        RandomString name = new RandomString(new UShort(5));

        ITable table = new RandomTable(
            name,
            new RandomColumnsCollection(new UShort(3)),
            new RandomIndexesCollection(new UShort(4))
        );

        Assert.Same(name, table.Name);
        Assert.Equal(3, table.Columns.Count());
        Assert.Equal(4, table.Indexes.Count());
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomTable().Equals(new RandomTable())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomTable().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomTable().GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomTable().ToString());
    }
}
