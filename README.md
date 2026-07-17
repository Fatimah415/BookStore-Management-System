# BookStore Management System

A full-stack **book management** app built with an ASP.NET Core Web API and a React (Vite) frontend. It demonstrates full **CRUD** (Create, Read, Update, Delete) over a single resource — `Book`.

| Project | Tech | Description |
|---|---|---|
| `BookStore.Api` | .NET 10, EF Core, SQLite | RESTful CRUD API for books |
| `BookStore.Frontend` | React 19, Vite | Single-page UI that consumes the API |

---

## Features

- List all books, view a single book's details
- Add, edit, and delete books
- Field validation (Title, Author, Genre required; Price must be > 0) on **both** the API and the UI
- Correct HTTP status codes (200 / 201 / 204 / 400 / 404) and JSON responses

## API Endpoints

| Method | Route | Description | Success code |
|---|---|---|---|
| GET | `/api/books` | Get all books | 200 |
| GET | `/api/books/{id}` | Get one book by ID | 200 (404 if missing) |
| POST | `/api/books` | Create a book | 201 |
| PUT | `/api/books/{id}` | Update a book | 204 |
| DELETE | `/api/books/{id}` | Delete a book | 204 |

---

## How to Run Locally

You need **[.NET 10 SDK](https://dotnet.microsoft.com/download)** and **[Node.js 18+](https://nodejs.org/)**. No database setup is required — the API creates and seeds a local SQLite file automatically on first run.

### 1. Start the API

```bash
cd BookStore.Api
dotnet run
```

The API runs at **http://localhost:5080**. Swagger UI is at http://localhost:5080/swagger.

### 2. Start the frontend (in a second terminal)

```bash
cd BookStore.Frontend
npm install
npm run dev
```

Open the URLs Vite and .NET print in your terminals:

- **Frontend:** http://localhost:5173
- **API / Swagger:** http://localhost:5080/swagger

Keep both running at the same time so the UI has data to talk to.

---

## AI Tools Used

- **Claude (Opus 4.8)** via Claude Code — pair-programming the code, wiring the frontend to the API, and debugging.
- **ChatGPT** — quick doc/wording checks.

### Example prompts

- *"Convert this EF Core Web API from SQL Server to SQLite so it runs on any machine without setup."*
- *"Add a CORS policy so my React app on localhost:5173 can call the API."*
- *"Build a React CRUD UI: a table of books, a create/edit form, a detail modal, and delete with a confirm."*
- *"My edit form's Title got overwritten by the browser — why, and how do I stop autofill?"*

Every generated piece was reviewed, tested end-to-end (all CRUD operations run through the UI), and adjusted where needed.

---

## Loom Videos

- **Technical Walkthrough:** https://www.loom.com/share/338ae13538cd44ddb459709398724f73
- **Non-Technical Demo:** https://www.loom.com/share/4ab7c96d7cef4628882b16831e73086d

---

## Project Structure

```
BookStore-Management-System/
├── BookStore.Api/          # ASP.NET Core Web API
│   ├── Controllers/        # BooksController — CRUD endpoints
│   ├── Data/               # AppDbContext (EF Core + seed data)
│   ├── Models/             # Book entity
│   └── Migrations/         # EF Core schema
├── BookStore.Frontend/     # React + Vite SPA
│   └── src/
│       ├── api/
│       │   └── api.js      # fetch calls to the API
│       ├── components/
│       │   └── BookForm.jsx  # create/edit form
│       ├── App.jsx         # main page (list, modal, wiring)
│       └── App.css         # styles
└── README.md
```
