# Project Management System

A full-stack project management application built with **Angular 20** and **ASP.NET Core 9 Web API**, using **PostgreSQL** for data persistence.

## 1. Project Structure

```text
ProjectManagementSystem2/
│
├── frontend/                         # Angular application
│   ├── public/
│   ├── src/
│   ├── package.json
│   ├── package-lock.json
│   └── angular.json
│
├── backend/                          # ASP.NET Core backend
│   ├── ProjectManagement.Api/
│   ├── ProjectManagement.Application/
│   ├── ProjectManagement.Infrastructure/
│   ├── ProjectManagementSystem.Domain/
│   └── ProjectManagementSystem.sln
│
├── .gitignore
├── .gitattributes
└── README.md
```

### Backend architecture

- **API:** HTTP endpoints, controllers, authentication, and application configuration.
- **Application:** Business logic, services, DTOs, and interfaces.
- **Infrastructure:** Database context, Entity Framework Core, migrations, and repository implementations.
- **Domain:** Core business entities and domain models.

## 2. Prerequisites

Install the following before setting up the project:

| Software | Version |
|---|---|
| Git | Latest stable |
| Node.js | 20.19+ or compatible Angular-supported version |
| npm | Compatible with installed Node.js |
| .NET SDK | 9.0 |
| PostgreSQL | 16 recommended |
| Visual Studio | 2022 or compatible C# development environment |

You can verify your installations:

```bash
git --version
node --version
npm --version
dotnet --version
psql --version
```

## 3. Clone the Repository

```bash
git clone <REPOSITORY_URL>
cd ProjectManagementSystem2
```

Replace `<REPOSITORY_URL>` with the actual Git repository URL.

## 4. Backend Setup

### Step 1: Restore dependencies

From the repository root:

```bash
dotnet restore backend/ProjectManagementSystem.sln
```

### Step 2: Configure PostgreSQL

Create a local PostgreSQL database and database user.

For example, your local database configuration could use:

- Database: `project_management_dev`
- Username: `pms_dev`
- Host: `localhost`
- Port: `5435`

These are example development settings. Each developer should use their own local database credentials.

### Step 3: Configure local secrets

The backend uses .NET User Secrets for local development configuration.

Set the database connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5435;Database=project_management_dev;Username=pms_dev;Password=YOUR_LOCAL_PASSWORD" --project backend/ProjectManagement.Api
```

Configure JWT authentication:

```bash
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)" --project backend/ProjectManagement.Api

dotnet user-secrets set "Jwt:Issuer" "ProjectManagementSystem-Local" --project backend/ProjectManagement.Api

dotnet user-secrets set "Jwt:Audience" "ProjectManagementSystem-Local" --project backend/ProjectManagement.Api
```

Each developer must create their own local secrets.

**Never commit passwords, JWT secrets, access tokens, or production credentials to Git.**

### Step 4: Install Entity Framework Core CLI

If you do not already have the EF Core CLI tool:

```bash
dotnet tool install --global dotnet-ef --version 9.0.0
```

If it is already installed at another version:

```bash
dotnet tool update --global dotnet-ef --version 9.0.0 --allow-downgrade
```

### Step 5: Apply database migrations

From the repository root:

```bash
dotnet ef database update \
  --project backend/ProjectManagement.Infrastructure \
  --startup-project backend/ProjectManagement.Api
```

This creates or updates the database schema using the existing Entity Framework Core migrations.

### Step 6: Run the backend

```bash
dotnet run --project backend/ProjectManagement.Api --launch-profile http
```

The HTTP API should be available at:

```text
http://localhost:5088
```

The HTTPS launch profile uses:

```text
https://localhost:7058
```

## 5. Frontend Setup

Open a second terminal from the repository root.

### Step 1: Navigate to the frontend

```bash
cd frontend
```

### Step 2: Install dependencies

```bash
npm ci
```

### Step 3: Start the Angular development server

```bash
npm start
```

Open your browser:

```text
http://localhost:4200
```

The Angular development server supports automatic reloads when source files change.

### Step 4: API proxy configuration

The frontend contains a proxy configuration file:

```text
frontend/proxy.conf.json
```

Ensure its API target matches the backend launch profile you are using.

For example, the HTTPS backend target is:

```text
https://localhost:7058
```

The HTTP backend target is:

```text
http://localhost:5088
```

If the proxy uses HTTPS, make sure your local ASP.NET Core development certificate is trusted.

## 6. Build and Test

### Backend

Build the complete backend solution:

```bash
dotnet build backend/ProjectManagementSystem.sln
```

Run backend tests when test projects are available:

```bash
dotnet test backend/ProjectManagementSystem.sln
```

### Frontend

Build the Angular application:

```bash
cd frontend
npm run build
```

Run frontend unit tests:

```bash
npm test
```

## 7. Development URLs

| Application | URL |
|---|---|
| Angular frontend | http://localhost:4200 |
| Backend HTTP API | http://localhost:5088 |
| Backend HTTPS API | https://localhost:7058 |

## 8. Important Development Guidelines

- Never commit local passwords, API keys, JWT secrets, or production credentials.
- Use .NET User Secrets for backend local configuration.
- Do not commit `node_modules/`, `bin/`, or `obj/`.
- Create database migrations when changing the database model.
- Keep frontend and backend changes organized in their respective directories.
- Pull the latest team changes before starting new work.
- Test your changes before committing or pushing.

## 9. Useful Resources

- [Angular Documentation](https://angular.dev/)
- [Angular CLI Documentation](https://angular.dev/tools/cli)
- [ASP.NET Core Documentation](https://learn.microsoft.com/aspnet/core/)
- [Entity Framework Core Documentation](https://learn.microsoft.com/ef/core/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)

---

**Project Management System** — Full-stack application using Angular, ASP.NET Core, and PostgreSQL.
