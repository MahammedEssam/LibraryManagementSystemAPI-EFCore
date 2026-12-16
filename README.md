# Library Management System API – EF Core

A RESTful Library Management API built using ASP.NET Core Web API, Entity Framework Core, and SQL Server.

The project focuses on backend development practices, clean separation of responsibilities, data consistency, and handling concurrent requests.

## Architecture

The application follows a 3-Tier Architecture:

- **Presentation Layer:** ASP.NET Core Web API controllers responsible for handling HTTP requests and responses.
- **Business Logic Layer (BLL):** Contains business rules, validation, and Data Transfer Objects (DTOs).
- **Data Access Layer (DAL):** Responsible for database operations using Entity Framework Core.

## Technologies

- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- LINQ
- ADO.NET / Raw SQL
- Swagger / OpenAPI

## Features

- Book management.
- Author management.
- Member management.
- Borrowing and returning books.
- DTOs for data transfer between layers.
- Asynchronous database operations.
- Dependency Injection.
- Global Exception Handling.
- Database transactions.
- Concurrency control using SQL Server `UPDLOCK`.

## Concurrency Control

One of the main challenges addressed in this project is handling simultaneous borrowing requests.

The application uses SQL Server's `UPDLOCK` table hint within database transactions to lock relevant records and protect business rules from race conditions.

### Concurrency Testing

A separate Console application (`ConcurrencyTest`) was developed to simulate simultaneous HTTP requests.

Two scenarios were tested:

**Scenario 1:**
Five different members attempt to borrow the same book, which has only one available copy.

**Scenario 2:**
One member attempts to borrow five different books simultaneously, while the maximum allowed active loans is three.

### Test Results

| Scenario | Expected Result |
|---|---|
| One available copy, five members | One successful request |
| One member, five simultaneous borrowing requests | Three successful requests |

These tests verify that the borrowing rules are maintained under the tested concurrent scenarios.

## Project Structure

```text
LibraryManagementSystem
│
├── ConcurrencyTest
│
├── LibraryManagement.API
│
├── LibraryManagement.BLL
│
├── LibraryManagement.DAL
│
└── Library Management System API.sln
```

## Getting Started

1. Clone the repository:

```bash
git clone <REPOSITORY_URL>
```

2. Open the solution in Visual Studio 2022.

3. Configure the SQL Server connection string.

4. Make sure the required database and schema are available.

5. Restore NuGet packages and build the solution.

6. Run the API project.

7. Access Swagger UI to explore and test the endpoints.

## ADO.NET vs. Entity Framework Core

This project has two implementations using different data access approaches:

- **ADO.NET Version:** Uses SQL commands, stored procedures, and manual data mapping.
- **EF Core Version:** Uses Entity Framework Core, LINQ, entity relationships, and `DbContext`.

Both versions implement the core library management functionality while demonstrating different approaches to database access.

## Author

**Mohammed Essam**

GitHub: [MahammedEssam](https://github.com/MahammedEssam)
