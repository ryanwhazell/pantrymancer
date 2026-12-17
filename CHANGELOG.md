# Changelog

All notable changes to Pantrymancer are recorded here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- This changelog, a pull request template, and workflow and versioning notes in
  the README. (#3)
- App shell with top navigation and placeholder pages for Pantry, What can I
  make, Dishes and Catalog. Unknown URLs open Pantry. (#4)
- Error banner that appears when the API can't be reached or fails. (#4)
- API explorer (Scalar) at `/scalar` in Development. (#5)
- `GET /api/ingredients`, with optional `search` and `category` filters, and
  `GET /api/ingredients/{id}`. (#6)

### Changed

- The stack-check page moved from `/` to `/status`. (#4)
- API errors are returned as ProblemDetails JSON, and unhandled exceptions no
  longer expose stack traces, even in Development. (#5)

## [0.0.1] - 2026-12-17

### Added

- .NET 10 API scaffold in three layers (Domain, Infrastructure, Api). (#1)
- EF Core + SQLite data model for cuisines, ingredients, dishes, dish components
  and pantry items, with an initial migration and starter data. (#1)
- `GET /api/health`, which reports the runtime, database connection and row
  counts. (#1)
- Angular 22 client with a stack-check page that calls the API. (#1)
- GitHub Actions CI that builds and tests the API and the client. (#1)

### Changed

- The solution can be built and run with a newer .NET SDK or runtime, such as
  .NET 11. The projects still target .NET 10. (#2)

[Unreleased]: https://github.com/ryanwhazell/pantrymancer/compare/v0.0.1...HEAD
[0.0.1]: https://github.com/ryanwhazell/pantrymancer/releases/tag/v0.0.1
