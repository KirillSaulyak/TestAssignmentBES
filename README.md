# TaskTracker

A task tracker for engineering projects. This project demonstrates backend architecture using Clean Architecture principles, PostgreSQL, Entity Framework Core, Application/API contracts, and OpenAPI documentation.

Business logic and application service implementations are intentionally omitted. API controllers currently return stub responses.

## Getting Started (Docker Compose)

### Prerequisites

- Docker
- Docker Compose

Run the following commands from the `TaskTracker` directory:

```bash
cp .env.example .env
```

Update `DB_PASSWORD` in the `.env` file and adjust other variables if necessary.

Build and start the application:

```bash
docker compose up --build
```

### Services

| Service | URL |
|---|---|
| API | http://localhost:8080 |
| Swagger UI | http://localhost:8080/swagger |
| OpenAPI JSON | http://localhost:8080/openapi/v1.json |
| PostgreSQL | `localhost:5432` |

The API automatically applies pending EF Core migrations on startup.

When running in the `Development` environment (the default in `.env.example`), the application also inserts seed data, including users, projects, tasks, comments, and file attachment metadata.

### Stopping the application

```bash
docker compose down
```

**Note:** If the PostgreSQL volume was previously initialized with different `DB_USER` or `DB_PASSWORD` values, changing the environment variables will not update the existing database credentials.

To recreate the database with the new credentials, run:

```bash
docker compose down -v
docker compose up --build
```

Warning: `docker compose down -v` removes the PostgreSQL volume and permanently deletes its stored data.

## Running Locally

1. Start PostgreSQL. You can start only the database service using Docker Compose:

```bash
docker compose up db -d
```

2. Copy the example development settings:

```bash
cp TaskTracker.Api/appsettings.Development.json.example TaskTracker.Api/appsettings.Development.json
```

3. Update the connection string with the appropriate database name, username, and password from your `.env` configuration.

4. Run the API:

```bash
dotnet run --project TaskTracker.Api
```

Swagger UI: http://localhost:5080/swagger

The local URL uses the `http` launch profile defined in `launchSettings.json`.

### Creating EF Core Migrations

Pending migrations are applied automatically when the API starts.

To create a new migration manually:

```bash
dotnet ef migrations add <Name> \
  --project TaskTracker.Infrastructure \
  --startup-project TaskTracker.Api \
  --output-dir Persistence/Migrations
```

## API and Frontend Integration

- **Base URL:** `http://localhost:8080` (Docker) or `http://localhost:5080` (local).
- **Content type:** JSON (`application/json`).
- **Authentication:** JWT Bearer is documented in the OpenAPI contract using the `Authorization: Bearer {token}` header. JWT authentication and token validation are not implemented in this assignment. Endpoints currently return stub responses. The Swagger Authorize field can be left empty.
- **User identification:** Since authentication is not implemented, create DTOs require fields such as `createdById` or `uploadedById` where applicable.
- **Error responses:** RFC 9110 Problem Details (`type`, `title`, `status`, `detail`). Documented response codes include `400`, `401` (when JWT authentication is implemented), and `404`.
- **File attachments:** Only file metadata (`fileName`, `contentType`, `fileSize`) is stored. Physical file upload and storage are not implemented.

### Example Seed IDs (Development)

| Entity | ID |
|---|---|
| User Alice | `aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa` |
| Status To Do | `11111111-1111-1111-1111-111111111111` |
| Project Website | `dddddddd-dddd-dddd-dddd-dddddddddddd` |
| Task Landing | `a1a1a1a1-a1a1-a1a1-a1a1-a1a1a1a1a1a1` |

## Architecture

The solution follows Clean Architecture principles and is divided into four projects:

```text
TaskTracker.Api
    |
    +-- TaskTracker.Application
    |       |
    |       +-- TaskTracker.Domain
    |
    +-- TaskTracker.Infrastructure
```

### TaskTracker.Domain

Contains the core domain entities and relationships. This layer has no dependencies on infrastructure or external frameworks.

### TaskTracker.Application

Contains:
- DTOs used for API request and response contracts.
- Application service interfaces (e.g. `IProjectService`).
- Repository interfaces (e.g. `IProjectRepository`).
- The `IUnitOfWork` abstraction.

Application defines the contracts, while their implementations are provided by the Infrastructure layer. Application service implementations are intentionally omitted as required by the assignment scope.

### TaskTracker.Infrastructure

Implements data access and persistence using Entity Framework Core and PostgreSQL.

Contains:
- `TaskTrackerDbContext`.
- Entity configurations using the Fluent API.
- EF Core migrations.
- Development seed data.
- Repository implementations (e.g. `ProjectRepository`).
- `UnitOfWork` implementation.
- Dependency injection registration through `AddInfrastructure()`.

The Repository Pattern provides an abstraction for data access. Repository interfaces are defined in Application and implemented in Infrastructure using EF Core.

The Unit of Work abstraction coordinates persistence operations through `SaveChangesAsync()`. It delegates change tracking and saving to the EF Core `DbContext`.

### TaskTracker.Api

The API layer is responsible for:
- HTTP endpoints and controllers.
- OpenAPI documentation and Swagger UI.
- Dependency injection configuration and application startup.
- Applying database migrations and initializing development seed data.

Controllers currently return stub responses. Full application service and business logic implementations are outside the scope of this assignment.

## Database Configuration

The database connection is configured through `ConnectionStrings:DefaultConnection` in application settings or through the environment variable:

```text
ConnectionStrings__DefaultConnection
```

Docker Compose configures the connection string using environment variables defined in `.env`. Inside the Docker network, the API connects to PostgreSQL using the `db` service hostname.

