using System.Collections;
using Pure.Primitives.Number;
using Pure.RelationalSchema.Abstractions.Column;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomColumnsSubsetTests
{
    [Fact]
    public void ProduceSubsetsOfEverySize()
    {
        IColumn[] columns = [.. new RandomColumnsCollection(new UShort(4))];

        IColumn[][] subsets =
        [
            .. Enumerable
                .Range(0, 300)
                .Select(seed =>
                    new RandomColumnsSubset(columns, new Random(seed)).ToArray()
                ),
        ];

        Assert.All(subsets, x => StructuralRules.AssertColumnsOf(x, columns));
        Assert.Equal(
            Enumerable.Range(1, 4),
            subsets.Select(x => x.Length).Distinct().Order()
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IColumn[] columns = [.. new RandomColumnsCollection(new UShort(4))];

        ICollection<IColumn> casted = [];

        foreach (
            object item in (IEnumerable)new RandomColumnsSubset(columns, new Random(1))
        )
        {
            casted.Add((IColumn)item);
        }

        StructuralRules.AssertColumnsOf(casted, columns);
    }
}
