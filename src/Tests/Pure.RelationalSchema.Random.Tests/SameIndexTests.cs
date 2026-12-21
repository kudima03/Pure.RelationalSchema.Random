using Pure.Primitives.Bool;
using Pure.Primitives.Number;
using Pure.RelationalSchema.Abstractions.Column;

namespace Pure.RelationalSchema.Random.Tests;

public sealed record SameIndexTests
{
    [Fact]
    public void HoldsForSameUniquenessAndColumns()
    {
        IColumn[] columns = [.. new RandomColumnsCollection(new UShort(3))];

        Assert.True(
            new SameIndex(
                new RandomIndex(new True(), columns),
                new RandomIndex(new True(), columns)
            ).BoolValue
        );
    }

    [Fact]
    public void NotHoldsForDifferentUniqueness()
    {
        IColumn[] columns = [.. new RandomColumnsCollection(new UShort(3))];

        Assert.False(
            new SameIndex(
                new RandomIndex(new True(), columns),
                new RandomIndex(new False(), columns)
            ).BoolValue
        );
    }

    [Fact]
    public void NotHoldsForDifferentColumnsOrder()
    {
        IColumn[] columns = [.. new RandomColumnsCollection(new UShort(3))];

        Assert.False(
            new SameIndex(
                new RandomIndex(new True(), columns),
                new RandomIndex(new True(), columns.Reverse())
            ).BoolValue
        );
    }

    [Fact]
    public void NotHoldsForEqualNamedColumnsOfAnotherTable()
    {
        IColumn[] columns = [.. new RandomColumnsCollection(new UShort(3))];

        Assert.False(
            new SameIndex(
                new RandomIndex(new True(), columns),
                new RandomIndex(
                    new True(),
                    columns.Select(x => new RandomColumn(x.Name, x.Type))
                )
            ).BoolValue
        );
    }
}
