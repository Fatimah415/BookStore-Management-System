# BookStore Management System

A full-stack book management application built with .NET 8 ASP.NET Core Web API and React + Vite.

## Projects

| Project | Technology | Description |
|---|---|---|
| `BookStore.Api` | .NET 8, EF Core, SQL Server LocalDB | RESTful CRUD API for managing books |
| `BookStore.Frontend` | React, Vite | Single-page frontend (coming soon) |

---

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (ships with Visual Studio)
- [Node.js 18+](https://nodejs.org/) (for frontend)

---

### Running the API

```bash
cd BookStore.Api

# Restore NuGet packages
dotnet restore

# Apply EF Core migrations and seed data
dotnet ef database update

# Run the API
dotnet run
```

Swagger UI is available at: `https://localhost:{port}/swagger`

---

### Running the Frontend

```bash
cd BookStore.Frontend

npm install
npm run dev
```

---

## API Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/books` | Get all books |
| GET | `/api/books/{id}` | Get book by ID |
| POST | `/api/books` | Create a new book |
| PUT | `/api/books/{id}` | Update a book |
| DELETE | `/api/books/{id}` | Delete a book |

---

## Project Structure

```
BookStore-Management-System/
├── BookStore.Api/          # ASP.NET Core Web API
│   ├── Controllers/        # HTTP endpoints
│   ├── Data/               # EF Core DbContext
│   ├── Models/             # Domain entities
│   └── Migrations/         # EF Core schema migrations
├── BookStore.Frontend/     # React + Vite SPA
├── .gitignore
└── README.md
```
