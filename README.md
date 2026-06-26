# Havells Portal

A role-based academic management portal developed using ASP.NET Core MVC and SQL Server, designed to streamline student, faculty, and administrative operations through a centralized and secure system.

---

## Features

### Authentication & Authorization
- Secure login system
- Cookie-based authentication
- Role-Based Access Control (RBAC)
- Centralized user management

### Admin Module
- Create and manage students
- Create and manage faculty
- Assign subjects
- Map faculty, students, and subjects
- Manage attendance records
- View detailed user profiles

### Faculty Module
- View assigned subjects
- Manage student attendance
- View schedules
- Access faculty profile

### Student Module
- View attendance records
- Subject-wise attendance tracking
- View schedules
- Access student profile

---

## Tech Stack

| Technology | Purpose |
|------------|---------|
| ASP.NET Core MVC (.NET 8) | Backend Framework |
| Entity Framework Core | ORM |
| SQL Server | Database |
| Docker | Database Containerization |
| Razor Views | Frontend Rendering |
| Bootstrap | UI Components |
| Cookie Authentication | Security |
| Git & GitHub | Version Control |

---

## Project Structure

```bash
havells_portal/
│
├── Controllers/
├── Models/
├── Views/
├── Data/
├── Migrations/
├── wwwroot/
├── Scripts/
├── Properties/
├── Program.cs
├── appsettings.json
├── start.sh
└── README.md
```

---

## Database Configuration

The application uses SQL Server running inside a Docker container.

### Start SQL Server Container

```bash
docker start sqlserver
```

Or

```bash
docker run \
-e "ACCEPT_EULA=Y" \
-e "SA_PASSWORD=YourPassword@123" \
-p 1433:1433 \
--name sqlserver \
-d mcr.microsoft.com/mssql/server:2022-latest
```

---

## Clone Repository

```bash
git clone <repository-url>

cd havells_portal
```

---

## Install Dependencies

```bash
dotnet restore
```

---

## Apply Migrations

```bash
dotnet ef database update
```

---

## Run Application

Using .NET CLI:

```bash
dotnet run
```

Or

```bash
./start.sh
```

---

## Default Roles

The system supports three user roles:

- Admin
- Faculty
- Student

Access permissions are restricted according to assigned roles.

---

## Attendance Management

Faculty members can:

- Mark attendance
- Update attendance records
- Manage subject-wise attendance

Students can:

- View attendance records
- Monitor subject-wise attendance status

---

## Subject Management

Administrators can:

- Create subjects
- Assign faculty
- Map students to subjects
- Maintain faculty-student-subject relationships

---

## Authentication Flow

```text
User Login
     │
     ▼
Cookie Authentication
     │
     ▼
Role Validation
     │
     ├── Admin Dashboard
     ├── Faculty Dashboard
     └── Student Dashboard
```

---

## Future Enhancements

- Notifications
- Leave Management
- Timetable Generation
- Examination Module
- Assignment Submission
- Analytics Dashboard
- Email Integration

---

## Contributors

**Divyanshu Mishra**

ASP.NET Core MVC Intern

Havells India Ltd.

---

## License

This project is intended for educational and internship purposes.
