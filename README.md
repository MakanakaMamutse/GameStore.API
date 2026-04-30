# GameStore API

A RESTful API built with ASP.NET Core 10 and Entity Framework Core as a learning project. Covers the full journey from basic in-memory CRUD endpoints to a real SQLite database with migrations, seeding, async operations, dependency injection, and proper DTO patterns.

---

## What This Project Covers

- **ASP.NET Core Minimal APIs** — mapping routes with `MapGet`, `MapPost`, `MapPut`, `MapDelete`
- **Entity Framework Core** — ORM for talking to a SQLite database without writing raw SQL
- **Dependency Injection** — letting .NET build and inject `GameStoreContext` into endpoints automatically
- **Async/Await** — freeing up threads while waiting for the database instead of blocking
- **DTOs (Data Transfer Objects)** — separating what the database looks like from what the API exposes
- **Data Annotations** — `[Required]`, `[StringLength]`, `[Range]` for input validation
- **Database Migrations** — EF generates the SQL to create tables from your C# classes
- **Database Seeding** — auto-populating genres on first run
- **Route Groups** — defining `/games` prefix once instead of repeating it on every route
- **Named Routes** — `WithName("GetGame")` so `CreatedAtRoute` can generate URLs without hardcoding strings

---

## Tech Stack

| Thing | What it is |
|---|---|
| .NET 10 | Runtime and framework |
| ASP.NET Core Minimal APIs | HTTP routing |
| Entity Framework Core 10 | ORM (talks to the DB) |
| SQLite | Lightweight file-based database |
| Microsoft.EntityFrameworkCore.Sqlite | EF provider for SQLite |
| Microsoft.EntityFrameworkCore.Design | CLI tooling for migrations |

---

## Project Structure

```
GameStore.API/
├── Models/
│   ├── Game.cs              # Database entity — represents a row in the Games table
│   └── Genre.cs             # Database entity — represents a row in the Genres table
├── DTOs/
│   ├── CreateGameDTO.cs     # Shape of POST /games request body
│   ├── UpdateGameDTO.cs     # Shape of PUT /games/{id} request body
│   ├── GameSummaryDTO.cs    # Shape of GET /games response (genre as string name)
│   ├── GameDetailsDTO.cs    # Shape of GET /games/{id} response (genre as int ID)
│   └── GenreDTO.cs          # Shape of GET /genres response
├── EndPoints/
│   ├── GamesEndpoints.cs    # All /games routes wired up as an extension method
│   └── GenreEndpoints.cs    # All /genres routes wired up as an extension method
├── Data/
│   ├── GameStoreContext.cs  # EF DbContext — represents the database
│   ├── DataExtensions.cs    # AddGameStoreDB() and MigrateDB() extension methods
│   └── Migrations/          # Auto-generated SQL migration files
├── appsettings.json         # Connection string and logging config
└── Program.cs               # App startup — DI registration, middleware, route mapping
```

---

## Endpoints

### Games

| Method | Route | Description | Request Body | Response |
|---|---|---|---|---|
| GET | `/games` | Get all games | — | `List<GameSummaryDTO>` |
| GET | `/games/{id}` | Get a game by ID | — | `GameDetailsDTO` or 404 |
| POST | `/games` | Create a new game | `CreateGameDTO` | 201 + `GameDetailsDTO` |
| PUT | `/games/{id}` | Update an existing game | `UpdateGameDTO` | 204 or 404 |
| DELETE | `/games/{id}` | Delete a game | — | 204 |

### Genres

| Method | Route | Description | Response |
|---|---|---|---|
| GET | `/genres` | Get all genres | `List<GenreDTO>` |

---

## Key Concepts Learned

### Why DTOs?
Models represent the database. DTOs represent what the API exposes. Keeping them separate means a change to the database schema doesn't automatically change the API contract — you control exactly what goes over the wire.

### Why Scoped for DbContext?
DbContext has an internal change tracker (a list in RAM of what's been modified). If it were a Singleton, two requests hitting it simultaneously would corrupt that list. Scoped gives each HTTP request its own instance, so they never share state.

### Why Async?
When the app waits for a DB save, a synchronous thread just sits there doing nothing. With `async/await`, that thread is released back to .NET's thread pool to handle other requests. When the DB finishes, a thread picks back up. More requests handled with the same number of threads.

### Why AsNoTracking()?
On GET requests you're never going to modify the data. EF's change tracker stores a snapshot of every object it loads — wasted memory and CPU on reads. `.AsNoTracking()` skips it for read-only queries.

### Why ExecuteDeleteAsync() on DELETE?
Instead of `FindAsync()` (load into memory) + `Remove()` + `SaveChanges()`, `ExecuteDeleteAsync()` sends a single `DELETE` SQL statement directly. Never loads the entity into RAM — faster and cheaper.

### Why a route group?
```csharp
var group = app.MapGroup("/games");
```
Defines the `/games` prefix once. If you rename it to `/api/games`, one change updates all five routes.

### Environment Variables for connection strings
Never hardcode production credentials in `appsettings.json` — that file gets committed to git. Set `ConnectionStrings__GameStore` as an environment variable on your server and EF picks it up automatically, overriding the local default.

---

## Database

SQLite file-based database (`GameStore.db`). Tables are created automatically from EF migrations on startup.

**Genres table** — seeded automatically on first run:
- Action, Adventure, RPG, Strategy, Sports

**Games table** — GenreId is a foreign key to Genres. Cascade delete enabled (deleting a genre deletes its games).

---

## Running the Project

```bash
# Install EF CLI tool (one time)
dotnet tool install --global dotnet-ef --version 10.0.1

# Run the API
cd GameStore.API
dotnet run
```

API runs at `http://localhost:5263`. Migrations and seeding run automatically on startup.

---

## Development Journey (Git History)

| Commit | What was built |
|---|---|
| Initial commit | Basic CRUD with hardcoded in-memory list, no database |
| Add Game and Genre models | C# classes representing the database tables |
| Add DTOs with validation | Separated API contracts from models, added `[Required]`/`[Range]`/`[StringLength]` |
| Add EF Core + SQLite | Wired up `GameStoreContext`, connection string, first migration |
| Add database seeding | Genres auto-populated on first run |
| Async database operations | Swapped to `FindAsync`, `SaveChangesAsync`, `ToListAsync` |
| Add GenreDTO and GenreEndpoints | GET /genres endpoint |
| Consistency updates | GenreID naming aligned across DTOs and endpoints |
