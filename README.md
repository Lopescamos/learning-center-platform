# pc27426u20241d958.API

## Description
RESTful API backend for FinanSecure — a financial solutions platform offering banking and insurance products.
This API exposes endpoints to manage Agent information within the Agency bounded context.

## Author
Kevin Lopez

## Technology Stack
- C# / .NET 10 / ASP.NET Core
- Entity Framework Core 10 with MySQL
- Domain-Driven Design (DDD)
- CQRS pattern
- Swagger / OpenAPI

## Getting Started
1. Configure your MySQL connection string in `appsettings.json`.
2. Run the application. EF Core migrations are applied automatically on startup.
3. Navigate to `http://localhost:5191/swagger` to explore the API.

## Project Structure
- `Agency/` — Agency bounded context (Agents management)
- `Shared/` — Shared kernel (base classes, repositories, interceptors, middleware)
