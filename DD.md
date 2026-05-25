
# Design Document

## Role-Based Authentication Portal

---

# 1. High-Level Design (HLD)

## Architecture Overview

```text id="uxsx4v"
Client Browser
      ↓
ASP.NET Core MVC Application
      ↓
Controllers
      ↓
Entity Framework Core
      ↓
SQL Server Database
```

---

# 2. Module Design

---

# 2.1 Authentication Module

## Components

* Login View
* Register View
* AccountController

## Functionalities

* User registration
* Login authentication
* Session creation
* Logout handling

---

# 2.2 Authorization Module

## Components

* Role validation middleware
* Dashboard controllers

## Functionalities

* Restrict unauthorized access
* Redirect users based on role

---

# 2.3 Dashboard Module

## Admin Dashboard

Accessible only to Admin users.

## User Dashboard

Accessible only to User role.

---

# 3. Database Design

## Entity Structure

```text id="gpr92k"
User
 ├── Id
 ├── FullName
 ├── Username
 ├── Password
 └── Role
```

---

# 4. Folder Structure

```text id="r4u8op"
RoleBasedPortal/
│
├── Controllers/
│   ├── AccountController.cs
│   ├── AdminController.cs
│   └── UserController.cs
│
├── Models/
│   └── User.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Views/
│   ├── Account/
│   ├── Admin/
│   └── User/
│
├── wwwroot/
│
├── appsettings.json
└── Program.cs
```

---

# 5. Security Design

## Authentication

* Cookie/session-based authentication

## Authorization

* Role-based route protection

## Validation

* ASP.NET Model Validation

---

# 6. UI Design

## Frontend Framework

* Bootstrap 5

## Design Features

* Responsive navbar
* Login/Register cards
* Dashboard layouts

---

# 7. Deployment Design

## Environment

* Debian Linux
* Docker SQL Server
* VS Code

## Runtime

* ASP.NET Core Kestrel Server

---

# 8. Testing Strategy

## Functional Testing

* Login validation
* Registration validation
* Role access testing

## Security Testing

* Unauthorized access prevention
* Session validation

---

# 9. Conclusion

The proposed system provides a secure and scalable role-based authentication platform using ASP.NET Core MVC and SQL Server. The architecture is modular, maintainable, and extendable for future enterprise features.
