# Kursplassen
Kursplassen is a REST API developed as part of the Advanced Programming course examination at Goxstad 
Akademiet.

The API is built using C# and ASP.NET Core (.NET 10), with MySQL as the database and Entity Framework 
Core for data access.

The system allows instructors to create, update, and delete courses, while participants can browse 
available courses, register for courses, and cancel their registrations.

The application includes JWT authentication, role-based authorisation, and business rule validation, 
including course capacity limits and registration deadlines.

## Table of Contents

- [Technologies](#technologies)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
    - [Prerequisites](#prerequisites)
    - [MySQL Database Setup](#mysql-database-setup)
    - [Application Configuration](#application-configuration)
    - [Database Migrations](#database-migrations)
    - [Running the Application](#running-the-application)
    - [OpenAPI Documentation](#openapi-documentation)
    - [Development Test Data](#development-test-data)
- [API Endpoints](#api-endpoints)
- [Business Rules](#business-rules)
- [Testing](#testing)
- [Design Decisions](#design-decisions)
- [AI Usage and Reflection](#ai-usage-and-reflection)
- [Portfolio Reflection](#portfolio-reflection)

## Technologies
- **Language:** C#
- **Framework:** ASP.NET Core (.NET 10)
- **Database:** MySQL
- **ORM:** Entity Framework Core
- **Database environment:** Docker
- **Authentication:** JWT (JSON Web Tokens)
- **Password security:** Password hashing
- **Testing:** xUnit and ASP.NET Core integration testing
- **API testing:** Rider HTTP Client (`requests.http`)
- **IDE:** JetBrains Rider
- **Version control:** Git and GitHub

## Project Structure
The solution is divided into two projects:
- **Kursplassen.Api** – The ASP.NET Core Web API containing the application logic, database configuration, 
authentication, and endpoints.
- **Kursplassen.Tests** – Automated unit and integration tests.

The API project is organised into the following folders:

| Folder       | Purpose                                                                 |
|--------------|-------------------------------------------------------------------------|
| Controllers  | Handles incoming HTTP requests and returns responses.                   |
| Data         | Contains the database context and development data seeder.              |
| DTOs         | Defines request and response objects used by the API.                   |
| Exceptions   | Contains custom exceptions for application errors.                      |
| HealthChecks | Provides application health-check functionality.                        |
| Middleware   | Handles cross-cutting concerns such as exception handling.              |
| Migrations   | Contains Entity Framework Core database migrations.                     |
| Models       | Defines the application's entities and enumerations.                    |
| Services     | Contains business logic for courses, registrations, and authentication. |
| Validation   | Contains business rule validation logic.                                |

## Getting Started
### Prerequisites
Before running the application, ensure the following are installed:

- .NET 10 SDK
- Docker Desktop
- MySQL database running in Docker
- An IDE such as JetBrains Rider or Visual Studio
- Entity Framework Core CLI tools (`dotnet-ef`) for database migrations

The application requires a running MySQL database and valid configuration for the database connection 
and JWT authentication.

### MySQL Database Setup
The application uses a MySQL database running in Docker.

During development, the following Docker configuration was used:
- **Docker image:** `yngvemag/ga-mysql-db`
- **Container name:** `ga-mysql-2025`
- **MySQL port:** `3306`
- **Database name:** `kursplassen`

To start the existing development container:
```bash
docker start ga-mysql-2025
```
To verify that the container is running:
```bash
docker ps
```

The application connects to MySQL through `127.0.0.1:3306`.

**Note:** These commands start an existing Docker container. A new environment requires a MySQL container 
to be created and configured separately. Database credentials are not included in the repository.

**Note for examiners:** The MySQL Docker image (`yngvemag/ga-mysql-db`) was provided by Goxstad Akademiet for 
development. The command `docker start ga-mysql-2025` refers to my existing local container.

When running the project on another computer, a new MySQL container must be created, or an existing MySQL server can be 
used. The database connection string must be configured accordingly, and the Entity Framework Core migrations must be 
applied before starting the API.

### Application Configuration
The application uses .NET User Secrets to store sensitive configuration during development.

The following configuration values are required:

| Configuration key                       | Description                                        |
|-----------------------------------------|----------------------------------------------------|
| `ConnectionStrings:KursplassenDatabase` | MySQL database connection string                   |
| `Jwt:Issuer`                            | JWT token issuer                                   |
| `Jwt:Audience`                          | JWT token audience                                 |
| `Jwt:Key`                               | Base64-encoded JWT signing key containing 32 bytes |

To initialise User Secrets for the API project, run:
```bash
dotnet user-secrets init --project Kursplassen.Api
```

The configuration values can then be added using the `dotnet user-secrets set` command.

For example, the database connection string can be configured using:
```bash
dotnet user-secrets set "ConnectionStrings:KursplassenDatabase" "Server=127.0.0.1;Port=3306;Database=kursplassen;User=YOUR_USERNAME;Password=YOUR_PASSWORD;" --project Kursplassen.Api
```

Replace the placeholder username and password with the credentials for your MySQL database.

The JWT issuer, audience, and signing key must also be configured before starting the application. 
The signing key must be a Base64-encoded value representing exactly 32 bytes.


For example, configure the JWT settings using:
```bash
dotnet user-secrets set "Jwt:Issuer" "Kursplassen.Api" --project Kursplassen.Api
dotnet user-secrets set "Jwt:Audience" "Kursplassen.Client" --project Kursplassen.Api
```

Generate a secure 32-byte signing key using PowerShell:
```powershell
$key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
dotnet user-secrets set "Jwt:Key" $key --project Kursplassen.Api
```

The issuer and audience values are examples and can be changed, provided they are configured consistently. The signing key must be kept private and must not be included in the submitted project.


**Security:** Database credentials and JWT signing keys must not be committed to Git or included in 
the repository.

### Database Migrations
The application uses Entity Framework Core Code First migrations to manage the MySQL database schema.

After starting the MySQL Docker container and configuring the connection string, apply the existing 
migrations by running the following command from the solution root:

```bash
dotnet ef database update --project Kursplassen.Api --startup-project Kursplassen.Api
```

This applies any pending migrations to the configured MySQL database, creating or updating the required 
database tables.

The application must have access to the MySQL server, and the database user must have sufficient 
permissions to apply migrations.

Existing migrations are stored in the `Kursplassen.Api/Migrations` folder.

### Running the Application
After configuring the database, applying the migrations, and setting up JWT authentication, start the 
API from the solution root:
```bash
dotnet run --project Kursplassen.Api
```

Alternatively, run the `Kursplassen.Api` project directly from JetBrains Rider.

During local development, the API is accessible at:
[http://localhost:5046](http://localhost:5046)

To verify that the application is running, open:
[http://localhost:5046/health](http://localhost:5046/health)

The health check endpoint verifies the application's health, including database connectivity. A 
successful check returns HTTP `200 OK`.

When running in the `Development` environment, the application automatically seeds development users, 
courses, and registrations if they do not already exist.

### OpenAPI Documentation

The API automatically generates an OpenAPI 3.1 document in the Development
environment.

The document is available at:

http://localhost:5046/openapi/v1.json

It describes the available API endpoints, request parameters, and request
DTO schemas.

### Development Test Data
When running in the `Development` environment, the application automatically seeds sample users, 
courses, and registrations for testing.

The following user accounts are available:

| Email               | Role        |
|---------------------|-------------|
| `ida@example.com`   | Instructor  |
| `omar@example.com`  | Instructor  |
| `nora@example.com`  | Participant |
| `emil@example.com`  | Participant |
| `sara@example.com`  | Participant |
| `jonas@example.com` | Participant |

All seeded accounts use the development-only password `TestPassword123!`.

The seeded courses include published, draft, cancelled, fully booked, and past courses. These allow 
different business rules and API responses to be tested.

**Note:** Development data is intended for local testing only. The seeder does not run outside the 
`Development` environment.

## API Endpoints
The API provides endpoints for authentication, course management, participant registrations, and 
application health monitoring.

### Authentication

| Method | Endpoint             | Description                                 |
|--------|----------------------|---------------------------------------------|
| POST   | `/api/auth/register` | Register a new participant account          |
| POST   | `/api/auth/login`    | Authenticate a user and receive a JWT token |

New accounts created through the registration endpoint are assigned the `Participant` role.

### Courses

| Method | Endpoint            | Description                         |
|--------|---------------------|-------------------------------------|
| GET    | `/api/courses`      | Retrieve published upcoming courses |
| GET    | `/api/courses/{id}` | Retrieve a course by ID             |
| POST   | `/api/courses`      | Create a course (Instructor)        |
| PUT    | `/api/courses/{id}` | Update a course (Instructor, owner) |
| DELETE | `/api/courses/{id}` | Delete a course (Instructor, owner) |

### Registrations

| Method | Endpoint                                | Description                                            |
|--------|-----------------------------------------|--------------------------------------------------------|
| POST   | `/api/courses/{courseId}/registrations` | Register for a course (Participant)                    |
| GET    | `/api/registrations/mine`               | Retrieve the authenticated participant's registrations |
| DELETE | `/api/registrations/{id}`               | Cancel the authenticated participant's registration    |

### Health Check

| Method | Endpoint  | Description                           |
|--------|-----------|---------------------------------------|
| GET    | `/health` | Check application and database health |

Protected endpoints require a valid JWT token in the `Authorization: Bearer <token>` header.

The API uses role-based authorisation to restrict instructor and participant operations.

## Business Rules
The application enforces business rules to maintain data integrity and prevent invalid operations.

### Course Management
- Only authenticated instructors can create courses.
- Instructors can update or delete only courses they own.
- The public course listing includes only published courses with future start dates.
- Courses with active registrations cannot be deleted.

### Course Registrations
- Only authenticated participants can register for courses.
- Participants can register only for published courses that have not started.
- Registration is rejected when a course has reached its capacity.
- Participants cannot have more than one active registration for the same course.
- Participants can view and cancel only their own registrations.
- Cancelling a registration preserves its history and releases the participant's place.
- A participant can register again after cancelling a previous registration.

### Concurrency and Data Integrity
Course registration uses a database transaction and row-level locking to prevent concurrent requests 
from exceeding a course's capacity.

The database also enforces constraints to protect the integrity of course and registration records.

## Testing
The application has been tested using automated tests and manual HTTP requests.

### Automated Tests
The `Kursplassen.Tests` project uses xUnit for unit and integration testing.

To run the automated tests, execute the following command from the solution root:
```bash
dotnet test
```

The test suite currently contains three tests:
- Two unit tests.
- One integration test using `WebApplicationFactory`.

The latest verified test run completed successfully with three tests passed and zero failed.

### Manual API Testing
Manual API testing is performed using the Rider HTTP Client.

Example requests are available in:
`Kursplassen.Api/requests.http`

The HTTP client environment variables are provided in `Kursplassen.Api/http-client.env.json`. Select the `dev` 
environment in Rider when running the example requests. The file contains development-only test credentials.

The account `kalisha@example.com` is not automatically seeded and must be registered before using requests that depend 
on it.

The file includes requests for authentication, course management, registrations, and health checks.

It also demonstrates error scenarios, including unauthorised access, insufficient permissions, 
duplicate registrations, full courses, and invalid operations.

To run the requests:
1. Start the MySQL database and the API.
2. Open `requests.http` in JetBrains Rider.
3. Execute the login requests to obtain JWT tokens.
4. Run the remaining requests individually to test the endpoints.

Some requests create or modify database records. Repeated testing may require different test data or 
resetting the affected records.

## Design Decisions
### Architecture
The application separates responsibilities between controllers, services, DTOs, and the database context.

Controllers handle HTTP requests and responses, while services contain the business logic. DTOs are 
used to define the data exchanged through the API, keeping the database entities separate from the external API contracts.

### Database Design
Entity Framework Core Code First was chosen to define the database schema through C# models and migrations.

Courses, users, and registrations are stored as separate entities with relationships enforced through 
foreign keys.

Cancelled registrations are retained in the database to preserve registration history.

### Authentication and Authorisation
JWT authentication is used to identify users and protect endpoints.

Role-based authorisation distinguishes between instructors and participants. Additional ownership 
checks ensure that instructors can modify only their own courses and participants can manage only 
their own registrations.

Passwords are stored as hashes rather than plaintext.

### Rate Limiting
The login endpoint uses a fixed-window rate limiter that allows five requests
per minute per client IP address.

Requests exceeding this limit receive HTTP 429 (Too Many Requests).

Rate limiting was applied to login to reduce repeated authentication attempts
and help protect against automated password-guessing attacks.

### Error Handling
The application uses a global exception handler to provide consistent HTTP error responses.

Business rule violations are handled through application exceptions and appropriate HTTP status codes.

### Concurrency
Course registration uses database transactions and row-level locking to prevent multiple simultaneous 
registrations from exceeding the available capacity.

## AI Usage and Reflection
ChatGPT was used as a support tool during the development of Kursplassen. It was used to explain 
programming concepts, discuss implementation approaches, review code, troubleshoot errors and 
improve documentation.

AI assistance was particularly useful when working with Entity Framework Core, JWT authentication, 
database relationships, validation, and concurrency handling. It helped me understand different 
approaches and identify potential problems before implementing or testing solutions.

I used the suggestions as guidance rather than accepting them automatically. I made the implementation 
decisions, wrote and adapted the code, reviewed the proposed approaches, and tested the application 
to verify that it behaved as expected. I adjusted suggestions to fit the project's requirements and 
existing architecture.

One limitation of AI assistance was that suggestions sometimes required additional verification or 
did not fully account for the current state of the project. This made it important to check explanations 
against the actual implementation, test the results, and ensure that I understood the solutions before 
using them.

Overall, AI helped me work through technical challenges, improve the structure of the application, 
and document the project more clearly. I remain responsible for the final implementation and the 
technical decisions made throughout the project.

## Portfolio Reflection
For this examination, I chose to submit Kursplassen, a REST API developed specifically for the 
Advanced Programming examination. I decided to focus on building a complete application rather 
than reusing code from previous assignments.

The submission includes the API source code, database models and migrations, automated tests, 
HTTP request examples, documentation, Git commit history, and a video presentation.

I chose to include these elements because they demonstrate different aspects of my backend 
development skills. The API demonstrates my ability to work with ASP.NET Core, Entity 
Framework Core, MySQL, JWT authentication, authorisation, and business logic. The automated 
tests demonstrate how I verify functionality and expected behaviour, while the HTTP examples 
make it easier to test the application manually.

The README documents the architecture, technical decisions, and instructions for running the 
project. The Git history demonstrates how the solution developed over time, including the 
implementation of features, testing, and improvements. The video presentation allows me to 
demonstrate the application and explain my decisions.

Together, these elements provide evidence of my understanding of backend development, my 
implementation process, and my ability to explain and evaluate my own work.