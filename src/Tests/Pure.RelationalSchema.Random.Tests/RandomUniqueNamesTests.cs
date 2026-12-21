using System.Collections;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Number;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomUniqueNamesTests
{
    [Fact]
    public void ProduceNamesDifferentFromTakenNames()
    {
        IString[] taken = [.. new RandomUniqueNames(new UShort(3000), new Random(1))];

        IString[] produced =
        [
            .. new RandomUniqueNames(new UShort(3000), taken, new Random(2)),
        ];

        Assert.Equal(3000, produced.Length);
        StructuralRules.AssertUniqueNames([.. taken, .. produced]);
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        ICollection<IString> casted = [];

        foreach (
            object item in (IEnumerable)
                new RandomUniqueNames(new UShort(5), new Random(1))
        )
        {
            casted.Add((IString)item);
        }

        Assert.Equal(5, casted.Count);
    }
}
