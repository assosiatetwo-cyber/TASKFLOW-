# TaskFlow - Project Management Platform

TaskFlow is a multi-tenant project management SaaS application inspired by Jira and Trello.

## Project Status

This repository is in active development.

Completed:

- Clean Architecture solution structure
- .NET 10 backend foundation
- EF Core PostgreSQL infrastructure
- `Organization` domain entity
- Initial Organizations database migration
- Swagger and OpenAPI documentation
- ASP.NET Core user-secrets configuration
- ASP.NET Core Identity user persistence
- Account registration endpoint
- Login endpoint
- JWT access-token issuance
- Bearer authentication
- JWT refresh tokens
- Refresh-token rotation
- Secure refresh-token storage and logout revocation
- Organization creation and membership
- Organization-scoped tenant isolation
- Organization invitations
- Organization member management
- Team creation and organization-scoped team listing
- Team member assignment and removal
- Project creation, update, listing, and archive/restore
- Project member management
- Task CRUD and status changes
- Task priority, assignee, due date, and Kanban position fields
- Subtasks with completion and ordering
- Task comments
- Task activity history
- In-app notifications and unread counts
- Task assignment and comment notification hooks
- FluentValidation and task search validation
- Task filtering, sorting, and pagination
- Centralized problem-details exception handling
- Authenticated SignalR notifications hub
- Angular 22 standalone application
- Tailwind CSS and Angular Material foundation
- Feature-based Angular routing structure
- Authentication HTTP interceptor and route guard
- Responsive dashboard application shell
- API-backed organizations and projects views
- API-backed tasks and Kanban views
- Angular CDK Kanban drag and drop
- Persistent task status and position changes
- Kanban task detail panel

Planned:
- Role-based authorization
- Real-time SignalR updates
- Unit, integration, and security tests

## Technology Stack

### Backend

- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core 10
- PostgreSQL 18
- Npgsql
- Swagger / OpenAPI
- ASP.NET Core Identity
- JWT authentication
- FluentValidation
- SignalR
- xUnit

### Frontend

The Angular application will be created in a later phase. Planned technologies include Angular, TypeScript, Angular Material, RxJS, Angular Signals, Reactive Forms, Angular CDK, and route guards.

## Repository Structure

```text
TaskFlow/
├── backend/
│   ├── TaskFlow.API/
│   ├── TaskFlow.Application/
│   ├── TaskFlow.Domain/
│   ├── TaskFlow.Infrastructure/
│   └── TaskFlow.Tests/
├── frontend/
├── global.json
└── README.md
```

## Architecture

TaskFlow follows Clean Architecture. Dependencies point toward the Domain and Application layers.

```text
TaskFlow.API
├── HTTP endpoints
├── Authentication and authorization
├── OpenAPI configuration
└── Dependency injection

TaskFlow.Application
├── Use cases
├── DTOs
├── Interfaces
└── Validation

TaskFlow.Domain
├── Entities
├── Value objects
├── Enums
└── Domain rules

TaskFlow.Infrastructure
├── EF Core DbContext
├── PostgreSQL provider
├── Fluent API configurations
└── External service implementations
```

Project dependencies:

```text
API -> Application -> Domain
API -> Infrastructure -> Application -> Domain
Infrastructure -> Domain
Tests -> API, Application, Infrastructure, Domain
```

The API should not expose EF Core entities directly. HTTP contracts are added as DTOs in the Application layer.

## Initial Database Model

The first database entity is `Organization`:

| Property | PostgreSQL type | Constraint |
|---|---|---|
| `Id` | `uuid` | Primary key |
| `Name` | `character varying(200)` | Required |
| `Slug` | `character varying(100)` | Required and unique |

Core entities planned for later phases:

- `OrganizationMember`
- `Team`
- `TeamMember`
- `Project`
- `ProjectMember`
- `Task`
- `Subtask`
- `Comment`
- `Notification`
- `ActivityLog`
- `RefreshToken`

## Multi-Tenancy Design

TaskFlow uses a shared PostgreSQL database with organization-based tenant separation.

Tenant-owned records must include an `OrganizationId`, and every read or write must be scoped to the authenticated organization. Authorization must verify both organization membership and the required role or resource permission.

Required security rule:

> A user in Organization A must not read, create, update, or delete a record belonging to Organization B.

UI restrictions are insufficient. Tenant isolation must be enforced in application and database query paths.

## Prerequisites

Install or verify:

- .NET 10 SDK `10.0.405`
- PostgreSQL 18
- Node.js and npm for Angular, from a later phase
- Entity Framework CLI:

```powershell
dotnet tool install --global dotnet-ef --version 10.*
```

The repository pins the SDK through [global.json](global.json).

## Local Backend Setup

### 1. Create the PostgreSQL database

```powershell
& "C:\Program Files\PostgreSQL\18\bin\psql.exe" -U postgres -c "CREATE DATABASE ""TaskFlow"";"
```

This command may prompt for the PostgreSQL password.

### 2. Configure local credentials

Store the connection string using ASP.NET Core user-secrets. Do not commit passwords.

```powershell
dotnet user-secrets set "ConnectionStrings:TaskFlow" "Host=localhost;Port=5432;Database=TaskFlow;Username=postgres;Password=YOUR_PASSWORD" --project backend/TaskFlow.API/TaskFlow.API.csproj
```

Development configuration contains the host, port, database name, and username but does not contain the password. User-secrets overrides configuration values in Development.

### 3. Build the solution

```powershell
dotnet build backend/TaskFlow.slnx
```

### 4. Apply migrations

```powershell
dotnet ef database update --project backend/TaskFlow.Infrastructure/TaskFlow.Infrastructure.csproj --startup-project backend/TaskFlow.API/TaskFlow.API.csproj
```

Create an additional migration after changing entities or Fluent API configuration:

```powershell
dotnet ef migrations add MigrationName --project backend/TaskFlow.Infrastructure/TaskFlow.Infrastructure.csproj --startup-project backend/TaskFlow.API/TaskFlow.API.csproj --output-dir Persistence/Migrations
```

### 5. Run the API

```powershell
dotnet run --project backend/TaskFlow.API/TaskFlow.API.csproj
```

Swagger UI:

- http://localhost:5081/swagger

OpenAPI document:

- http://localhost:5081/openapi/v1.json

## API Modules

The API will be organized into modules as features are implemented:

- Authentication
- Organizations
- Organization members
- Teams
- Projects
- Project members
- Tasks
- Subtasks
- Comments
- Activity
- Notifications
- Dashboard
- Kanban

## Angular Structure

A later phase will create:

```text
frontend/taskflow-angular/src/app/
├── core/
│   ├── auth/
│   ├── guards/
│   ├── interceptors/
│   ├── layout/
│   └── services/
├── features/
│   ├── dashboard/
│   ├── organizations/
│   ├── teams/
│   ├── projects/
│   ├── tasks/
│   ├── kanban/
│   └── notifications/
└── shared/
```

## Development Roadmap

1. Requirements and system design
2. Backend solution and domain foundation
3. EF Core and PostgreSQL
4. Authentication and security
5. Organizations, teams, and projects
6. Tasks, comments, and activity history
7. Filtering, pagination, validation, and SignalR
8. Angular foundation and authentication
9. Angular features and Kanban
10. Testing, security review, documentation, and GitHub delivery

## Testing

Run all tests:

```powershell
dotnet test backend/TaskFlow.slnx
```

Planned coverage:

- Domain rule tests
- Application use-case tests
- API integration tests
- PostgreSQL integration tests
- Authentication and authorization tests
- Multi-tenant isolation tests
- Angular component and service tests

## Security Guidelines

- Never commit passwords, JWT keys, refresh-token secrets, or connection strings.
- Use short-lived access tokens and rotating refresh tokens.
- Hash passwords through ASP.NET Core Identity or an appropriate password hasher.
- Validate incoming models at the API and application boundaries.
- Use organization and project authorization checks on every tenant resource.
- Return `404` for inaccessible tenant resources where exposing existence would be harmful.
- Centralize exception handling and avoid exposing internal database errors.
- Use HTTPS in deployed environments.

