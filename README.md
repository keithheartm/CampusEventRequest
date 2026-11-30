# Campus Event Request

**A Web-Based Event Request Submission and Tracking System for the Student Affairs Office of Divine Word College of Calapan, Inc.**

## Project Overview

Campus Event Request is a web-based system developed to simplify the submission, evaluation, and monitoring of campus event applications. It provides students and organization representatives with an organized platform for submitting event requests and supporting documents while allowing the Student Affairs Office to review applications and provide feedback.

The system also provides administrative functions for managing user accounts, event categories, venues, reports, and system configurations.

## Project Objectives

- Simplify the submission of campus event requests.
- Reduce manual processing of event applications.
- Provide an organized approval and rejection process.
- Allow students to monitor their application status.
- Improve event scheduling and venue management.
- Provide reports and dashboard visualizations.

## System Users

### Administrator

- Dashboard monitoring
- User management
- Role assignment
- Event category management
- Venue management
- Event request monitoring
- Report generation
- System settings
- Account profile and security

### SAO Personnel

- Dashboard monitoring
- Event request evaluation
- Supporting document review
- Approval and rejection of requests
- Remarks and feedback
- Request status history
- Notifications
- Report generation

### Student

- Personal dashboard
- Event request submission
- Supporting document upload
- View, edit, and delete pending requests
- Request status tracking
- View SAO remarks and feedback
- Notifications

## Functional Requirements

The system implements the following major functional requirements:

- Create, Read, Update, and Delete (CRUD) functions
- Report generation
- Dashboard visualization
- Role-based access control

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| ASP.NET Core MVC | Web application framework |
| .NET 10 | Development platform |
| Entity Framework Core | Database integration |
| ASP.NET Core Identity | Authentication and authorization |
| MySQL | Relational database |
| HTML, CSS, JavaScript | User interface |
| Bootstrap | Responsive components |
| Visual Studio Code | Development environment |
| Laragon | Local database environment |
| HeidiSQL | Database administration |
| Git and GitHub | Version control |

## Installation Requirements

- .NET 10 SDK
- Visual Studio Code
- Laragon or a compatible MySQL server
- Git
- Web browser

## Installation and Setup

1. Clone the GitHub repository.
2. Open the project folder in Visual Studio Code.
3. Start MySQL using Laragon.
4. Create a database named `campus_event_request`.
5. Configure the database connection and administrator setup using local User Secrets.
6. Restore the project dependencies.
7. Apply the Entity Framework Core database migrations.
8. Run the application.

### Restore Dependencies

```powershell
dotnet restore
```

### Configure Development Environment

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

### Update the Database

```powershell
dotnet ef database update
```

### Run the Application

```powershell
dotnet run --no-launch-profile --urls http://localhost:5000
```

Open the following address in your web browser:

http://localhost:5000

## Database

The system uses MySQL and Entity Framework Core to manage user accounts, event requests, event categories, venues, supporting documents, request status histories, notifications, and system configurations.

## Security

The system uses ASP.NET Core Identity, password hashing, role-based authorization, server-side validation, and anti-forgery protection.

Private credentials and actual user records are not included in the repository.

## Project Information

**Institution:** Divine Word College of Calapan, Inc.

**Beneficiary:** Student Affairs Office

**Project Type:** Academic Capstone Project

## Disclaimer

This system was developed for academic purposes. Additional security, deployment, and acceptance testing are recommended before production use.