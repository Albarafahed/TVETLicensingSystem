<div align="center">

  <h1>🏫 TVET Licensing System</h1>

  <p>
    <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/dotnetcore/dotnetcore-original.svg" alt=".NET 10" width="44" height="44" title=".NET 10" />&nbsp;&nbsp;&nbsp;
    <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/csharp/csharp-original.svg" alt="C#" width="44" height="44" title="C#" />&nbsp;&nbsp;&nbsp;
    <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/windows8/windows8-original.svg" alt="Windows Forms" width="44" height="44" title="Windows Forms" />&nbsp;&nbsp;&nbsp;
    <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/microsoftsqlserver/microsoftsqlserver-plain.svg" alt="SQL Server" width="44" height="44" title="SQL Server" />&nbsp;&nbsp;&nbsp;
    <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/swagger/swagger-original.svg" alt="Swagger" width="44" height="44" title="Swagger / OpenAPI" />&nbsp;&nbsp;&nbsp;
    <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/visualstudio/visualstudio-plain.svg" alt="Visual Studio" width="44" height="44" title="Visual Studio" />
  </p>

  <p>
    <img src="https://img.shields.io/badge/.NET_10-0B192C?style=flat-square" alt=".NET 10" />
    <img src="https://img.shields.io/badge/C%23-0B192C?style=flat-square" alt="C#" />
    <img src="https://img.shields.io/badge/ASP.NET_Core_API-0B192C?style=flat-square" alt="ASP.NET Core Web API" />
    <img src="https://img.shields.io/badge/Windows_Forms-0B192C?style=flat-square" alt="Windows Forms" />
    <img src="https://img.shields.io/badge/SQL_Server-0B192C?style=flat-square" alt="SQL Server" />
    <img src="https://img.shields.io/badge/EF_Core-0B192C?style=flat-square" alt="EF Core" />
    <img src="https://img.shields.io/badge/Clean_Architecture-0891B2?style=flat-square" alt="Clean Architecture" />
  </p>

  <p>
    <a href="https://github.com/Albarafahed/TVETLicensingSystem">
      <img src="https://img.shields.io/badge/GitHub-Repository-0891B2?style=for-the-badge&logo=github&logoColor=white&labelColor=0B192C" alt="GitHub Repository" />
    </a>
    <a href="https://github.com/Albarafahed/TVETLicensingSystem/stargazers">
      <img src="https://img.shields.io/github/stars/Albarafahed/TVETLicensingSystem?style=for-the-badge&logo=github&logoColor=06B6D4&label=Stars&labelColor=0B192C&color=164E63" alt="GitHub Stars" />
    </a>
  </p>

</div>

A centralized **Training and Vocational Education and Training (TVET) Licensing Management System** designed to manage training institutes, trainers, trainees, training programs, enrollments, certificates, and financial records through a structured and secure software architecture.

The system consists of a Windows desktop application integrated with an ASP.NET Core Web API and a centralized SQL Server database.

---

## 📌 Project Status

**Backend development, core business operations, Windows Forms client development, and API integration are implemented.**

The project follows Clean Architecture principles to maintain separation of concerns, improve maintainability, and support future development.

---

## 🎬 Project Demo

Watch the project walkthrough demonstrating the Windows Forms application, API endpoints through Swagger, and the main project architecture.

📹 [**View / Download the Project Demo**](https://github.com/Albarafahed/TVETLicensingSystem/blob/master/TVET-Licensing-Demo.mp4)

---

## 📑 Table of Contents

- [Project Status](#-project-status)
- [Project Demo](#-project-demo)
- [Screenshots](#-screenshots)
- [Key Features](#-key-features)
- [Technology Stack](#-technology-stack)
- [Architecture](#-architecture)
- [Project Structure](#-project-structure)
- [Prerequisites](#️-prerequisites)
- [Getting Started](#-getting-started)
- [Security and Authorization](#-security-and-authorization)
- [Database](#️-database)
- [Testing and Verification](#-testing-and-verification)
- [Future Improvements](#-future-improvements)
- [Author](#-author)
- [License](#-license)

---

# 📸 Screenshots

Explore the main interfaces of the TVET Licensing System, from authentication and dashboard navigation to management operations and API documentation.

## 🔐 Authentication

<p align="center">

![Login Screen](Image/Login.png)

</p>

---

## 🏠 Main Dashboard

<p align="center">

![Main Dashboard](Image/Main.png)

</p>

---

## 🏢 Institutes Management

![Institutes List](Image/ListInstitutes.png)

![Add Institute Form](Image/AddInstitutes.png)

---

## 📚 Training Programs

![Training Programs List](Image/ListPrograms.png)

![Add Training Program Form](Image/AddTrainingPrograms.png)

![Institute Programs Management](Image/InstitutePrograms.png)

---

## 👨‍🏫 Trainers Management

![Trainers List](Image/listTrainers.png)

![Add Trainer Form](Image/AddTrainers.png)

---

## 🎓 Trainees Management

![Trainees List](Image/listTrainees.png)

![Add Trainee Form](Image/AddTrainees.png)

---

## 📝 Enrollments Management

![Enrollments Management](Image/ManageEnrollments.png)

---

## 💰 Financial Management

![Fee Bonds Management](Image/ManageFeeBonds.png)

---

## 🏅 Certificates Management

![Issue Certificate](Image/IssueCertificate.png)

---

## 👥 User Management

![Users List](Image/ListUser.png)

![Add User Form](Image/AddUser.png)

---

## 📊 Inquiries and Reports

![Inquiries and Reports](Image/InquiriesAndReports.png)

---

## 📋 Audit Logs

![Audit Logs](Image/AuditLogs.png)

---

## 📖 API Documentation — Swagger

![Swagger API Documentation - Authentication](Image/Swagger1.png)

![Swagger API Documentation - Management Endpoints](Image/Swagger2.png)

![Swagger API Documentation - Additional Endpoints](Image/Swagger3.png)

---

# 🚀 Key Features

## 🏢 Management Operations

- Training institute management.
- Trainer management.
- Trainee management.
- Training program management.
- Institute program management.
- Enrollment management.
- Certificate issuance and management.
- Fee bond management.
- Inquiries and reports.
- User management.

## 🔐 Authentication and Security

- JWT-based authentication.
- Role-based authorization.
- Secure password hashing.
- Access token and refresh token handling.
- Protected API endpoints.
- User-specific authorization rules.
- Audit logging for important operations.

## 🗄️ Data Management

- Centralized SQL Server database.
- Entity Framework Core for data access.
- Structured entity relationships.
- Database constraints and indexes.
- Transaction management through Unit of Work.
- Validation of business operations and data integrity.

## 🖥️ Desktop Application

- Windows Forms user interface.
- API-based communication with the backend.
- Organized forms for management operations.
- Centralized API client components.
- Authentication session handling.

---

# 🛠️ Technology Stack

| Area | Technologies |
|---|---|
| Backend | C#, ASP.NET Core Web API |
| Desktop Application | C#, Windows Forms |
| Framework | .NET 10 |
| Architecture | Clean Architecture |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server |
| Authentication | JWT, Refresh Tokens |
| API Documentation | Swagger / OpenAPI |
| Version Control | Git, GitHub |

---

# 🏗️ Architecture

The project follows **Clean Architecture** and separates responsibilities into four main backend layers:

- **Domain:** Core business entities and rules.
- **Application:** Application services, DTOs, requests, interfaces, and business use cases.
- **Infrastructure:** Database access, repositories, Entity Framework Core configurations, and security implementations.
- **API:** HTTP endpoints, controllers, middleware, and application entry point.

The Windows Forms client communicates with the backend through the ASP.NET Core Web API rather than accessing the database directly.

---

# 📂 Project Structure

```text
TVETLicensingSystem/
│
├── Client/
│   └── TVETLicensing.WinForms/
│       ├── ApiClients/
│       ├── Forms/
│       ├── Models/
│       ├── AppServices.cs
│       ├── GlobalUsings.cs
│       └── Program.cs
│
├── Server/
│   ├── TVETLicensing.Api/
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   ├── Properties/
│   │   ├── Services/
│   │   ├── Program.cs
│   │   ├── TVETLicensing.Api.csproj
│   │   └── appsettings.example.json
│   │
│   ├── TVETLicensing.Application/
│   │   ├── DTO/
│   │   ├── Exceptions/
│   │   ├── Interfaces/
│   │   ├── Requests/
│   │   └── Services/
│   │
│   ├── TVETLicensing.Domain/
│   │   └── Entities/
│   │
│   └── TVETLicensing.Infrastructure/
│       ├── Configurations/
│       ├── Persistence/
│       ├── Repositories/
│       ├── Security/
│       └── DependencyInjection.cs
│
├── Database/
│   ├── TVETLicensingDB.sql
│   └── TVETLicensingDB_Tests.sql
│
├── Image/
│   └── Application and Swagger screenshots
│
├── TVETLicensingSystem-Demo.wmv
└── README.md
```

This is a simplified overview of the main project directories, not an exhaustive list of every source file.

---

# ⚙️ Prerequisites

Before running the project, make sure you have:

- .NET 10 SDK.
- Visual Studio with .NET desktop development support.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).
- Git.

---

# 🚀 Getting Started

## 1. Clone the Repository

```bash
git clone https://github.com/Albarafahed/TVETLicensingSystem.git
cd TVETLicensingSystem
```

## 2. Set Up the Database

The repository includes SQL scripts for database initialization and verification.

1. Open SQL Server Management Studio.
2. Open `Database/TVETLicensingDB.sql`.
3. Execute the script to create and initialize the database, including its initial data.
4. Open `Database/TVETLicensingDB_Tests.sql`.
5. Execute the verification script and review its results.

> **Important:** The initialization script is intended for creating a new database. Do not execute it again against an already initialized database unless you intend to recreate its objects and data.

## 3. Configure the API

Navigate to:

```text
Server/TVETLicensing.Api/
```

Create a local `appsettings.json` using `appsettings.example.json` as a reference.

Configure the following settings:

| Configuration Key | Description |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `JwtSettings:SecretKey` | JWT signing secret |
| `JwtSettings:Issuer` | Token issuer |
| `JwtSettings:Audience` | Token audience |
| `JwtSettings:AccessTokenExpirationMinutes` | Access token lifetime in minutes |
| `JwtSettings:RefreshTokenExpirationDays` | Refresh token lifetime in days |

Example configuration structure:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION_STRING"
  },
  "JwtSettings": {
    "SecretKey": "YOUR_SECRET_KEY_AT_LEAST_32_BYTES",
    "Issuer": "YOUR_ISSUER",
    "Audience": "YOUR_AUDIENCE",
    "AccessTokenExpirationMinutes": 30,
    "RefreshTokenExpirationDays": 7
  }
}
```

**Security Notes:**

- Replace all example values with your actual environment configuration.
- The JWT secret key must contain at least 32 bytes.
- Keep production secrets outside source control.
- The local `appsettings.json` is excluded from Git.
- Only `appsettings.example.json` is tracked in the repository.

## 4. Build the Backend

From the repository root:

```bash
dotnet build Server/TVETLicensing.Api/TVETLicensing.Api.csproj
```

## 5. Run the API

```bash
dotnet run --project Server/TVETLicensing.Api/TVETLicensing.Api.csproj
```

When running in the Development environment, Swagger/OpenAPI documentation can be accessed through the configured Swagger endpoint.

## 6. Run the Windows Forms Application

1. Open the solution in Visual Studio.
2. Set `TVETLicensing.WinForms` as the startup project.
3. Verify that the API is running and the client API configuration points to the correct API address.
4. Build and run the desktop application.

---

# 🔒 Security and Authorization

The system implements several security mechanisms:

- JWT authentication for protected API requests.
- Role-based access control.
- Password hashing instead of storing plain-text passwords.
- Refresh token handling.
- Authorization checks for management operations.
- Audit logging to track important user activities.

---

# 🗄️ Database

The database is built with **Microsoft SQL Server** and accessed through **Entity Framework Core**.

The database initialization script includes:

- Database schema and tables.
- Relationships and foreign keys.
- Constraints and indexes.
- Initial data.

The separate verification script checks database requirements and reports its results.

---

# 🧪 Testing and Verification

The repository includes a SQL database verification script:

```text
Database/TVETLicensingDB_Tests.sql
```

Run this script after database initialization to verify the database structure and related requirements.

The API can also be built using:

```bash
dotnet build Server/TVETLicensing.Api/TVETLicensing.Api.csproj
```

---

# 🔮 Future Improvements

- Expand automated unit and integration test coverage.
- Improve deployment and environment configuration documentation.
- Continue improving application usability and maintainability.
- Extend reporting and operational capabilities as needed.

---

# 👨‍💻 Author

**ALBARA FAHED ALHARISSY**

- GitHub: [Albarafahed](https://github.com/Albarafahed)
- LinkedIn: [Albara Fahed Alharissy](https://www.linkedin.com/in/albara-csharp-developer/)

---

# 📄 License

No license has been specified for this repository yet.

---

<p align="center">

If you find this project useful, consider giving the repository a ⭐ on GitHub.

</p>
