using System.Collections;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Number;
using Pure.Primitives.Random.String;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

internal sealed record RandomName : IString
{
    private readonly IString _name;

    public RandomName(Random random)
        : this(
            new RandomString(
                new RandomUShort(new UShort(1), new UShort(10), random),
                random
            )
        )
    { }

    private RandomName(IString name)
    {
        _name = name;
    }

    public string TextValue => _name.TextValue;

    public IEnumerator<IChar> GetEnumerator()
    {
        return _name.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
