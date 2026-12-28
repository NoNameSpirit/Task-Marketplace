# Task Marketplace

Task marketplace: customers publish tasks, executors respond, get assigned, chat, attach files, and receive ratings. The customer rates the executor after completion.

- .NET 10, 
- ASP.NET Core: Web API, Blazor Web App (Interactive Server).
- EF Core (SQL Server)
- MediatR (CQRS), 
- JWT, 
- Redis (Distributed Caching),
- Docker Compose.

# Requirements

- .NET 10 SDK 
- Docker Desktop 

##  Solution Structure

```text
Task Marketplace/
├── MainService/
│   ├── Task_Marketplace.Domain/ 			# Entities, enums, consts, repo interfaces
│   ├── Task_Marketplace.Application/ 		# Use Cases (MediatR), mapping, services (hasher, JWT, files)
│   ├── Task_Marketplace.Infrastructure/ 	# EF Core, DbContext, repos, migrations
│   ├── Task_Marketplace.Web_Api/ 			# REST API, controllers, JWT-auth, Swagger
│   └── Task_Marketplace.Blazor_Web_App/ 	# UI-client (Interactive Server), serivce-senders
├── Task_Marketplace.Shared/ 				# Request/response DTOs, Result<T>, PagedResult<T>, enums
└── Task_Marketplace.Tests/ 				# Tests (xUnit, NSubstitute, FluentAssertions)
```

# Start up:

1. Step: .env

- change .env-example and rename into .env (Change all variables in <...>):
```
# AppConfiguration.
AppConfiguration__ConnectionString=Server=sqlserver;Database=ProjectTaskDb;User Id=sa;Password=<YOUR_PASSWORD>;TrustServerCertificate=True;
AppConfiguration__Password=<YOUR_PASSWORD>

# JwtSettings.
JwtSettings__Key=<LONG_KEY_MIN_LENGTH_32>

# ApiSettings.
ApiSettings__ApiUrl=http://web_api:8080

# Redis 
ConnectionStrings__Redis=redis:6379
```

2. Step: run app

	2.1. Go to the root file, open CMD

	2.2. Open Docker

	2.3. Write commands into CMD

```bash
docker-compose down -v

docker-compose up --build
docker ps
```

### 3. Urls

| Service | URL |
|---|---|
| Swagger | http://localhost:7025/swagger/index.html |
| client1 | http://localhost:5020/ |
| client2 | http://localhost:5021/ |

# Set admin role 
By default, registration creates only Customer or Executor (the Admin role is forbidden in User.Create). To grant administrator rights:
- set correct, container_name, db password, db, account_login:
```bash
docker exec -it projecttask-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "<YOUR_PASSWORD_FROM_ENV>" -C -Q "UPDATE ProjectTaskDb.dbo.Users SET Role = 2 WHERE Name = 'YOUR_LOGIN'"
```

## Main Scenarios

1. **Registration / login** — `/register`, `/login`. The JWT is stored in `localStorage` and sent as a `Bearer` header.
2. **Customer** — creates a task (`/tasks`), searches and filters tasks by title, price, status, date, and project rating, sorts results by price or dates, views responses, assigns an executor, marks the task as done and rates the executor, chats, attaches files. Tasks can also be imported in bulk from JSON or XML.
3. **Executor** — browses, searches, filters, and sorts published tasks (`/tasks`), responds, and after assignment — `/my-assigned`, chat, attachments.
4. **Admin** — `/admin/users` (roles, blocking, deletion), `/admin/actions` (activity log).

# Tests

Run tests (using CMD, or FCC):

```bash
dotnet test
```

# CI/CD

GitHub Actions automatically runs CI checks on every push and Pull Request to main.

The workflow performs:
- NuGet dependency restoration.
- Code formatting validation.
- Solution build.
- Unit tests execution.

Test results are uploaded as a GitHub artifact, including when tests fail.