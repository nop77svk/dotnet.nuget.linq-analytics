---
applyTo:
  - "**/*.cs"
  - "**/*.csproj"
  - "**/*.sln"
  - "**/*.slnx"
---

## General Guidelines

- Use .NET Standard 2.1 where applicable, use .NET 10 elsewhere.
- Private class fields start with a single underscore.
- Method signature must not contain 2 or more parameters of the same data type.

## Test projects guidelines

- 100% line coverage and branch coverage.
  - Exempt test projects from code coverage enforcement by [ExcludeFromCodeCoverage] on assembly level.
- Use the latest xUnit v3 via Microsoft.Testing.Platform as test framework.
- Test projects reside within `Tests` solution folder.

## Patterns we don't use

- AutoMapper. We use manual mapping instead.
- MediatR.
- Repository Pattern whenever EF Core can be used.
