using System.Collections;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

internal sealed record RandomUniqueNames : IEnumerable<IString>
{
    private readonly INumber<ushort> _count;

    private readonly IEnumerable<IString> _takenNames;

    private readonly Random _random;

    public RandomUniqueNames(INumber<ushort> count, Random random)
        : this(count, [], random) { }

    public RandomUniqueNames(
        INumber<ushort> count,
        IEnumerable<IString> takenNames,
        Random random
    )
    {
        _count = count;
        _takenNames = takenNames;
        _random = random;
    }

    public IEnumerator<IString> GetEnumerator()
    {
        HashSet<string> taken = new HashSet<string>(
            _takenNames.Select(x => x.TextValue),
            StringComparer.Ordinal
        );
        int produced = 0;
        while (produced < _count.NumberValue)
        {
            IString name = new RandomName(_random);
            if (taken.Add(name.TextValue))
            {
                produced++;
                yield return name;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
