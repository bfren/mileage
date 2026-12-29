# Mileage - Development Guidelines for Claude Code

## Project Overview

**Mileage** is a simple mileage tracker and reporting app: users record journeys between places in their cars, with mileage rates, and get annual mileage and expenses reports. It is an ASP.NET Core Razor Pages app built on Jeebs (data, CQRS, auth) and Wrap, storing data in PostgreSQL, and is published as a Docker image (`quay.io/bfren/mileage`, `bfren/mileage`) when a release is published.

## Shared rules

The shared bfren .NET rules come from the `dotnet` plugin in [bfren/dotnet](https://github.com/bfren/dotnet), turned on in `.claude/settings.json`. This file adds only what is specific to Mileage.

- Everything targets **net10.0**, built with the .NET 11 SDK pinned in `global.json`. `AnalysisLevel` is `10.0-recommended`: raise it with the target framework.

## Configuration and secrets

- Jeebs reads `jeebsconfig.json` and `jeebsconfig.Production.json`. Secrets go in `jeebsconfig-secrets*.json`, which are gitignored and copied to the output only when they exist, so a clean clone builds and tests without them.
- `.dockerignore` leaves out every `jeebsconfig*.json` file, so none of them are in the image. The Dockerfile's build fails if one gets through.
