# HospitalManagementSystem

A C# hospital management solution consisting of a REST Web API and a separate MVC web front-end that consumes it, backed by Entity Framework Core and SQL Server. It manages hospitals, departments, doctors, patients, appointments, and medical records.

## Features

- Manage hospitals and their departments
- Manage doctors (linked to departments)
- Manage patients
- Schedule and manage appointments (linking patients and doctors)
- Manage patient medical records
- Full REST API with Swagger documentation
- Separate MVC front-end (Razor views + Razor Pages) that consumes the API via `HttpClient`
- Automatic database migration on API startup
- CORS enabled for cross-origin requests
- Global exception handling middleware

## Technologies

- C# / ASP.NET Core (Web API + MVC)
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI (Swashbuckle)
- Razor Pages & Razor Views
- Layered architecture (DAL / BLL / WebApi / MVC) with repository and service patterns

## Architecture

The solution is split into four projects:

- **HospitalManagementSystem.DAL** — Data Access Layer: `AppDbContext`, entities, and repositories (Patient, Doctor, Appointment, Department, Hospital, MedicalRecord).
- **HospitalManagementSystem.BLL** — Business Logic Layer: services and interfaces for each entity.
- **HospitalManagementSystem.WebApi** — REST API: controllers, Swagger, CORS, exception handling middleware, and automatic migrations.
- **HospitalManagementSystem.MVC** — Web front-end: Razor Pages/Views that call the Web API via a configured `HttpClient`.

## Requirements

- .NET SDK installed (https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or full instance)
- A configured connection string named `DefaultConnection` in `appsettings.json` under both `HospitalManagementSystem.WebApi` and `HospitalManagementSystem.MVC`

## Installation and Run

git clone https://github.com/RenaMehdiyeva88/HospitalManagementSystem.git
cd HospitalManagementSystem

Update the `DefaultConnection` string in both projects' `appsettings.json` to point to your SQL Server instance. The Web API applies migrations automatically on startup.

Run the API first (note the port it starts on, e.g. `https://localhost:7150`):

cd HospitalManagementSystem.WebApi
dotnet run

Then, in a separate terminal, run the MVC front-end (make sure its `HttpClient` base address matches the API's actual port):

cd ../HospitalManagementSystem.MVC
dotnet run

Open the MVC site's URL in your browser to use the application, or open the API's `/swagger` endpoint to explore the API directly.

## Project Structure

HospitalManagementSystem/
├── HospitalManagementSystem.DAL/
│   ├── Data/AppDbContext.cs
│   └── Repositories/              # Patient, Doctor, Appointment, Department, Hospital, MedicalRecord + interfaces
├── HospitalManagementSystem.BLL/
│   └── Services/                  # Corresponding services + interfaces
├── HospitalManagementSystem.WebApi/
│   ├── Controllers/
│   └── Program.cs                 # API startup, Swagger, CORS, auto-migration
├── HospitalManagementSystem.MVC/
│   ├── Views/ / Pages/
│   └── Program.cs                 # MVC startup, HttpClient config
└── README.md

## Author

RenaMehdiyeva88 (https://github.com/RenaMehdiyeva88)
