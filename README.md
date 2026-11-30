# Rimas

Rimas is a full-stack web application designed to **ingest, normalize, and manage CSV reports from digital distribution and monetization platforms**.

The application provides a configurable import workflow where users can select a platform, upload report files, map source columns to database fields, process large datasets, monitor import progress, and manage platform and user information from a single interface.

The data model includes report and reference data associated with platforms such as **YouTube, Orchard, Stem, and Cinq**, including identifiers such as UPC, ISRC, Asset ID, account, title, and related metadata.

## Core Features

- JWT-based authentication integrated with **ASP.NET Core Identity**.
- User, profile, password, and role management.
- Platform administration and configurable column mappings.
- CSV upload and header detection.
- Mapping suggestions based on existing platform configuration.
- Data validation and type conversion before persistence.
- High-volume SQL Server imports using `SqlBulkCopy`.
- Import progress, status, error, and history tracking.
- Reference-data management and missing-reference reporting.
- Angular single-page application hosted by ASP.NET Core.

## Architecture

Rimas follows a layered architecture that separates presentation, application logic, import orchestration, and persistence concerns.

```mermaid
flowchart LR
    U[User] --> SPA[Angular SPA]
    SPA -->|HTTP / JSON + Bearer JWT| API[ASP.NET Core API]

    API --> CTRL[Controllers]
    CTRL --> SVC[Application Services]
    CTRL --> MGR[Managers]

    SVC --> UOW[Unit of Work / Repositories]
    MGR --> UOW
    MGR --> SQLC[SqlClient / SqlBulkCopy]

    UOW --> EF[Entity Framework Core]
    EF --> DB[(SQL Server)]
    SQLC --> DB

    API --> ID[ASP.NET Core Identity]
    ID --> DB
```

The Angular frontend communicates with the ASP.NET Core API. Controllers delegate application behavior to services and managers. Persistence is handled through Entity Framework Core, repositories, a Unit of Work abstraction, and direct SQL operations where bulk-processing performance is required.

## Solution Structure

```text
Rimas.sln
│
├── Rimas.Server/                    # ASP.NET Core host, API, Identity, and Angular SPA
│   ├── Controllers/                 # HTTP API endpoints
│   ├── Middleware/                  # JWT and custom authorization middleware
│   ├── Data/                        # ASP.NET Identity DbContext
│   ├── Migrations/                  # Identity migrations
│   └── ClientApp/                   # Angular frontend
│
├── Rimas.Application.Services/      # Application services and use cases
├── Rimas.Managers/                  # Complex workflows and CSV import orchestration
├── Rimas.Application.DTO/           # Data Transfer Objects
├── Rimas.Application.InputModels/   # API input models
├── Rimas.Application.ViewModels/    # Application/UI view models
├── Rimas.Application.ResponseModels/# Shared API response models
├── Rimas.Application.Models/        # Users, roles, authentication, and token models
│
├── Rimas.Persistence.Entities/      # Operational domain entities
├── Rimas.Persistence.Data/          # iUpContext and EF Core model configuration
├── Rimas.Persistence.Repositories/  # Repository and Unit of Work implementations
│
├── Rimas.Extensions/                # Infrastructure extensions
└── Rimas.Helpers/                   # Shared utilities
```

## Layer Responsibilities

| Layer | Responsibility |
|---|---|
| `Rimas.Server` | Application host, API controllers, middleware, dependency injection, Identity, and SPA hosting. |
| `Application.Services` | Application-level logic for users, authentication, platforms, and reporting. |
| `Managers` | Orchestration of complex workflows, primarily the CSV import pipeline. |
| `Application.*Models` | Contracts used between the API, UI, application services, and persistence layer. |
| `Persistence.Repositories` | Repository and Unit of Work abstractions for data access. |
| `Persistence.Data` | Entity Framework Core context and relational model configuration. |
| `Persistence.Entities` | Entity representation of the operational SQL Server schema. |
| `ClientApp` | Angular SPA for authentication, uploads, platform management, and reporting. |

## CSV Import Workflow

```mermaid
sequenceDiagram
    actor User
    participant UI as Angular
    participant API as UploadsController
    participant Manager as UploadManager
    participant Repo as Repository / Unit of Work
    participant DB as SQL Server

    User->>UI: Select platform, period, and CSV file
    UI->>API: Upload file
    API->>Manager: Create import details
    Manager->>DB: Resolve platform and destination schema
    Manager->>Manager: Read CSV headers
    Manager->>Repo: Store import session and mappings
    Manager-->>UI: Return detected columns and mappings

    User->>UI: Review mappings
    UI->>API: Process CSV
    API->>Manager: Start import
    Manager->>Repo: Create import tracking record
    Manager->>Manager: Convert and validate rows
    Manager->>DB: Bulk insert platform data
    Manager->>Repo: Update progress, errors, and status
    UI->>API: Request import status
    API-->>UI: Return current status
```

`Importsession` stores temporary information about an import being prepared, including the selected platform, reporting period, detected source columns, and serialized mappings.

Once processing starts, `Importdetail` tracks the execution of the import, including record counts, processed rows, uploaded rows, status, and errors. Data is converted to the destination schema and inserted into SQL Server using `SqlBulkCopy` for high-throughput ingestion.

## Functional Modules

| Module | Backend | Frontend | Description |
|---|---|---|---|
| Authentication | `AuthController`, `IAuthService` | `modules/auth` | Login, JWT tokens, refresh tokens, profiles, and roles. |
| Users | `UserController`, `UserService` | `modules/auth` | User administration, password management, and profile operations. |
| Uploads | `UploadsController`, `UploadManager` | `modules/uploads` | CSV upload, mapping, processing, progress tracking, and import history. |
| Platforms | `PlatformsController`, `PlatformsControllerService` | `modules/platforms` | Platform management and field-mapping configuration. |
| Missing References | `NoReferenceController`, `NoReferenceControllerService` | `modules/no-reference` | Reporting of imported records that cannot be matched to reference data. |

## Persistence and Data Model

Rimas uses two Entity Framework Core contexts:

- `ApplicationDbContext` manages the ASP.NET Core Identity model.
- `iUpContext` represents the operational Rimas database schema used by the application and import workflow.

Both contexts are registered through **ASP.NET Core Dependency Injection** and receive the SQL Server connection through `DbContextOptions`.

The repository and Unit of Work layers also receive `iUpContext` through constructor injection, ensuring that database context creation and lifetime management remain centralized in the application host.

Key operational entities include:

- `Platform` — supported import platforms.
- `Platformmapping` — mappings between source report fields and database columns.
- `Importsession` — temporary state for an import being prepared.
- `Importdetail` — import execution status and audit information.
- `Youtube`, `Orchard`, `Stem`, `Cinq` — platform-specific imported datasets.
- `Ytreference`, `Orchardreference` — reference datasets used during reconciliation.

The operational model is primarily database-first. The migrations included in `Rimas.Server/Migrations` are associated with the ASP.NET Core Identity context.

## Dependency Injection

The application host configures the persistence contexts and application dependencies centrally in `Program.cs`.

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<iUpContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IiUpContext>(serviceProvider =>
    serviceProvider.GetRequiredService<iUpContext>());
```

Repositories, the Unit of Work, application services, and managers use scoped lifetimes so they share the request-scoped EF Core context when appropriate.

## Configuration

Environment-specific and sensitive configuration is intentionally not committed to the repository.

`ApplicationDbContext` and `iUpContext` both obtain their SQL Server connection from:

```text
ConnectionStrings:DefaultConnection
```

JWT signing uses:

```text
Jwt:Key
Jwt:Issuer
Jwt:Audience
Jwt:RefreshTokenValidityInDays
```

The tracked `appsettings.json` contains no database credentials or JWT signing secret. ASP.NET Core configuration can provide these values from environment-specific configuration, .NET User Secrets, environment variables, or another external configuration provider.

## Technologies

| Area | Technology |
|---|---|
| Backend | .NET 8 / ASP.NET Core 8 |
| API | ASP.NET Core MVC / Controllers |
| ORM | Entity Framework Core 8.0.8 |
| Database | Microsoft SQL Server |
| Bulk data access | `Microsoft.Data.SqlClient`, `SqlBulkCopy` |
| Authentication | ASP.NET Core Identity + JWT Bearer + refresh tokens |
| Serialization | Newtonsoft.Json 13.0.3 |
| Frontend | Angular 13.1 |
| UI | Angular Material 13.3 + Bootstrap 5.1 |
| Reactive programming | RxJS 7.5 |
| Frontend language | TypeScript 4.4 |
| Notifications | ngx-toastr |
| Frontend testing | Jasmine + Karma |
| Hosting | ASP.NET Core SPA hosting / Azure App Service configuration |

## Main API Areas

| Method | Endpoint | Purpose |
|---|---|---|
| `POST` | `/api/auth/login` | Authenticate and issue JWT/refresh tokens. |
| `POST` | `/api/auth/refreshtoken` | Renew authentication tokens. |
| `GET/POST` | `/api/user` | User administration. |
| `GET` | `/api/platforms` | Retrieve platform information. |
| `POST` | `/api/platforms/create` | Create a platform. |
| `GET` | `/api/platforms/getmappings` | Retrieve platform mappings. |
| `POST` | `/api/uploads` | Upload a CSV and prepare mappings. |
| `POST` | `/api/uploads/processCsv` | Process and import CSV data. |
| `GET` | `/api/uploads/getstatus/{id}` | Retrieve import progress. |
| `GET` | `/api/uploads/getActiveUploads` | Retrieve active imports. |
| `DELETE` | `/api/uploads/delete/{id}` | Remove an import and associated data. |
| `GET` | `/api/no-reference` | Retrieve records without reference matches. |

## Authentication and Authorization

The Angular client uses JWT bearer authentication. Authenticated requests include an access token in the standard authorization header:

```http
Authorization: Bearer <access_token>
```

The backend validates the token and resolves the current user through custom JWT middleware. ASP.NET Core Identity provides user and role management, while the authentication service and controller manage token issuance, refresh, and revocation.

## Project Summary

Rimas demonstrates a complete data-ingestion workflow built with **Angular, ASP.NET Core, Entity Framework Core, and SQL Server**. Its primary engineering focus is the normalization of heterogeneous platform reports into a configurable relational model while maintaining import traceability, authentication, role-based user administration, and high-throughput bulk persistence.
