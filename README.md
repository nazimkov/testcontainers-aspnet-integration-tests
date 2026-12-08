<p align="center">
  <img src="assets/project-icon.svg" alt="ASP.NET integration tests: a container, database, and passing test checkmark" width="128" height="128" />
</p>

# testcontainers-aspnet-integration-tests

[![Build](https://github.com/nazimkov/testcontainers-aspnet-integration-tests/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/nazimkov/testcontainers-aspnet-integration-tests/actions/workflows/ci.yml)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/11.0)

ASP.NET Core 11 API with EF Core 11 and SQL Server, demonstrating integration tests against a disposable Docker database.

The tests use [Testcontainers for .NET](https://dotnet.testcontainers.org/modules/mssql/), xUnit, ASP.NET Core's `WebApplicationFactory`, and [Respawn](https://github.com/jbogard/Respawn). The shared fixture starts SQL Server, applies EF Core migrations, and hosts the API in memory. Respawn resets application tables before each test while preserving migration history.

## Project structure

- `IntegrationContainers.API`: API and application startup.
- `IntegrationContainers.Data`: EF Core context, entities, configurations, and migrations.
- `tests/IntegrationContainers.API.Tests`: integration tests and fixtures.
- `IntegrationContainers.slnx`: solution in XML format.

## Setup

Install the .NET 11 SDK and Docker with Linux containers enabled. The SDK baseline is specified in `global.json`.

From the repository root:

```shell
dotnet build IntegrationContainers.slnx
dotnet test IntegrationContainers.slnx
```

Docker must be running for the integration tests. Testcontainers automatically pulls `mcr.microsoft.com/mssql/server:2025-latest`, chooses an available host port, and removes the container after the tests.

## Continuous integration

GitHub Actions builds the solution in Release configuration on Ubuntu. The workflow runs for pushes to `master`, pull requests, and manual dispatches.

## Run the API with Docker Compose

```shell
docker compose up --build
```

The API is available at `http://localhost:5001/api/users`. Compose uses SQL Server 2025 and .NET 11 images. The connection string trusts the local SQL Server certificate for this development example.
