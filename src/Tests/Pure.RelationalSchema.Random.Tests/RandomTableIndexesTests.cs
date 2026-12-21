using System.Collections;
using Pure.Primitives.Number;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomTableIndexesTests
{
    [Fact]
    public void ProduceNoIndexesWithoutColumns()
    {
        Assert.Empty(new RandomTableIndexes([], new Random(1)));
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IColumn[] columns = [.. new RandomColumnsCollection(new UShort(4))];

        ICollection<IIndex> casted = [];

        foreach (
            object item in (IEnumerable)new RandomTableIndexes(columns, new Random(1))
        )
        {
            casted.Add((IIndex)item);
        }

        Assert.NotEmpty(casted);
        Assert.All(casted, x => StructuralRules.AssertColumnsOf(x.Columns, columns));
    }
}
