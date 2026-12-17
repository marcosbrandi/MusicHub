# Build and run

## Prerequisites

- .NET SDK 11.0.101 or a compatible later 11.0.1xx SDK.
- Docker Desktop or a Docker-compatible container runtime.
- .NET Aspire tooling required by the installed SDK.

## Build and test

From the repository root:

    dotnet restore MusicHub.slnx
    dotnet build MusicHub.slnx --no-restore
    dotnet test MusicHub.slnx --no-build

## Run the development topology

    dotnet run --project src/MusicHub.AppHost/MusicHub.AppHost.csproj

Aspire starts PostgreSQL in a Docker container and runs the API and admin web application as project resources. The Aspire dashboard displays resource state and endpoints.

No provider credentials or external provider integrations are required by this foundation scaffold.
