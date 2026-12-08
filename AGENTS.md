# Agent instructions

## Project

- This repository is an ASP.NET Core 11 API and SQL Server integration test example.
- `IntegrationContainers.API` contains the API, `IntegrationContainers.Data` contains EF Core data access code and migrations, and `tests/IntegrationContainers.API.Tests` contains xUnit integration tests.
- The solution file is `IntegrationContainers.slnx`.
- `.github/workflows/ci.yml` builds the solution on GitHub Actions using Ubuntu.

## Build and tests

- Build the solution with `dotnet build IntegrationContainers.slnx`.
- Run integration tests with `dotnet test IntegrationContainers.slnx`.
- The integration tests use Testcontainers to start SQL Server in Docker. Docker must be installed and running; the README documents the SQL Server image setup.

## Changes

- Keep changes compatible with the .NET 11 target frameworks unless the task requests an upgrade.
- Follow the existing C# and project organization conventions.
