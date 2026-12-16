# Campus Event Request

**A Web-Based Event Request Submission and Tracking System for the Student Affairs Office of Divine Word College of Calapan, Inc.**

![C#](https://img.shields.io/badge/C%23-239120?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=flat-square)
![MySQL](https://img.shields.io/badge/MySQL-Database-4479A1?style=flat-square)
![Project](https://img.shields.io/badge/Project-OOP2-556B2F?style=flat-square)

## Project Overview

Campus Event Request is a web-based system developed for the Student Affairs Office (SAO) of Divine Word College of Calapan, Inc. It aims to improve the submission, processing, evaluation, and monitoring of campus event applications through a centralized digital platform.

The system allows students and organization representatives to submit event requests, upload supporting documents, manage pending applications, and track their application statuses. SAO personnel can evaluate submitted requests, validate venue and schedule requirements, approve or reject applications, and provide remarks or feedback.

Administrators manage user accounts, assigned roles, event categories, venues, reports, and system configurations.

## Project Objectives

- Simplify the submission and management of campus event requests.
- Reduce reliance on manual and paper-based application procedures.
- Validate required event information and supporting documents.
- Provide an organized event request evaluation and approval process.
- Support venue capacity, availability, and schedule validation.
- Enable applicants to monitor request statuses and receive feedback.
- Provide centralized records, dashboard visualizations, and report generation.
- Implement user authentication and role-based access control.

## System Users and Features

### Administrator

Responsible for managing system records, user accounts, and administrative configurations.

- Dashboard statistics and request status visualization
- Event request monitoring
- Event request search and filtering
- User account management
- User role assignment
- Event category management
- Event category activation and deactivation
- Venue management
- Venue capacity and availability configuration
- Report generation by request status and date range
- CSV report export and printing
- Institutional information management
- Event request submission controls
- Submission notice configuration
- Account profile management
- Account password management

### Student Affairs Office (SAO) Personnel

Responsible for evaluating campus event applications and communicating application decisions.

- Dashboard statistics and pending request monitoring
- Event request search and filtering
- Applicant and event information review
- Supporting PDF document download and review
- Venue and schedule validation
- Event request approval and rejection
- Approval remarks and rejection feedback
- Request status history
- Notification management
- Notification filtering and read status management
- Report generation
- CSV report export and printing

### Student / Organization Representative

Responsible for submitting and monitoring campus event applications.

- Personal dashboard and application statistics
- Campus event request submission
- Organization and contact information submission
- Event category and venue selection
- Proposed event schedule and attendee information
- Supporting PDF document upload
- View submitted event requests
- Edit and delete owned pending requests
- Application status tracking
- View approved and rejected applications
- View SAO remarks and feedback
- Notification management
- Notification filtering and read status management

## Core System Functionalities

| Functionality | Description |
|---|---|
| CRUD Operations | Create, read, update, and delete eligible system records. |
| Authentication | Provides account-based system access using registered credentials. |
| Role-Based Access Control | Restricts system functionalities according to assigned user roles. |
| Dashboard Visualization | Displays request statistics, status distributions, and recent applications. |
| Event Request Management | Supports submission, monitoring, and evaluation of campus event applications. |
| Supporting Documents | Supports PDF document uploads, downloads, and review. |
| Request Validation | Checks required application information and supporting documents. |
| Venue and Schedule Validation | Supports the evaluation of venue availability, capacity, and event schedules. |
| Approval Workflow | Allows SAO personnel to approve or reject pending applications. |
| Status History | Maintains records of application status changes and corresponding remarks. |
| Notifications | Provides updates regarding new submissions and application decisions. |
| Report Generation | Generates filtered reports with CSV export and printing options. |
| System Configuration | Manages institutional information and event submission settings. |

## Event Request Workflow

1. The student or organization representative signs in.
2. The applicant completes the event request form and uploads the required supporting documents.
3. The system validates the submitted information.
4. A valid event request is recorded with a **Pending** status.
5. SAO personnel receive a notification regarding the new application.
6. SAO personnel review the event information, supporting documents, venue, and proposed schedule.
7. The request is approved or rejected with corresponding remarks.
8. The system updates the application status and records its status history.
9. The applicant receives a notification and can view the application decision.

### Request Statuses

| Status | Description |
|---|---|
| Pending | The application has been submitted and is awaiting SAO evaluation. |
| Approved | The application has been evaluated and approved by SAO personnel. |
| Rejected | The application has been rejected with corresponding remarks. |

Students can only edit or delete their own requests while the application status remains Pending.

## System Architecture

The system follows the Model-View-Controller (MVC) architectural pattern using ASP.NET Core MVC.

### Presentation Layer

- Web browser
- HTML5
- CSS3
- JavaScript
- Bootstrap

### Application Layer

- C#
- ASP.NET Core MVC
- .NET 10
- Models, Views, and Controllers
- ASP.NET Core Identity
- Authentication and role-based authorization

### Data Access Layer

- Entity Framework Core
- Database queries and data operations
- Entity relationships
- Database migrations

### Database Layer

- MySQL relational database
- User accounts and roles
- Event request records
- Event categories and venues
- Supporting document records
- Request status histories
- Notifications
- System settings

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| ASP.NET Core MVC | Web application framework |
| .NET 10 | Application development platform |
| Entity Framework Core | Object-relational mapping and database integration |
| ASP.NET Core Identity | Authentication and authorization |
| MySQL | Relational database management |
| HTML5 | Web page structure |
| CSS3 | User interface styling |
| JavaScript | Client-side functionality |
| Bootstrap | Responsive user interface components |
| Visual Studio Code | Development environment |
| Laragon | Local database environment |
| HeidiSQL | Database administration |
| Git | Source code version control |
| GitHub | Repository hosting and source code management |

## Database Design

The system uses MySQL and Entity Framework Core to maintain centralized application records.

The ten major database entities documented in the system are:

| Entity | Description |
|---|---|
| AspNetUsers | Stores registered user account information. |
| AspNetRoles | Stores available system roles. |
| AspNetUserRoles | Associates user accounts with their assigned roles. |
| EventCategories | Stores available event classifications. |
| Venues | Stores venue information, capacity, and availability. |
| EventRequests | Stores submitted campus event applications. |
| SupportingDocuments | Stores supporting document records associated with applications. |
| RequestStatusHistories | Records application status changes, responsible users, and remarks. |
| Notifications | Stores notifications related to submissions and application updates. |
| SystemSettings | Stores institutional information and system configurations. |

## Installation Requirements

Ensure that the following software is installed before running the application:

- .NET 10 SDK
- Visual Studio Code or a compatible IDE
- MySQL Server or Laragon
- Entity Framework Core CLI
- Git
- Modern web browser

## Installation and Setup

### 1. Clone the Repository

```powershell
git clone https://github.com/keithheartm/CampusEventRequest.git
cd CampusEventRequest
```

Navigate to the directory containing the `CampusEventRequest.csproj` file before executing the following .NET commands.

### 2. Start the Database Server

Open Laragon and start MySQL.

Create a local MySQL database named `campus_event_request`.

### 3. Configure the Application

Configure the database connection using local development settings or ASP.NET Core User Secrets.

Initialize User Secrets if the project does not already have a User Secrets configuration.

```powershell
dotnet user-secrets init
```

Use the connection string configuration name defined in the application.

Configure the initial Administrator account according to the project's account initialization mechanism.

Do not commit actual database credentials, administrator passwords, or other sensitive information to the repository.

### 4. Restore Project Dependencies

```powershell
dotnet restore
```

### 5. Configure the Development Environment

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

### 6. Apply Database Migrations

Ensure that a compatible Entity Framework Core CLI version is installed.

```powershell
dotnet ef database update
```

### 7. Build the Application

```powershell
dotnet build
```

### 8. Run the Application

```powershell
dotnet run --no-launch-profile --urls http://localhost:5000
```

Open the application in your web browser:

http://localhost:5000

## Security and Access Control

The system incorporates authentication and access control mechanisms to protect application records and restrict unauthorized access.

- ASP.NET Core Identity authentication
- Password hashing
- Role-based authorization
- Server-side input validation
- Anti-forgery protection
- Restricted administrative functionalities
- Ownership-based access to student event requests
- Status-based restrictions on request modification
- Local configuration of sensitive credentials

Actual account credentials, confidential supporting documents, and private user records should not be committed to the public repository.

## Project Documentation

The accompanying project documentation contains the following sections:

- Abstract
- System Overview
- Statement of Problem
- Project Objectives
- System Features
- System Architecture Diagram
- System Activity Diagrams
- Entity-Relationship Diagram
- Administrator User Manual
- SAO Personnel User Manual
- Student / Organization Representative User Manual
- Project Repository and Demonstration References

## Project Information

| Information | Details |
|---|---|
| Project Name | Campus Event Request |
| Project Type | Individual Academic System Development Project |
| Institution | Divine Word College of Calapan, Inc. |
| Department | School of Information and Technology |
| Beneficiary | Student Affairs Office |
| Course | ITD103L – Object-Oriented Programming 2 |
| Academic Year | 2026–2027 |
| Completion | December 2026 |
| Subject Instructor | Wency N. Jorda |

## Developer

**Keith Heart L. Magallanes**

Bachelor of Science in Information Technology

School of Information and Technology

Divine Word College of Calapan, Inc.

GitHub: [@keithheartm](https://github.com/keithheartm)

## Disclaimer

This system was developed in partial fulfillment of the academic requirements for ITD103L – Object-Oriented Programming 2.

The project is intended for academic demonstration and evaluation. Additional security assessment, deployment configuration, and institutional acceptance testing are recommended before production implementation.

---

**Campus Event Request | Campus events, made simpler.**

Developed by Keith Heart L. Magallanes | December 2026
