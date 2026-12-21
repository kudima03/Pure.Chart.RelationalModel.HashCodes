# Changelog

All notable changes to Pure.Chart.RelationalModel.HashCodes are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.5.0.0] — 2026-12-21

### Changed

- **Breaking:** requires `Pure.HashCodes` 3.0.0, which changes every hash
  value. All four hash types produce different bytes than before; recompute
  any persisted hashes.
- **Breaking:** `AxisRelationalModelHash`, `ChartRelationalModelHash`,
  `ChartSeriesRelationalModelHash` and `ChartTypeRelationalModelHash` now
  throw `NotSupportedException` from `Equals`, `GetHashCode` and `ToString`.
  Before, `GetHashCode` and `Equals` with the same type threw only because
  the held hashes did, `Equals` with another type or `null` returned `false`,
  and `ToString` returned the type name. Compare hashes with `SequenceEqual`.

## [0.1.0-preview.4.0.0] — 2026-12-17

### Changed

- **`ChartSeriesRelationalModelHash`** now includes `Color` (a `#RRGGBB` hex
  string) in its hash, after `LineType`. Every field constructor takes a
  seventh `color` / `colorHash` argument, and the 6-argument overloads were
  removed. Hashes differ from previous versions. Requires
  `Pure.Chart.RelationalModel.Abstractions` 0.1.0-preview.8.0.0.

## [0.1.0-preview.3.1.0] — 2026-11-11

### Added

- Target framework `net11.0`.

### Changed

- Requires `Pure.Chart.RelationalModel.Abstractions`
  0.1.0-preview.7.1.0 and `Pure.HashCodes` 2.2.0.

## [0.1.0-preview.3.0.0] — 2026-10-23

### Changed

- **`ChartSeriesRelationalModelHash`** now includes `LineType` in its hash,
  after `YAxisSource`. Every field constructor takes a sixth `lineType` /
  `lineTypeHash` argument, and the 5-argument overloads were removed. Hashes
  differ from previous versions. Requires
  `Pure.Chart.RelationalModel.Abstractions` 0.1.0-preview.7.0.0.

### Added

- The package README is now included in the NuGet package.

### Fixed

- Assembly versions are now stamped from the release tag.

## [0.1.0-preview.2.0.0] — 2026-04-26

### Changed

- **`AxisRelationalModelHash`** no longer hashes a `chartId`. Its constructors
  are reduced to `(id, legend)` and the matching raw-primitive /
  pre-computed-hash overload combinations; the previous `chartId` /
  `chartIdHash` parameters have been removed from every overload.

## [0.1.0-preview.1.0.0] — 2026-04-19

### Changed

- **`SeriesRelationalModelHash`** renamed to **`ChartSeriesRelationalModelHash`**.
- Its model-based convenience constructor now takes
  `IChartSeriesRelationalModel` instead of `ISeriesRelationalModel`.

## [0.1.0-preview.0.2.0] — 2026-04-04

### Added

- Composable constructor overloads for `AxisRelationalModelHash`,
  `ChartRelationalModelHash`, `ChartTypeRelationalModelHash`, and
  `SeriesRelationalModelHash`: every hashed field can now independently be
  supplied as either a raw primitive (`IGuid` / `IString`) or a
  pre-computed `IDeterminedHash`, covering the full combinatorial set of
  overloads for each type.

## [0.1.0-preview.0.1.0] — 2026-03-23

### Added

- Initial release. Four `sealed record` types implementing `IDeterminedHash`
  from `Pure.HashCodes.Abstractions`, each producing a type-prefixed byte
  sequence that uniquely identifies a chart entity:
  - **`ChartRelationalModelHash`** — hashes Id, Title, Description, TypeId,
    XAxisId, YAxisId.
  - **`ChartTypeRelationalModelHash`** — hashes Id, Name.
  - **`AxisRelationalModelHash`** — hashes Id, ChartId, Legend.
  - **`SeriesRelationalModelHash`** — hashes Id, ChartId, Legend,
    XAxisSource, YAxisSource.
- Each type includes a convenience constructor accepting the matching
  `Pure.Chart.RelationalModel.Abstractions` entity interface (e.g.
  `IAxisRelationalModel`), alongside constructors taking raw primitives
  directly.
