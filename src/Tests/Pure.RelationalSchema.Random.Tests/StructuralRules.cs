using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Random.Tests;

internal static class StructuralRules
{
    public static void AssertName(IString name)
    {
        Assert.InRange(name.TextValue.Length, 1, 9);
    }

    public static void AssertUniqueNames(IEnumerable<IString> names)
    {
        string[] values = [.. names.Select(x => x.TextValue)];

        Assert.Equal(values.Length, values.Distinct(StringComparer.Ordinal).Count());
    }

    public static void AssertColumns(IEnumerable<IColumn> columns)
    {
        IColumn[] materialized = [.. columns];

        Assert.NotEmpty(materialized);
        AssertUniqueNames(materialized.Select(x => x.Name));

        foreach (IColumn column in materialized)
        {
            AssertName(column.Name);
            AssertName(column.Type.Name);
        }
    }

    public static void AssertColumnsOf(
        IEnumerable<IColumn> columns,
        IEnumerable<IColumn> tableColumns
    )
    {
        IColumn[] materialized = [.. columns];

        Assert.NotEmpty(materialized);
        Assert.Equal(
            materialized.Length,
            materialized.Distinct(ReferenceEqualityComparer.Instance).Count()
        );
        Assert.All(materialized, column =>
            Assert.Contains(column, tableColumns, ReferenceEqualityComparer.Instance)
        );
    }

    public static void AssertTable(ITable table)
    {
        AssertName(table.Name);
        AssertColumns(table.Columns);

        IIndex[] indexes = [.. table.Indexes];

        Assert.NotEmpty(indexes);

        foreach (IIndex index in indexes)
        {
            AssertColumnsOf(index.Columns, table.Columns);
        }

        Assert.Equal(
            indexes.Length,
            indexes
                .Select(x =>
                    (
                        x.IsUnique.BoolValue,
                        string.Join(',', x.Columns.Select(IndexOf(table.Columns)))
                    )
                )
                .Distinct()
                .Count()
        );
    }

    public static void AssertForeignKey(IForeignKey foreignKey)
    {
        IColumn[] referencing = [.. foreignKey.ReferencingColumns];
        IColumn[] referenced = [.. foreignKey.ReferencedColumns];

        Assert.NotEmpty(referencing);
        Assert.Equal(referencing.Length, referenced.Length);
        AssertColumnsOf(referencing, foreignKey.ReferencingTable.Columns);
        AssertColumnsOf(referenced, foreignKey.ReferencedTable.Columns);
        Assert.Equal(
            referencing.Select(x => x.Type.Name.TextValue),
            referenced.Select(x => x.Type.Name.TextValue)
        );
        Assert.Contains(foreignKey.ReferencedTable.Indexes, index =>
            index.IsUnique.BoolValue
            && index.Columns.SequenceEqual(referenced, ReferenceEqualityComparer.Instance)
        );
    }

    public static void AssertStandaloneForeignKey(IForeignKey foreignKey)
    {
        AssertTable(foreignKey.ReferencingTable);
        AssertTable(foreignKey.ReferencedTable);
        AssertUniqueNames([
            foreignKey.ReferencingTable.Name,
            foreignKey.ReferencedTable.Name,
        ]);
        AssertForeignKey(foreignKey);
    }

    public static void AssertSchema(ISchema schema)
    {
        AssertName(schema.Name);
        AssertSchemaParts(schema);
        Assert.NotEmpty(schema.Tables);
        Assert.NotEmpty(schema.ForeignKeys);
    }

    public static void AssertSchemaParts(ISchema schema)
    {
        ITable[] tables = [.. schema.Tables];
        IForeignKey[] foreignKeys = [.. schema.ForeignKeys];

        AssertUniqueNames(tables.Select(x => x.Name));

        foreach (ITable table in tables)
        {
            AssertTable(table);
        }

        foreach (IForeignKey foreignKey in foreignKeys)
        {
            Assert.Contains(
                foreignKey.ReferencingTable,
                tables,
                ReferenceEqualityComparer.Instance
            );
            Assert.Contains(
                foreignKey.ReferencedTable,
                tables,
                ReferenceEqualityComparer.Instance
            );
            AssertForeignKey(foreignKey);
        }

        Assert.Equal(
            foreignKeys.Length,
            foreignKeys
                .Select(x =>
                    string.Join(
                        ';',
                        IndexOf(tables)(x.ReferencingTable),
                        string.Join(
                            ',',
                            x.ReferencingColumns.Select(
                                IndexOf(x.ReferencingTable.Columns)
                            )
                        ),
                        IndexOf(tables)(x.ReferencedTable),
                        string.Join(
                            ',',
                            x.ReferencedColumns.Select(IndexOf(x.ReferencedTable.Columns))
                        )
                    )
                )
                .Distinct()
                .Count()
        );
    }

    private static Func<object, int> IndexOf(IEnumerable<object> items)
    {
        object[] materialized = [.. items];
        return item => Array.FindIndex(materialized, x => ReferenceEquals(x, item));
    }
}
