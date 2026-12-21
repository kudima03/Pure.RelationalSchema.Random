using Pure.Primitives.Bool;
using Pure.Primitives.Number;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Random;

using Random = System.Random;

internal sealed record RandomRelatedTables
{
    private readonly Lazy<(ITable[] Tables, IForeignKey[] ForeignKeys)> _lazyRelation;

    public RandomRelatedTables(IEnumerable<ITable> tables, Random random)
        : this(tables, x => RandomLinks(x, random), random) { }

    public RandomRelatedTables(
        IEnumerable<ITable> tables,
        IEnumerable<(int Referencing, int Referenced)> links,
        Random random
    )
        : this(tables, _ => links, random) { }

    private RandomRelatedTables(
        IEnumerable<ITable> tables,
        Func<ITable[], IEnumerable<(int Referencing, int Referenced)>> links,
        Random random
    )
        : this(
            new Lazy<(ITable[] Tables, IForeignKey[] ForeignKeys)>(() =>
            {
                ITable[] materialized = [.. tables];
                return Relate(materialized, links(materialized), random);
            })
        )
    { }

    private RandomRelatedTables(
        Lazy<(ITable[] Tables, IForeignKey[] ForeignKeys)> relation
    )
    {
        _lazyRelation = relation;
    }

    public IEnumerable<ITable> Tables => _lazyRelation.Value.Tables;

    public IEnumerable<IForeignKey> ForeignKeys => _lazyRelation.Value.ForeignKeys;

    private static IEnumerable<(int Referencing, int Referenced)> RandomLinks(
        ITable[] tables,
        Random random
    )
    {
        int[] referenceable =
        [
            .. Enumerable.Range(0, tables.Length).Where(x => tables[x].Columns.Any()),
        ];
        int count = referenceable.Length == 0 ? 0 : random.Next(1, 10);
        for (int i = 0; i < count; i++)
        {
            yield return (
                random.Next(tables.Length),
                referenceable[random.Next(referenceable.Length)]
            );
        }
    }

    private static (ITable[] Tables, IForeignKey[] ForeignKeys) Relate(
        ITable[] tables,
        IEnumerable<(int Referencing, int Referenced)> links,
        Random random
    )
    {
        List<IColumn>[] columns = [.. tables.Select(x => x.Columns.ToList())];
        List<IIndex>[] indexes = [.. tables.Select(x => x.Indexes.ToList())];
        List<(int, IEnumerable<IColumn>, int, IEnumerable<IColumn>)> foreignKeys = [];

        foreach ((int referencing, int referenced) in links)
        {
            IColumn[] referencedColumns =
            [
                .. new RandomColumnsSubset(columns[referenced], random),
            ];

            List<IColumn> referencingColumns = [];

            foreach (IColumn referencedColumn in referencedColumns)
            {
                IColumn[] matches =
                [
                    .. columns[referencing]
                        .Where(x =>
                            x.Type.Name.TextValue == referencedColumn.Type.Name.TextValue
                            && !referencingColumns.Contains(
                                x,
                                ReferenceEqualityComparer.Instance
                            )
                        ),
                ];

                IColumn referencingColumn =
                    matches.Length == 0
                        ? new RandomColumn(
                            new RandomUniqueNames(
                                new UShort(1),
                                columns[referencing].Select(x => x.Name),
                                random
                            ).ToArray()[0],
                            referencedColumn.Type
                        )
                        : matches[random.Next(matches.Length)];

                if (matches.Length == 0)
                {
                    columns[referencing].Add(referencingColumn);
                }

                referencingColumns.Add(referencingColumn);
            }

            if (
                foreignKeys.Any(x =>
                    x.Item2.SequenceEqual(
                        referencingColumns,
                        ReferenceEqualityComparer.Instance
                    )
                    && x.Item4.SequenceEqual(
                        referencedColumns,
                        ReferenceEqualityComparer.Instance
                    )
                )
            )
            {
                continue;
            }

            foreignKeys.Add(
                (referencing, [.. referencingColumns], referenced, referencedColumns)
            );

            IIndex uniqueIndex = new RandomIndex(new True(), referencedColumns);

            if (!indexes[referenced].Any(x => new SameIndex(x, uniqueIndex).BoolValue))
            {
                indexes[referenced].Add(uniqueIndex);
            }
        }

        ITable[] related =
        [
            .. tables.Select((x, i) => new RandomTable(x.Name, columns[i], indexes[i])),
        ];

        return (
            related,
            [
                .. foreignKeys.Select(x => new RandomForeignKey(
                    related[x.Item1],
                    x.Item2,
                    related[x.Item3],
                    x.Item4
                )),
            ]
        );
    }
}
