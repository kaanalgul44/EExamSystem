# 🎓 e-Exams Management System

A comprehensive web-based examination management system built with ASP.NET Core MVC.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?style=flat&logo=microsoftsqlserver)
![License](https://img.shields.io/badge/License-MIT-green.svg)

## 📋 Overview

The e-Exams Management System is designed to digitally manage educational processes including:
- Student and Teacher management
- Course creation and enrollment
- Exam creation with PDF uploads and deadlines
- Online exam submission
- Grade management
- Attendance tracking (percentage-based)
- Announcement system

## 🖼️ Features

### 👨‍💼 Admin Features
- Manage Students (Create, View, Delete)
- Manage Teachers (Create, View, Delete)
- Teacher Approval System
- Post Announcements
- View all Courses

### 👨‍🏫 Teacher Features
- Create and manage Courses
- Create Exams with PDF upload and deadline
- Grade student submissions
- Track course attendance (percentage-based, ≥80% to pass)
- Post Announcements
- View enrolled students

### 👨‍🎓 Student Features
- Enroll in available courses
- View upcoming exams with deadlines
- Download exam PDFs
- Upload answer PDFs
- View grades
- View attendance status
- View announcements

## 🛠️ Technology Stack

| Component | Technology |
|-----------|------------|
| Backend | ASP.NET Core 9.0 MVC |
| Database | SQL Server (LocalDB) |
| ORM | Entity Framework Core 9.0 |
| Authentication | ASP.NET Core Identity |
| Frontend | Razor Views, CSS |

## 📁 Project Structure

```
EExamSystem/
├── Controllers/        # Business logic (MVC Controllers)
├── Models/            # Data models (Entity classes)
├── Views/             # Razor views (UI templates)
├── ViewModels/        # Form models
├── Data/              # DbContext and Seed data
├── Migrations/        # EF Core migrations
├── wwwroot/           # Static files (CSS, uploads)
└── Program.cs         # Application entry point
```

## 🚀 Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (included with Visual Studio)

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/YOUR_USERNAME/EExamSystem.git
cd EExamSystem
```

2. **Restore dependencies**
```bash
dotnet restore
```

3. **Apply database migrations**
```bash
dotnet ef database update
```

4. **Run the application**
```bash
dotnet run
```

5. **Open in browser**
```
https://localhost:5001
```

## 👤 Default Accounts

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@exam.com | Admin123! |
| Teacher | teacher@exam.com | Teacher123! |
| Student | student@exam.com | Student123! |

## 📊 Database Schema

```
Department ──┬── Teachers ──── Courses ──┬── Exams ──── Grades
             │                           │
             └── Students ───────────────┼── Enrollments
                                         │
                                         └── Attendances
```

## 🔐 Security Features

- Role-based authorization (Admin, Teacher, Student)
- Teacher registration requires admin approval
- Password hashing with ASP.NET Core Identity
- CSRF protection on all forms

## 📝 Key Workflows

### Exam Workflow
1. Teacher creates exam with PDF and deadline
2. Student downloads exam PDF
3. Student uploads answer PDF (before deadline)
4. Teacher grades submission
5. Student views grade

### Attendance Workflow
1. Teacher enters attended/total classes
2. System calculates percentage
3. ≥80% = Passed, <80% = Failed

## 🤝 Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 📧 Contact

Your Name - your.email@example.com

Project Link: [https://github.com/YOUR_USERNAME/EExamSystem](https://github.com/YOUR_USERNAME/EExamSystem)

---
⭐ Star this repository if you find it helpful!
"# EExamSystem" 
