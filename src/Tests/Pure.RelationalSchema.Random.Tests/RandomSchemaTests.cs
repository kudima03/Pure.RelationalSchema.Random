using Pure.HashCodes;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Random.Tests;

using Random = System.Random;

public sealed record RandomSchemaTests
{
    [Fact]
    public void DefaultConstructorProduceNameOf1To9Symbols()
    {
        IEnumerable<int> lengths = Enumerable
            .Range(0, 300)
            .Select(_ => new RandomSchema().Name.TextValue.Length);

        Assert.Equal(Enumerable.Range(1, 9), lengths.Distinct().Order());
    }

    [Fact]
    public void InitializeNameAsCached()
    {
        ISchema schema = new RandomSchema();

        Assert.Equal(
            new DeterminedHash(schema.Name),
            new DeterminedHash(schema.Name),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void InitializeTablesAsCached()
    {
        ISchema schema = new RandomSchema();

        Assert.Equal(
            new DeterminedHash(schema.Tables.Select(x => new TableHash(x))),
            new DeterminedHash(schema.Tables.Select(x => new TableHash(x))),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void InitializeForeignKeysAsCached()
    {
        ISchema schema = new RandomSchema();

        Assert.Equal(
            new DeterminedHash(schema.ForeignKeys.Select(x => new ForeignKeyHash(x))),
            new DeterminedHash(schema.ForeignKeys.Select(x => new ForeignKeyHash(x))),
            new DeterminedHashEqualityComparer()
        );
    }

    [Fact]
    public void ProduceRandomValuesWithSharedProvider()
    {
        Random random = new Random();

        IEnumerable<ISchema> randoms = Enumerable
            .Range(0, 5)
            .Select(_ => new RandomSchema(random));

        IEnumerable<ISchema> randomsWithNotEmptyFields =
        [
            .. randoms.Where(x => x.ForeignKeys.Any() && x.Tables.Any() && x.Name.Any()),
        ];

        Assert.Equal(
            randomsWithNotEmptyFields.Count(),
            randomsWithNotEmptyFields
                .Select(x => new SchemaHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceRandomValues()
    {
        IEnumerable<ISchema> randoms = Enumerable
            .Range(0, 5)
            .Select(_ => new RandomSchema());

        IEnumerable<ISchema> randomsWithNotEmptyFields =
        [
            .. randoms.Where(x => x.ForeignKeys.Any() && x.Tables.Any() && x.Name.Any()),
        ];

        Assert.Equal(
            randomsWithNotEmptyFields.Count(),
            randomsWithNotEmptyFields
                .Select(x => new SchemaHash(x))
                .Distinct(new DeterminedHashEqualityComparer())
                .Count()
        );
    }

    [Fact]
    public void ProduceValidSchemas()
    {
        Assert.All(Enumerable.Range(0, 300), seed =>
            StructuralRules.AssertSchema(new RandomSchema(new Random(seed)))
        );
    }

    [Fact]
    public void DefaultConstructorProduceValidSchemas()
    {
        Assert.All(Enumerable.Range(0, 50), _ =>
            StructuralRules.AssertSchema(new RandomSchema())
        );
    }

    [Fact]
    public void ProduceForeignKeysOfEveryKind()
    {
        ISchema[] schemas =
        [
            .. Enumerable
                .Range(0, 300)
                .Select(seed => new RandomSchema(new Random(seed))),
        ];

        IForeignKey[] foreignKeys = [.. schemas.SelectMany(x => x.ForeignKeys)];

        Assert.Equal(
            Enumerable.Range(1, 9),
            schemas.Select(x => x.ForeignKeys.Count()).Distinct().Order()
        );
        Assert.Contains(foreignKeys, x =>
            ReferenceEquals(x.ReferencingTable, x.ReferencedTable)
        );
        Assert.Contains(foreignKeys, x =>
            !ReferenceEquals(x.ReferencingTable, x.ReferencedTable)
        );
        Assert.Contains(foreignKeys, x =>
            x.ReferencedTable.Columns.Count() > 1
            && x.ReferencedColumns.Count() == x.ReferencedTable.Columns.Count()
        );
    }

    [Fact]
    public void ProduceForeignKeysSharingReferencedColumns()
    {
        Assert.Contains(
            Enumerable.Range(0, 300).Select(seed => new RandomSchema(new Random(seed))),
            schema =>
                schema.ForeignKeys.Any(first =>
                    schema.ForeignKeys.Any(second =>
                        !ReferenceEquals(first, second)
                        && first.ReferencedColumns.SequenceEqual(
                            second.ReferencedColumns,
                            ReferenceEqualityComparer.Instance
                        )
                    )
                )
        );
    }

    [Fact]
    public void ReuseMatchingColumns()
    {
        Assert.Contains(
            Enumerable.Range(0, 300).Select(seed => new RandomSchema(new Random(seed))),
            schema =>
                schema.ForeignKeys.Any(x =>
                    ReferenceEquals(x.ReferencingTable, x.ReferencedTable)
                    && x.ReferencingColumns.Intersect(
                            x.ReferencedColumns,
                            ReferenceEqualityComparer.Instance
                        )
                        .Any()
                )
        );
    }

    [Fact]
    public void DeriveForeignKeysFromGivenTables()
    {
        Assert.All(Enumerable.Range(0, 100), seed =>
        {
            ISchema schema = new RandomSchema(
                new RandomTablesCollection(new UShort(3), new Random(seed)),
                new Random(seed)
            );
            Assert.Equal(3, schema.Tables.Count());
            StructuralRules.AssertSchema(schema);
        });
    }

    [Fact]
    public void DeriveForeignKeysFromGivenTablesWithSharedProvider()
    {
        StructuralRules.AssertSchema(new RandomSchema(new RandomTablesCollection()));
    }

    [Fact]
    public void DeriveForeignKeysFromGivenNameAndTables()
    {
        RandomString name = new RandomString(new UShort(5));

        ISchema schema = new RandomSchema(name, new RandomTablesCollection());

        Assert.Same(name, schema.Name);
        StructuralRules.AssertSchemaParts(schema);
        Assert.NotEmpty(schema.ForeignKeys);
    }

    [Fact]
    public void ProduceValidPartsFromGivenName()
    {
        RandomString name = new RandomString(new UShort(5));

        ISchema schema = new RandomSchema(name);

        Assert.Same(name, schema.Name);
        StructuralRules.AssertSchemaParts(schema);
        Assert.NotEmpty(schema.ForeignKeys);
    }

    [Fact]
    public void ProduceNameOf1To9SymbolsFromGivenTables()
    {
        IEnumerable<int> lengths = Enumerable
            .Range(0, 300)
            .Select(seed =>
                new RandomSchema(
                    new RandomTablesCollection(new UShort(0)),
                    new Random(seed)
                )
                    .Name
                    .TextValue
                    .Length
            );

        Assert.Equal(Enumerable.Range(1, 9), lengths.Distinct().Order());
    }

    [Fact]
    public void ProduceNoForeignKeysWithoutTables()
    {
        ISchema schema = new RandomSchema(new RandomTablesCollection(new UShort(0)));

        Assert.Empty(schema.Tables);
        Assert.Empty(schema.ForeignKeys);
    }

    [Fact]
    public void ProduceNoForeignKeysWithoutColumns()
    {
        ISchema schema = new RandomSchema(
            new RandomTablesCollection(
                new UShort(2),
                [
                    new RandomColumnsCollection(new UShort(0)),
                    new RandomColumnsCollection(new UShort(0)),
                ],
                [
                    new RandomIndexesCollection(new UShort(0)),
                    new RandomIndexesCollection(new UShort(0)),
                ]
            )
        );

        Assert.Equal(2, schema.Tables.Count());
        Assert.Empty(schema.ForeignKeys);
    }

    [Fact]
    public void ReferenceOnlyTablesWithColumns()
    {
        Assert.All(Enumerable.Range(0, 100), seed =>
        {
            ISchema schema = new RandomSchema(
                new RandomTablesCollection(
                    new UShort(2),
                    [
                        new RandomColumnsCollection(new UShort(0)),
                        new RandomColumnsCollection(new UShort(3)),
                    ],
                    [
                        new RandomIndexesCollection(new UShort(0)),
                        new RandomIndexesCollection(new UShort(0)),
                    ]
                ),
                new Random(seed)
            );
            Assert.NotEmpty(schema.ForeignKeys);
            Assert.All(schema.ForeignKeys, StructuralRules.AssertForeignKey);
            Assert.All(schema.ForeignKeys, x =>
                Assert.Same(schema.Tables.Last(), x.ReferencedTable)
            );
        });
    }

    [Fact]
    public void KeepGivenForeignKeys()
    {
        ISchema schema = new RandomSchema(
            new RandomTablesCollection(),
            new RandomForeignKeysCollection(new UShort(4))
        );

        Assert.Equal(4, schema.ForeignKeys.Count());
    }

    [Fact]
    public void KeepGivenNameTablesAndForeignKeys()
    {
        RandomString name = new RandomString(new UShort(5));

        ISchema schema = new RandomSchema(
            name,
            new RandomTablesCollection(new UShort(3)),
            new RandomForeignKeysCollection(new UShort(4))
        );

        Assert.Same(name, schema.Name);
        Assert.Equal(3, schema.Tables.Count());
        Assert.Equal(4, schema.ForeignKeys.Count());
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomSchema().Equals(new RandomSchema())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomSchema().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomSchema().GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomSchema().ToString());
    }
}
