# Backend .NET 9 Source

This folder contains the backend skeleton for the CNPM SUM 2026 project using:

- .NET 9
- Clean Architecture
- JWT for access and refresh tokens
- Supabase as the configured database backend

## Projects

- `CNPM.SUM.2026.Api` : Web API entry point
- `CNPM.SUM.2026.Application` : Use cases and application services
- `CNPM.SUM.2026.Domain` : Core entities and business rules
- `CNPM.SUM.2026.Infrastructure` : External concerns, including Supabase integration

## Runtime configuration

Use the existing `database.config` file and add environment values in `appsettings.json` or `User Secrets`.
