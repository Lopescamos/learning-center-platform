# si730pc2u20241d958.API

## Description
Generic RESTful API template built with DDD + CQRS patterns.
Adapt BoundedContext, Aggregate, ECategory, and Name to match the exam specification.

## Author
Author Name

## Technology Stack
- C# / .NET 10 / ASP.NET Core
- Entity Framework Core 10 with MySQL
- Domain-Driven Design (DDD) + CQRS
- Swagger / OpenAPI

## Endpoint
POST /api/v1/aggregates

## Getting Started
1. Set your MySQL connection string in `appsettings.json` (`database` = exam schema name).
2. Run — migrations are applied automatically on startup.
3. Open `http://localhost:5191/swagger`.
