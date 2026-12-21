using Pure.Primitives.Abstractions.Bool;
using Pure.RelationalSchema.Abstractions.Index;

namespace Pure.RelationalSchema.Random;

internal sealed record SameIndex : IBool
{
    private readonly IIndex _first;

    private readonly IIndex _second;

    public SameIndex(IIndex first, IIndex second)
    {
        _first = first;
        _second = second;
    }

    public bool BoolValue =>
        _first.IsUnique.BoolValue == _second.IsUnique.BoolValue
        && _first.Columns.SequenceEqual(
            _second.Columns,
            ReferenceEqualityComparer.Instance
        );
}
