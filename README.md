# FinalProjectApi

ASP.NET Core Web API project using .NET 9, Entity Framework Core (Code-First), SQLite, and NSwag (Swagger UI).

## Features
- Four controllers with full CRUD:
  - `TeamMembers`
  - `Hobbies`
  - `Breakfasts`
  - `Pets`
- `GET {id?}` returns a single record when `id > 0`, or the first 5 records when `id` is `0` or omitted.
- SQLite database (`finalproject.db`) generated via EF Core migrations.

## Requirements
- [.NET 9 SDK](https://dotnet.microsoft.com/)
- EF Core tools: `dotnet tool install --global dotnet-ef`

## Setup & Run
```bash
dotnet ef database update
dotnet run
