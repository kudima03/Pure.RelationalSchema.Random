using System.Collections;
using Pure.Primitives.Abstractions.Char;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomNameTests
{
    [Fact]
    public void EnumeratesCharactersOfName()
    {
        RandomName name = new RandomName(new Random(1));

        Assert.Equal(name.TextValue, string.Concat(name.Select(x => x.CharValue)));
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        RandomName name = new RandomName(new Random(1));

        ICollection<IChar> casted = [];

        foreach (object item in (IEnumerable)name)
        {
            casted.Add((IChar)item);
        }

        Assert.Equal(name.TextValue, string.Concat(casted.Select(x => x.CharValue)));
    }
}
