# TVET Licensing System

A centralized Training and Vocational Education and Training (TVET) Licensing Management System designed to manage institutes, trainers, trainees, training programs, enrollments, certificates, and financial records through a structured and secure software architecture.

> **Project Status:** Backend development and core business operations are implemented. Frontend development and integration are ongoing.

---

## Table of Contents

- [Overview](#overview)
- [Core Features](#core-features)
- [Technology Stack](#technology-stack)
- [System Architecture](#system-architecture)
- [Backend Structure](#backend-structure)
- [Security](#security)
- [Audit Logging and Transactions](#audit-logging-and-transactions)
- [Getting Started](#getting-started)
- [API Documentation](#api-documentation)
- [Frontend](#frontend)
- [Project Roadmap](#project-roadmap)
- [Development Notes](#development-notes)

---

## Overview

The TVET Licensing System aims to organize and simplify administrative operations related to vocational and technical training institutions.

The system provides a centralized backend for managing institutional data and related training activities while maintaining clear separation of responsibilities, secure access control, and reliable data operations.

The project follows **Clean Architecture** principles to improve maintainability, testability, and the ability to extend the system as development progresses.

## Core Features

### Management Modules

- **Institutes:** Manage training institutes and their information.
- **Trainers:** Manage trainer records.
- **Training Programs:** Manage available training programs.
- **Institute Programs:** Manage programs associated with institutes.
- **Trainees:** Manage trainee records.
- **Enrollments:** Manage trainee enrollment operations.
- **Certificates:** Manage certificate records.
- **Fee Bonds:** Manage financial bond records.
- **User Management:** Manage users, roles, and account activation.
- **Audit Logs:** Track important system operations.

### Authentication and Authorization

- User registration and login.
- JWT-based access tokens.
- Refresh token rotation.
- Refresh token revocation.
- Role-based authorization.
- Account activation and deactivation.
- Password hashing.
- Login failure tracking and account lockout controls.

### Data Integrity

- Transactional business operations.
- Atomic persistence of business changes and their audit records.
- Serializable transactions for operations requiring stronger isolation.
- Database-level constraints and indexes.

## Technology Stack

| Component | Technology |
|---|---|
| Backend Language | C# |
| Backend Framework | ASP.NET Core Web API |
| Target Framework | .NET 10 |
| Architecture | Clean Architecture |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server |
| Authentication | JWT Bearer Authentication |
| Authorization | Role-Based Authorization |
| API Documentation | Swagger / OpenAPI |
| Frontend | To be completed |
| Version Control | Git and GitHub |

## System Architecture

The backend is organized according to Clean Architecture, separating business rules from infrastructure and presentation concerns.

```text
                    Client Application
                           |
                           v
                    ASP.NET Core API
                           |
                           v
                 Application Layer
                  /              \
                 v                v
          Domain Layer      Service Interfaces
                                  |
                                  v
                         Infrastructure Layer
                                  |
                                  v
                            SQL Server
```

### Architecture Layers

| Layer | Responsibility |
|---|---|
| Domain | Core entities and business rules. |
| Application | Use cases, services, DTOs, and interfaces. |
| Infrastructure | Database access, repositories, and persistence implementations. |
| API | HTTP endpoints, authentication, authorization, and middleware. |
| Client | User interface and API integration. |

## Backend Structure

```text
TVETLicensingSystem/
│
├── Server/
│   ├── TVETLicensing.Api/
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   ├── Services/
│   │   └── Program.cs
│   │
│   ├── TVETLicensing.Application/
│   │   ├── DTO/
│   │   ├── Interfaces/
│   │   ├── Requests/
│   │   ├── Exceptions/
│   │   └── Services/
│   │
│   ├── TVETLicensing.Domain/
│   │   └── Entities/
│   │
│   └── TVETLicensing.Infrastructure/
│       ├── Configurations/
│       ├── Persistence/
│       ├── Repositories/
│       └── DependencyInjection.cs
│
├── Client/
│   └── TVETLicensing.WinForms/
│
└── README.md
```

*The directory tree may be expanded as additional modules and frontend components are completed.*

## Security

Security is implemented as part of the backend design.

Current security mechanisms include:

- JWT token validation.
- Access and refresh token separation.
- Secure refresh token storage using cryptographic hashes.
- Refresh token rotation and revocation.
- Role-based endpoint protection.
- Validation of user account status.
- Password hashing.
- Rate limiting for authentication endpoints.
- Centralized exception handling.

## Audit Logging and Transactions

The system uses audit logging to record important business operations.

A key design requirement is that a business operation and its corresponding audit record must succeed or fail together.

The backend uses a shared `DbContext` and `IUnitOfWork` to execute these operations within a database transaction.

The intended workflow is:

1. Begin a database transaction.
2. Execute the business operation.
3. Persist the business changes.
4. Create and persist the audit record.
5. Commit the transaction.

If an operation or its audit record fails, the transaction is rolled back.

This prevents successful business changes from being committed without their corresponding audit records.

## Getting Started

### Prerequisites

- .NET 10 SDK.
- Microsoft SQL Server.
- Visual Studio or another compatible .NET development environment.
- Git.

### Clone the Repository

```bash
git clone <REPOSITORY_URL>
cd TVETLicensingSystem
```

### Configure the Database

Before running the API:

1. Create or select a SQL Server database.
2. Configure the database connection string using the project's configuration mechanism.
3. Configure the required authentication settings.
4. Ensure the database schema is available.

> **Configuration note:** Add the exact configuration keys, database initialization procedure, and required SQL scripts here when the deployment setup is finalized.

### Build the Backend

```bash
dotnet build Server/TVETLicensing.Api/TVETLicensing.Api.csproj
```

### Run the API

```bash
dotnet run --project Server/TVETLicensing.Api/TVETLicensing.Api.csproj
```

*The API requires valid database and authentication configuration before it can run successfully.*

## API Documentation

The API exposes RESTful endpoints for the system's management modules.

Swagger / OpenAPI is used to explore and test available endpoints.

After running the API, open its configured Swagger endpoint.

> Add the final API URL and endpoint documentation here once the deployment configuration is established.

## Frontend

<sub>STATUS: IN PROGRESS — THIS SECTION IS INTENTIONALLY RESERVED FOR FUTURE UPDATES.</sub>

This section will document the completed client application and its integration with the backend API.

Planned documentation:

- Frontend technology and architecture.
- Application screenshots.
- Login and authentication workflow.
- Dashboard and navigation.
- Management screens.
- API integration.
- Error handling and validation.
- User roles and permissions.
- Installation and execution instructions.

### Screenshots

<!-- Add application screenshots here after completing the frontend. -->

<!--
![Login Screen](docs/screenshots/login.png)
![Dashboard](docs/screenshots/dashboard.png)
-->

### Frontend Architecture

<!-- Document the frontend structure and design decisions here. -->

### API Integration

<!-- Document API communication, token handling, and error handling here. -->

## Project Roadmap

### Backend

- [x] Clean Architecture foundation.
- [x] Core management services.
- [x] Authentication and authorization.
- [x] JWT access and refresh token handling.
- [x] Audit logging.
- [x] Transactional business operations.
- [x] Rate limiting.
- [ ] Complete integration and end-to-end testing.
- [ ] Deployment configuration and documentation.

### Frontend

- [ ] Complete application interface.
- [ ] Implement authentication screens.
- [ ] Integrate frontend with backend APIs.
- [ ] Implement management screens.
- [ ] Implement role-based UI permissions.
- [ ] Add validation and error handling.
- [ ] Complete responsive design where applicable.
- [ ] Add application screenshots and usage documentation.

*Update these checklists as features are implemented and verified.*

## Development Notes

This project is actively evolving. The README is structured to accommodate future changes without requiring a complete rewrite.

When adding new functionality, update the relevant sections:

- Add new modules under **Core Features**.
- Update dependencies under **Technology Stack**.
- Reflect architectural changes under **System Architecture**.
- Document new security mechanisms under **Security**.
- Add frontend screenshots and integration details under **Frontend**.
- Update the roadmap only when tasks have been completed and verified.

---

## License

<!-- Specify the project license here when one is selected. -->

**License:** Not specified yet.
