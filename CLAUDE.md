# Mileage - Development Guidelines for Claude Code

## Project Overview

**Mileage** is a simple mileage tracker and reporting app: users record journeys between places in their cars, with mileage rates, and get annual mileage and expenses reports. It is an ASP.NET Core Razor Pages app built on Jeebs (data, CQRS, auth) and Wrap, storing data in PostgreSQL, and is published as a Docker image (`bfren/mileage`, `ghcr.io/bfren/mileage`) when a release is published.

## Shared rules

The shared bfren .NET rules (build and test, EditorConfig, style checking, layout, culture, tests, issues and branches, before acting) come from the `dotnet` plugin in [bfren/dotnet](https://github.com/bfren/dotnet), turned on in `.claude/settings.json`. This file adds only what is specific to Mileage.

- The solution is `Mileage.slnx`. CI calls the shared `test.yml` with `style: false`, so the build is the only style check.
- The apps and test projects are excluded from Release builds of the solution, so run tests in Debug.
- Everything targets **net10.0**, built with the .NET 11 SDK pinned in `global.json`. `AnalysisLevel` is `10.0-recommended`: raise it with the target framework.
- File header: every C# file starts with the two-line `// Mileage Tracker…` / `// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022` header (IDE0073, an error in `src` and `apps`).
- The version of the app is in `Version`.

## Project Structure

```
/src/
  ├── Domain/                          # One folder per command or query (e.g. GetCar: query, handler, model)
  ├── Persistence/                     # Entities, tables, repositories, migrations (Simple.Migrations)
  ├── Persistence.Common/              # Shared persistence types and functions
  └── Persistence.Clients.PostgreSql/  # PostgreSQL client
/apps/
  ├── WebApp/                          # Razor Pages web app, published as the Docker image
  └── ConsoleApp/                      # Console app for trying things out
/tests/
  └── Tests.Domain/                    # One folder per Domain command or query
```

## Configuration and secrets

- Jeebs reads `jeebsconfig.json` and `jeebsconfig.Production.json`. Secrets go in `jeebsconfig-secrets*.json`, which are gitignored and copied to the output only when they exist, so a clean clone builds and tests without them.
- The publish workflow deletes the `jeebsconfig*.json` files before building the image, so none of them are in it.
