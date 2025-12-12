# Backend Libraries Used in Pharmacy Inventory Project

This document lists all the libraries and NuGet packages used in the backend of the Pharmacy Inventory project.

## Project Information

- **Framework:** .NET 8.0
- **Project Type:** ASP.NET Core Web API
- **Target Framework:** net8.0

## NuGet Packages

### Core Framework

- **Microsoft.AspNetCore.OpenApi** (8.0.0) - OpenAPI support for ASP.NET Core applications

### Database & ORM

- **Microsoft.EntityFrameworkCore** (8.0.0) - Entity Framework Core is a modern object-database mapper for .NET
- **Microsoft.EntityFrameworkCore.Design** (8.0.0) - Design-time components for Entity Framework Core tools
- **Pomelo.EntityFrameworkCore.MySql** (8.0.0) - Entity Framework Core provider for MySQL and MariaDB

### Authentication & Security

- **Microsoft.AspNetCore.Authentication.JwtBearer** (8.0.0) - JWT Bearer authentication middleware for ASP.NET Core
- **BCrypt.Net-Next** (4.0.3) - BCrypt password hashing library for .NET

### Object Mapping

- **AutoMapper** (12.0.1) - A convention-based object-object mapper
- **AutoMapper.Extensions.Microsoft.DependencyInjection** (12.0.1) - AutoMapper extensions for Microsoft Dependency Injection

### API Documentation

- **Swashbuckle.AspNetCore** (6.5.0) - Swagger tools for documenting APIs built on ASP.NET Core

## Summary

- **Total NuGet Packages:** 9
- **Framework Version:** .NET 8.0
- **Database Provider:** MySQL (via Pomelo)

## Package Categories

### Database & Data Access (3 packages)

- Entity Framework Core for ORM functionality
- MySQL database provider
- Design-time tools for migrations

### Security & Authentication (2 packages)

- JWT Bearer token authentication
- BCrypt for secure password hashing

### API & Documentation (2 packages)

- OpenAPI support
- Swagger/OpenAPI documentation generation

### Utilities (2 packages)

- AutoMapper for DTO mapping
- Dependency injection extensions

## Installation

To restore all NuGet packages, run:

```bash
dotnet restore
```

Or if using Visual Studio, packages will be restored automatically when building the project.

## Notes

- All packages are targeting .NET 8.0
- The project uses Entity Framework Core with Code First approach (migrations are present)
- MySQL database is used via the Pomelo provider
- JWT authentication is implemented for secure API access
- BCrypt is used for password hashing instead of built-in ASP.NET Core Identity
- AutoMapper is used to map between Entity models and DTOs
- Swagger/OpenAPI is available for API documentation and testing

## Database Configuration

The project uses MySQL database with Entity Framework Core. Database connection string should be configured in `appsettings.json`.

## Authentication Flow

The backend implements JWT Bearer token authentication:

1. User credentials are validated
2. Passwords are hashed using BCrypt
3. JWT tokens are generated and returned to clients
4. Protected endpoints require valid JWT tokens in the Authorization header
