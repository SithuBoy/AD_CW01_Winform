# Hotel Reservation Management System

<p align="center">
  <img src="AD_CW01_WinForm/Logo.png"
       alt="Hotel Management System"
       width="50%">
</p>

A desktop-based Hotel Management System developed using **C# Windows Forms and .NET 10**. The application is designed to simplify hotel operations by providing a centralized platform for managing customers, rooms, reservations, payments, and administrative activities.

This project is developed as part of the **Advanced Development coursework** for the Bachelor of Engineering top-up degree.

## Overview

The system provides separate interfaces for administrators and customers. It follows a layered software architecture to maintain separation of responsibilities, improve maintainability, and support future development.

The application uses Entity Framework Core for database operations, FluentValidation for input validation, and MySQL for data persistence.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 10 | Application framework |
| Windows Forms | Desktop user interface |
| MaterialSkin3 | UI styling and components |
| MySQL | Relational database |
| Entity Framework Core | Object-relational mapping |
| FluentValidation | Input validation |
| PBKDF2 | Password hashing |
| Visual Studio 2026 | Development environment |

## Features

### Authentication
- Customer account registration.
- Administrator and customer login.
- Password hashing using PBKDF2.
- Username and NIC uniqueness validation.
- Customer contact number management.
- Role-based authentication.

### Dashboard and Navigation
- Separate administrator and customer dashboards.
- Collapsible sidebar navigation.
- Animated sidebar expansion and collapse.
- Tabbed workspace for opening multiple management features.
- Individual tab closing functionality.

### Administrator Features
- Room management.
- Customer management.
- Reservation management.
- Payment management.
- Reports and business information.
- Dashboard statistics.

### Customer Features
- Room searching and availability checking.
- Room reservations.
- Reservation status tracking.
- Booking history.
- Profile management.

*Note: Feature availability depends on the current development stage.*

## Architecture

The application follows a practical layered architecture inspired by Clean Architecture principles.

```text
AD_CW01_Winform/
│
├── Application/
│   ├── Abstractions/
│   │   ├── Persistence/
│   │   └── Security/
│   ├── Common/
│   └── Features/
│       ├── Authentication/
│       ├── Customers/
│       ├── Dashboard/
│       ├── Payments/
│       ├── Reports/
│       ├── Reservations/
│       └── Rooms/
│
├── Domain/
│   ├── Entities/
│   ├── Enums/
│   ├── Exceptions/
│   └── ValueObjects/
│
├── Infrastructure/
│   ├── Persistence/
│   │   ├── Configurations/
│   │   └── Migrations/
│   └── Security/
│
├── Presentation/
│   ├── Controls/
│   ├── Forms/
│   │   ├── Admin/
│   │   ├── Authentication/
│   │   └── Customer/
│   ├── Resources/
│   └── Services/
│
└── Tests/
    ├── Integration/
    └── Unit/
```

### Layer Responsibilities

**Domain Layer**
- Contains the core business entities and domain models.
- Defines the fundamental business structure.
- Does not depend on infrastructure or presentation components.

**Application Layer**
- Contains application use cases and business workflows.
- Defines abstractions for persistence and security.
- Handles application-level validation and authentication.

**Infrastructure Layer**
- Implements database access using Entity Framework Core.
- Contains entity configurations and persistence components.
- Implements password hashing and security-related services.

**Presentation Layer**
- Provides the Windows Forms user interface.
- Handles user interactions and navigation.
- Displays application data and validation results.

## Database

The system uses MySQL as its relational database management system.

The database includes the following main tables:

- `user_account`
- `administrator`
- `customer`
- `customer_contact`
- `room_types`
- `rooms`
- `reservations`
- `reservation_rooms`
- `reservation_payments`

The database uses relational constraints and foreign keys to maintain data integrity.

Entity Framework Core handles object-relational mapping, database queries, and data persistence.

## Security and Validation

Security and data validation are important parts of the application.

- Passwords are hashed using PBKDF2 with SHA-256.
- Individual password salts are generated using a cryptographically secure random number generator.
- Login credentials are verified against stored password hashes.
- FluentValidation is used to validate application input.
- Database constraints provide additional protection for unique and required values.
- Role-based authentication distinguishes administrators from customers.

## Getting Started

### Prerequisites

Before running the application, install:

1. Visual Studio 2026.
2. .NET 10 SDK.
3. MySQL Server.
4. MySQL Workbench (optional).

### Installation

**1. Clone the repository**

```bash
https://github.com/SithuBoy/AD_CW01_SmartStay.git
```

**2. Open the solution**

Open `AD_CW01_Winform.slnx` using Visual Studio.

**3. Configure the database**

Create a MySQL database named:

```sql
CREATE DATABASE smartstaydb;
```

Import the provided database creation script.

**4. Configure the connection string**

Open:

`Infrastructure/Persistence/DatabaseContextFactory.cs`

Update the connection string with your MySQL credentials.

**5. Restore NuGet packages**

```bash
dotnet restore
```

**6. Build and run**

```bash
dotnet build
dotnet run
```

Alternatively, run the project directly through Visual Studio.

## Development Status

| Component | Status |
|---|---|
| Project structure and architecture | Completed |
| Database configuration | Completed |
| Customer registration | Implemented and tested |
| Password hashing | Implemented |
| Customer authentication | Implemented and tested |
| Administrator authentication | Implemented and tested |
| Collapsible sidebar | Implemented |
| Tabbed workspace | Implemented |
| Tab closing functionality | Implemented |
| Room management | Planned |
| Customer management | Planned |
| Reservation management | Planned |
| Payment management | Planned |
| Reporting | Planned |

## Future Improvements

- Complete all hotel management modules.
- Improve dashboard visualizations and reporting.
- Expand automated unit and integration testing.
- Improve application-wide error handling.
- Enhance usability and responsiveness.

## Author

**Sithum Sanjaya**

Software Development | .NET | C# | Database Development

## License

This project was developed for educational and academic purposes.

Unless otherwise specified, all rights are reserved by the author.
