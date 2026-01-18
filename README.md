# JwtApi – Clean Architecture Setup (Command-by-Command)

This document records **every command executed**, **why it was executed**, and **what it achieved** while setting up a **multi-project Clean Architecture solution** in .NET.

The focus is **cause → effect**, not theory.

---

## 1. Create the Initial Web API Project

### Command
```bash
dotnet new webapi -n BankApi
```

### Why this command was run
- Creates the starting point for the API application
- The `webapi` template provides a ready ASP.NET Core setup with:
  - Minimal API configuration
  - OpenAPI/Swagger support
  - Controllers structure
  - `Program.cs` with dependency injection
- This is the initial single-project structure

### What it produced
```
BankApi/
├── Program.cs
├── appsettings.json
├── Controllers/
└── BankApi.csproj
```

### Important Note
After creating the initial project, a decision was made to refactor to Clean Architecture for better scalability and maintainability.

---

## 2. Decision: Adopt Clean Architecture

### Why Clean Architecture?

A highly recommended approach for **scalable, enterprise-level applications** is **Clean Architecture** (also known as **Onion Architecture** or **layered architecture**).

**Reasons:**
- **Separation of Concerns**: Business logic is independent of frameworks and UI
- **Testability**: Core business rules can be tested without dependencies
- **Flexibility**: Easy to swap out infrastructure (database, external services) without affecting business logic
- **Maintainability**: Clear boundaries make code easier to understand and modify
- **Enterprise-Ready**: Proven pattern for large, long-lived applications

This requires restructuring the single project into multiple layers, which leads to the next step.

---

## 3. Create the Solution

### Command
```bash
dotnet new sln -n JwtApi
```

### Why this command was run
- **Clean Architecture requires multiple projects** (Domain, Application, Infrastructure, Api)
- Each layer must be a separate project to enforce architectural boundaries
- A .sln file is needed to manage and build multiple projects together
- CI/CD tools and IDEs expect a solution file
- Solution file must exist before adding projects to it

### What it produced
```
JwtApi.sln
```

### Important
The solution contains no code — it only references projects.

---

## 4. Create Source and Test Folders

### Command
```bash
mkdir src tests
```

### Why this command was run
- `src/` holds all application code organized by layers
- `tests/` holds all test projects
- This structure is a common industry standard for multi-project solutions
- Keeps production code and tests clearly separated
- Must be created before adding projects to organize the solution structure

### What it produced
```
src/
tests/
```

---

## 5. Create the Domain Project

### Command
```bash
dotnet new classlib -n JwtApi.Domain -o src/Domain
```

### Why this command was run
- The Domain layer contains core business rules
- It must be independent of frameworks
- A classlib:
  - Cannot run on its own
  - Prevents accidental use of ASP.NET or EF Core

### What it produced
```
src/Domain/
├── JwtApi.Domain.csproj
└── Class1.cs
```

---

## 6. Create the Application Project

### Command
```bash
dotnet new classlib -n JwtApi.Application -o src/Application
```

### Why this command was run
- The Application layer defines use cases and interfaces
- It depends on Domain but nothing else
- A class library ensures:
  - No HTTP code
  - No database code

### What it produced
```
src/Application/
├── JwtApi.Application.csproj
└── Class1.cs
```

---

## 7. Create the Infrastructure Project

### Command
```bash
dotnet new classlib -n JwtApi.Infrastructure -o src/Infrastructure
```

### Why this command was run
- Infrastructure contains technical implementations:
  - Database access
  - EF Core
  - JWT handling
- This layer changes often and must be isolated
- Separation prevents infrastructure leaking into business logic

### What it produced
```
src/Infrastructure/
├── JwtApi.Infrastructure.csproj
└── Class1.cs
```

---

## 8. Create the API Project

### Command
```bash
dotnet new webapi -n JwtApi.Api -o src/Api
```

### Why this command was run
- The API is the entry point of the system
- It handles:
  - HTTP requests
  - Controllers
  - Middleware
  - Dependency Injection
- The webapi template provides a ready ASP.NET Core setup

### What it produced
```
src/Api/
├── Controllers/
├── Program.cs
├── appsettings.json
└── JwtApi.Api.csproj
```

---

## 9. Add Projects to the Solution

### Commands
```bash
dotnet sln add src/Domain/JwtApi.Domain.csproj
dotnet sln add src/Application/JwtApi.Application.csproj
dotnet sln add src/Infrastructure/JwtApi.Infrastructure.csproj
dotnet sln add src/Api/JwtApi.Api.csproj
```

### Why this command was run
- Projects exist independently from the solution
- The solution must explicitly reference them
- Without this:
  - `dotnet build` will not include all projects
  - IDEs will not load them together

### What it achieved
All projects are now managed by the solution.

---

## 10. Wire Project References (Architecture Enforcement)

### Application → Domain
```bash
dotnet add src/Application reference src/Domain
```

**Why:** Application uses domain entities and rules.

### Infrastructure → Application
```bash
dotnet add src/Infrastructure reference src/Application
```

**Why:** Infrastructure implements interfaces defined in Application.

### API → Application
```bash
dotnet add src/Api reference src/Application
```

**Why:** Controllers call use cases, not business rules directly.

### API → Infrastructure
```bash
dotnet add src/Api reference src/Infrastructure
```

**Why:** API wires concrete implementations during startup.

### What this step achieved
Compile-time enforcement of Clean Architecture. Prevents invalid dependencies such as:
- Domain → EF Core
- Application → ASP.NET Core

---

## 11. Remove Template Files

### Action
Delete the following files:
```
src/Domain/Class1.cs
src/Application/Class1.cs
src/Infrastructure/Class1.cs
```

### Why this was done
- These files are placeholders
- They provide no value
- Keeping them causes confusion and poor structure

---

## 12. Error Encountered: CS8802

### Error
```
Only one compilation unit can have top-level statements
```

### Why this happened
- The webapi template uses top-level statements
- .NET allows only one file per project to contain them
- Another file in the API project also contained executable code

### Resolution
- Ensured only `src/Api/Program.cs` contains top-level statements
- Removed or refactored executable code from all other files

---

## 13. Set Up Flyway for Database Migrations

### Install Flyway

#### Command
```bash
brew install flyway
```

### Why this command was run
- Flyway is a database migration tool that manages schema versioning
- Enables version-controlled database changes
- Ensures database schema consistency across environments
- Homebrew installs Flyway on macOS systems

### Verify Installation

#### Command
```bash
flyway -v
```

### Why this command was run
- Confirms Flyway is installed correctly
- Displays the version number
- Verifies it's accessible in the PATH

### Create Flyway Configuration File

#### Commands
```bash
touch flyway.conf
nano flyway.conf
```

### Why this command was run
- Flyway requires a configuration file to know:
  - Which database to connect to
  - Database credentials
  - Where migration scripts are located
- `touch` creates the file
- `nano` opens it for editing

### Configuration File Contents

Add the following to `flyway.conf`:
```
flyway.url=jdbc:postgresql://localhost:5433/testing_dotnet
flyway.user=postgres
flyway.password=segestina
flyway.locations=filesystem:db/migration
flyway.baselineOnMigrate=true
```

### Why each setting is needed
- **`flyway.url`**: JDBC connection string to PostgreSQL database
  - Points to `localhost:5433` (non-default port)
  - Database name: `testing_dotnet`
- **`flyway.user`**: PostgreSQL username
- **`flyway.password`**: PostgreSQL password
- **`flyway.locations`**: Directory containing migration SQL files
  - `filesystem:db/migration` means migrations are in `db/migration/` folder
- **`flyway.baselineOnMigrate=true`**: Creates baseline if database is not empty
  - Allows Flyway to work with existing databases

### Run Migrations

#### Command
```bash
flyway migrate
```

### Why this command was run
- Executes all pending migration scripts in order
- Updates database schema to the latest version
- Tracks applied migrations in a schema history table
- Must be run when migrations are added or updated

### What it does
- Reads SQL files from `db/migration/` folder
- Applies them in version order (by filename)
- Creates `flyway_schema_history` table to track migrations
- Updates database schema

### Check Migration Status

#### Command
```bash
flyway info
```

### Why this command was run
- Shows which migrations have been applied
- Displays migration version, description, and status
- Helps verify database is up-to-date
- Useful for debugging migration issues

### What it shows
- List of all migrations (applied and pending)
- Migration version numbers
- Execution status (Success, Pending, Failed)
- Applied timestamp

### Important
- Create migration files in `db/migration/` folder
- Use naming convention: `V{version}__{description}.sql` (e.g., `V1__Create_users_table.sql`)
- Always test migrations on a development database first

---

## Final Result

After completing all steps:

- A Clean Architecture multi-project structure is in place
- Architectural boundaries are enforced at compile time
- The API project builds and runs successfully
- No business logic has been implemented yet (intentional)
