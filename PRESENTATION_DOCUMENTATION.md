# e-Exams Management System - Technical Documentation

## 📋 System Overview

The e-Exams Management System is a web-based application built with **ASP.NET Core MVC** that allows educational institutions to manage exams, courses, students, teachers, grades, and attendance digitally.

---

## 🏗️ Architecture

### Technology Stack

| Component | Technology |
|-----------|------------|
| **Backend Framework** | ASP.NET Core 9.0 MVC |
| **Database** | Microsoft SQL Server (LocalDB) |
| **ORM** | Entity Framework Core 9.0 |
| **Authentication** | ASP.NET Core Identity |
| **Frontend** | Razor Views (HTML + C#), CSS |
| **File Storage** | Local filesystem (wwwroot/uploads) |

### MVC Pattern

```
┌─────────────────────────────────────────────────────────────┐
│                        USER REQUEST                          │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      CONTROLLER                              │
│  (AccountController, ExamsController, GradesController...)   │
│  - Receives HTTP requests                                    │
│  - Processes business logic                                  │
│  - Interacts with database via Entity Framework              │
│  - Returns View with data                                    │
└─────────────────────────────────────────────────────────────┘
                              │
              ┌───────────────┴───────────────┐
              ▼                               ▼
┌─────────────────────────┐     ┌─────────────────────────────┐
│        MODEL            │     │          VIEW               │
│  (Exam, Grade, Student) │     │  (*.cshtml Razor Pages)     │
│  - Data structure       │     │  - Displays data to user    │
│  - Validation rules     │     │  - HTML + C# syntax         │
└─────────────────────────┘     └─────────────────────────────┘
              │
              ▼
┌─────────────────────────────────────────────────────────────┐
│                    DATABASE (SQL Server)                     │
│  Tables: Students, Teachers, Courses, Exams, Grades, etc.   │
└─────────────────────────────────────────────────────────────┘
```

---

## 💾 Database

### Location
```
Server: (localdb)\MSSQLLocalDB
Database: EExamSystemDb
```

The database is stored locally on the machine at:
```
C:\Users\{username}\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB\
```

### Connection String (from appsettings.json)
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EExamSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### Database Tables

| Table | Description |
|-------|-------------|
| **AspNetUsers** | User accounts (Identity) |
| **AspNetRoles** | Roles (Admin, Teacher, Student) |
| **AspNetUserRoles** | User-Role mapping |
| **Departments** | Academic departments |
| **Teachers** | Teacher profiles (linked to Users) |
| **Students** | Student profiles (linked to Users) |
| **Courses** | Courses taught by teachers |
| **Enrollments** | Student-Course registrations |
| **Exams** | Exam definitions with PDF files |
| **Grades** | Student exam scores and submissions |
| **Attendances** | Course attendance records |
| **Announcements** | System announcements |

### Entity Relationships

```
Department
    │
    ├── Teachers (1:N)
    │       └── Courses (1:N)
    │               ├── Enrollments (1:N) ─── Students (N:1)
    │               ├── Exams (1:N)
    │               │       └── Grades (1:N) ─── Students (N:1)
    │               └── Attendances (1:N) ─── Students (N:1)
    │
    └── Students (1:N)
```

---

## 🔐 Authentication & Authorization

### User Roles

| Role | Permissions |
|------|-------------|
| **Admin** | Full system access, user management, approve teachers |
| **Teacher** | Create courses, exams, grade students, attendance |
| **Student** | View courses, take exams, view grades/attendance |

### Authentication Flow

1. User visits `/Account/Login`
2. Enters email and password
3. ASP.NET Identity validates credentials
4. If Teacher: Check `IsApproved` status
5. Session cookie is created
6. User is redirected to Home

### Teacher Approval System

```
Register as Teacher
        │
        ▼
IsApproved = false (cannot login)
        │
        ▼
Admin reviews in "Teacher Appeals"
        │
    ┌───┴───┐
    ▼       ▼
Approve   Reject
(can login) (account deleted)
```

---

## 📁 Project Structure

```
EExamSystem/
├── Controllers/           # Business logic
│   ├── AccountController.cs      (Login, Register, Logout)
│   ├── AdminController.cs        (User management)
│   ├── AnnouncementsController.cs
│   ├── AttendancesController.cs
│   ├── CoursesController.cs
│   ├── EnrollmentsController.cs
│   ├── ExamsController.cs
│   ├── GradesController.cs
│   ├── HomeController.cs
│   └── StudentExamsController.cs
│
├── Models/                # Data models
│   ├── Announcement.cs
│   ├── Attendance.cs
│   ├── Course.cs
│   ├── Department.cs
│   ├── Enrollment.cs
│   ├── Exam.cs
│   ├── Grade.cs
│   ├── Student.cs
│   └── Teacher.cs
│
├── Views/                 # UI templates
│   ├── Account/
│   ├── Admin/
│   ├── Announcements/
│   ├── Attendances/
│   ├── Courses/
│   ├── Enrollments/
│   ├── Exams/
│   ├── Grades/
│   ├── Home/
│   ├── Shared/
│   │   └── _Layout.cshtml  (Master page)
│   └── StudentExams/
│
├── ViewModels/            # Form models
│   ├── LoginViewModel.cs
│   └── RegisterViewModel.cs
│
├── Data/
│   ├── ApplicationDbContext.cs   (EF Core context)
│   └── SeedData.cs               (Initial data)
│
├── Migrations/            # Database migrations
│
├── wwwroot/               # Static files
│   ├── css/
│   └── uploads/
│       ├── exams/         (Teacher PDF uploads)
│       └── submissions/   (Student PDF uploads)
│
├── Program.cs             # Application entry point
└── appsettings.json       # Configuration
```

---

## 🔄 Key Workflows

### 1. Exam Workflow

```
TEACHER                          STUDENT
   │                                │
   │ Create Exam                    │
   │ + Upload PDF                   │
   │ + Set Deadline                 │
   ▼                                │
 [Exam in Database]                 │
   │                                │
   │◄─────── View Available Exams ──┤
   │                                │
   │                      Download Exam PDF
   │                                │
   │                      Complete & Upload Answer PDF
   │                                │
   │◄─────── Submission Stored ─────┤
   │         (before deadline)      │
   │                                │
   │ Download Student Answers       │
   │ Assign Grade                   │
   ▼                                │
 [Grade in Database]                │
   │                                │
   │────────► View Grade ───────────►
```

### 2. Attendance Workflow

```
TEACHER enters:
   Attended Classes: 40
   Total Classes: 50
          │
          ▼
   Percentage = 40/50 = 80%
          │
          ▼
   >= 80%? ─── YES ───► PASSED ✓
          │
          NO
          │
          ▼
        FAILED ✗
```

---

## 🗃️ File Storage

### Location
```
wwwroot/
├── uploads/
│   ├── exams/          # Exam PDF files
│   │   └── ExamName2412345678.pdf
│   └── submissions/    # Student submission files
│       └── sub_1_5_2412345678.pdf
```

### File Naming Convention
- **Exam files**: `{ExamName}{Timestamp}.pdf`
- **Submissions**: `sub_{StudentId}_{ExamId}_{Timestamp}.pdf`

---

## 🚀 Running the Application

### Prerequisites
1. .NET 9.0 SDK
2. SQL Server LocalDB (comes with Visual Studio)

### Commands
```bash
# Navigate to project folder
cd EExamSystem

# Apply database migrations
dotnet ef database update

# Run the application
dotnet run
```

### Access
- URL: `https://localhost:5001` or `http://localhost:5000`

### Default Accounts (from SeedData)
| Role | Email | Password |
|------|-------|----------|
| Admin | admin@exam.com | Admin123! |
| Teacher | teacher@exam.com | Teacher123! |
| Student | student@exam.com | Student123! |

---

## 📊 Features Summary

### For Admin
- ✅ Manage Students (Create, View, Delete)
- ✅ Manage Teachers (Create, View, Delete)
- ✅ Teacher Approval System
- ✅ Post Announcements
- ✅ View all Courses

### For Teachers
- ✅ Create Courses
- ✅ Create Exams with PDF upload and Deadline
- ✅ Grade Student Submissions
- ✅ Take Course Attendance (Percentage-based)
- ✅ Post Announcements
- ✅ View Enrolled Students

### For Students
- ✅ Enroll in Available Courses
- ✅ View My Courses
- ✅ View My Exams (with deadlines)
- ✅ Download Exam PDFs
- ✅ Upload Answer PDFs
- ✅ View My Grades
- ✅ View My Attendance Status
- ✅ View Announcements

---

## 🔧 Configuration Files

### appsettings.json
Contains database connection string and logging settings.

### Program.cs
Configures:
- Dependency Injection
- Entity Framework
- Identity Authentication
- Routing
- Middleware pipeline

---

## 📝 Notes

1. **Security**: All sensitive actions require authentication. Teacher registration requires admin approval.
2. **Database**: Uses Entity Framework Code-First approach with migrations.
3. **File Upload**: PDF files are stored on the server filesystem, not in the database.
4. **Session**: Uses cookie-based authentication with ASP.NET Core Identity.

---

*Document generated for e-Exams Management System presentation*
*Date: December 2025*
