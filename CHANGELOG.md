# Changelog

All notable changes to Mileage are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

Releases up to 2.0.13 are described in the [GitHub release notes](https://github.com/bfren/mileage/releases).

## [Unreleased]

## [2.0.16] - 2026-12-29

### Changed

- Jeebs is updated to [9.4.7](https://github.com/bfren/jeebs/releases/tag/v9.4.7), which brings in a patched `Microsoft.Bcl.Cryptography`, so the direct reference to it is removed (#377).
- Npgsql is updated to [11.0.0](https://www.npgsql.org/doc/release-notes/11.0.html) through Jeebs. Remove `Multiplexing` and `Write Coalescing Buffer Threshold Bytes` from your connection string, as they are no longer supported (#377).

## [2.0.15] - 2026-12-29

### Added

- The Docker image is also built for `linux/arm64` (#369).

### Changed

- The Docker image is published to `quay.io/bfren/mileage` as well as Docker Hub (#369).
- Wrap is updated to [1.4.3](https://github.com/bfren/wrap/releases/tag/v1.4.3) and `Microsoft.Bcl.Cryptography` to [11.0.1](https://www.nuget.org/packages/Microsoft.Bcl.Cryptography/11.0.1) (#370).

### Removed

- `ghcr.io/bfren/mileage` is no longer updated: pull from `quay.io/bfren/mileage` or `bfren/mileage` instead (#369).

## [2.0.14] - 2026-12-19

### Changed

- Jeebs is updated to [9.4.6](https://github.com/bfren/jeebs/releases/tag/v9.4.6) and Rnd to [11.0.3](https://github.com/bfren/rnd/releases/tag/v11.0.3) (#365).

### Security

- `Microsoft.Bcl.Cryptography` is updated to 10.0.16, which fixes a high-severity denial of service vulnerability, [CVE-2026-128145](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) (#363).

[Unreleased]: https://github.com/bfren/mileage/compare/v2.0.16...HEAD
[2.0.16]: https://github.com/bfren/mileage/compare/v2.0.15...v2.0.16
[2.0.15]: https://github.com/bfren/mileage/compare/v2.0.14...v2.0.15
[2.0.14]: https://github.com/bfren/mileage/compare/v2.0.13...v2.0.14
