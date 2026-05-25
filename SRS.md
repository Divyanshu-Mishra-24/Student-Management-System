# Software Requirements Specification (SRS)

## Role-Based Authentication Portal

---

# 1. Introduction

## 1.1 Purpose

The purpose of this project is to develop a secure web-based authentication portal using **ASP.NET Core MVC**, **C#**, and **Microsoft SQL Server**. The application will implement role-based authentication and authorization mechanisms for two types of users:

* Admin
* User

The system will allow users to register, log in, and access dashboards based on their assigned roles.

---

# 1.2 Scope

The project focuses only on:

* User Registration
* User Login
* Role-Based Access Control (RBAC)
* Session Management
* Authentication & Authorization

The system will initially contain:

1. Admin Module
2. User Module

No academic management or student detail functionality is included in the initial phase.

---

# 1.3 Technologies Used

| Component            | Technology                        |
| -------------------- | --------------------------------- |
| Frontend             | HTML, CSS, Bootstrap, Razor Views |
| Backend              | ASP.NET Core MVC                  |
| Programming Language | C#                                |
| Database             | Microsoft SQL Server              |
| ORM                  | Entity Framework Core             |
| IDE                  | Visual Studio Code                |
| OS                   | Debian Linux                      |
| Database Hosting     | Docker SQL Server                 |

---

# 2. Overall Description

## 2.1 Product Perspective

The portal is a standalone web application developed using the MVC architecture pattern.

The application consists of:

* Presentation Layer
* Business Logic Layer
* Data Access Layer

---

## 2.2 User Roles

### Admin

Admin users can:

* Login securely
* Access Admin Dashboard
* Manage role-based functionality in future phases

### User

Users can:

* Register
* Login
* Access User Dashboard

---

# 3. Functional Requirements

---

# 3.1 Registration Module

## Description

Allows new users to create accounts.

## Input Fields

* Full Name
* Username
* Password
* Confirm Password
* Role (Admin/User)

## Functionalities

* Store user data securely
* Validate required fields
* Ensure unique usernames

---

# 3.2 Login Module

## Description

Allows registered users to authenticate into the portal.

## Functionalities

* Username/password validation
* Session creation
* Redirect based on user role

---

# 3.3 Role-Based Access Control

## Description

Controls access to resources based on assigned user roles.

## Rules

### Admin

Can access:

* Admin Dashboard

### User

Can access:

* User Dashboard

### Unauthorized Access

Users cannot access dashboards of other roles.

Example:

* User cannot access Admin routes
* Admin-only pages protected using authorization

---

# 3.4 Session Management

## Description

Maintains user authentication state during application usage.

## Functionalities

* Store logged-in user information
* Logout support
* Session expiration handling

---

# 4. Non-Functional Requirements

## 4.1 Security

* Password validation
* Role-based authorization
* Protected routes
* Session handling

---

## 4.2 Performance

* Authentication response within 2–3 seconds

---

## 4.3 Usability

* Simple and responsive UI
* Easy navigation

---

## 4.4 Scalability

Future modules may include:

* Student management
* Attendance system
* Academic dashboards
* Profile management

---

# 5. Database Design

---

# 5.1 tblUser

| Field    | Type    | Constraint  |
| -------- | ------- | ----------- |
| Id       | int     | Primary Key |
| FullName | varchar | Not Null    |
| Username | varchar | Unique      |
| Password | varchar | Not Null    |
| Role     | varchar | Admin/User  |

---

# 6. System Architecture

## Architecture Pattern

MVC (Model View Controller)

---

# 7. User Interface Requirements

---

## 7.1 Home Page

Features:

* Welcome section
* Login button
* Register button

---

## 7.2 Login Page

Fields:

* Username
* Password

---

## 7.3 Register Page

Fields:

* Full Name
* Username
* Password
* Confirm Password
* Role

---

## 7.4 Admin Dashboard

Features:

* Admin welcome message
* Navigation menu
* Logged-in username display

---

## 7.5 User Dashboard

Features:

* User welcome message
* Navigation menu
* Logged-in username display

---

# 8. Future Enhancements

* JWT Authentication
* Password encryption/hashing
* Email verification
* Forgot password
* Multi-role support
* Profile management

---

# 9. Conclusion

The Role-Based Authentication Portal provides a secure authentication and authorization system using ASP.NET Core MVC and SQL Server. The system establishes the foundational architecture for scalable enterprise-level web applications with role-based access control.

---
