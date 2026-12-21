# Changelog

All notable changes to Pure.RelationalSchema.Random are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [2.0.0] — 2026-12-21

### Changed

- **Breaking:** every generator that creates all parts of an object now creates a
  structurally valid one (#163). This reverses the 0.2.0 change that allowed empty
  names and collections by default:
  - Names have 1 to 9 characters, and default collections have 1 to 9 items. Some
    constructors produced names of up to 99 or 65,534 characters before.
  - Table names in a schema, column names in a table, and the names in
    `RandomTablesCollection`, `RandomColumnsCollection` and `RandomSchemasCollection`
    are unique.
  - A table has at least one column and one index. Index columns are columns of the
    same table, without repeats, and the indexes of a table are distinct.
  - Foreign keys of a `RandomSchema` refer to tables of that schema and to their
    columns. Both sides have the same number of columns, at least one, with matching
    types position by position. The referencing table gets a new column when it has
    no matching one, and the referenced table gets a unique index on the referenced
    columns.
  - A standalone `RandomForeignKey()` refers between two coherent tables of its own.
  - `RandomSchema` overloads that take tables but no foreign keys now generate the
    foreign keys between the given tables. `RandomTable(RandomColumnsCollection)`
    generates its indexes on the given columns, and
    `RandomTable(RandomIndexesCollection)` takes its columns from the given indexes.
  - Empty names and collections are still available through explicit counts, such as
    `new RandomColumnsCollection(new UShort(0))`. Overloads that take all parts from
    the caller do not check them.
- **Breaking:** removed the `RandomSchema` constructors that take foreign keys without
  tables: `RandomSchema(RandomForeignKeysCollection)`,
  `RandomSchema(RandomForeignKeysCollection, Random)`,
  `RandomSchema(RandomString, RandomForeignKeysCollection)` and
  `RandomSchema(RandomString, RandomForeignKeysCollection, Random)`. They invented
  tables the foreign keys could not refer to. Pass the tables too, or pass only the
  tables and let the schema generate the foreign keys.
- **Breaking:** `Equals` now throws `NotSupportedException` on every type, as
  `GetHashCode` and `ToString` already did. This also affects `==` and `!=` between two
  different instances of the same concrete type, `x == null` on a non-null variable of
  a concrete type (use `x is null` instead), and APIs that call `Equals` internally,
  such as `List<T>.Contains`. Compare determined hashes instead.
- The collections that take all parts from the caller now throw `ArgumentException`
  with a message and the `count` parameter name when a part runs out.
- Updated the `Pure.Primitives.Random` dependency from 0.10.0 to 1.0.0, which brings
  `Pure.Primitives` 4.1.0.

### Fixed

- `RandomIndex()` now uses `Random.Shared` instead of creating a new `Random`.
- The README now lists `RandomIndex` and `RandomIndexesCollection` and names the
  `Pure.RelationalSchema.Abstractions` dependency.

## [1.3.0] — 2026-11-11

### Added

- Package now also targets `net11.0`.

### Changed

- Updated `Pure.Primitives.Random` dependency from 0.9.0 to 0.10.0.
- Updated `Pure.RelationalSchema.Abstractions` dependency from 1.2.0 to 1.3.0.

## [1.2.0] — 2026-10-22

### Changed

- Updated `Pure.Primitives.Random` dependency from 0.8.3 to 0.9.0.

### Added

- The NuGet package now includes `README.md` as its package readme.

## [1.1.1] — 2026-08-04

- Maintenance release: dependency and build updates.

## [1.1.0] — 2026-02-10

### Added

- Package now multi-targets `net7.0`, `net8.0`, `net9.0`, and `net10.0` (previously `net9.0` only).

## [1.0.0] — 2025-09-26

### Changed

- **Breaking:** `RandomForeignKey.ReferencingColumn` (`IColumn`) replaced by `ReferencingColumns`
  (`IEnumerable<IColumn>`); `ReferencedColumn` replaced by `ReferencedColumns` in the same way,
  reflecting multi-column foreign key support.
- **Breaking:** `RandomForeignKey`'s public constructor now takes `RandomColumnsCollection`
  parameters instead of single `RandomColumn` parameters.
- **Breaking:** `RandomForeignKeysCollection`'s constructor now takes
  `IEnumerable<RandomColumnsCollection>` instead of `RandomColumnsCollection` for referencing and
  referenced columns.

## [0.2.0] — 2025-08-31

### Changed

- Default constructors may now generate empty names and empty collections; previously the
  minimum generated length/count was 1.
- Random string lengths generated within a collection are now varied per item instead of shared
  across the whole collection.

## [0.1.0] — 2025-08-29

### Added

- Initial release: random-value generators for every structural element of a relational schema,
  implementing the corresponding `Pure.RelationalSchema.Abstractions` interfaces.
  - `RandomColumnType`, `RandomColumnTypesCollection`
  - `RandomColumn`, `RandomColumnsCollection`
  - `RandomIndex`, `RandomIndexesCollection`
  - `RandomForeignKey`, `RandomForeignKeysCollection`
  - `RandomTable`, `RandomTablesCollection`
  - `RandomSchema`, `RandomSchemasCollection`
- Each type exposes configurable constructors (element counts, name lengths) in addition to
  parameterless defaults.
