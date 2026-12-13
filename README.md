# Personal Expense Tracker (PET)

A Windows desktop application designed to help users manage their personal finances through income and expense tracking, savings goals, and financial record management.

Built using **Visual Basic .NET, .NET 8 Windows Forms, and Microsoft SQL Server**, the application provides user authentication, administrative account management, and a centralized interface for monitoring personal finances.

---

## Overview

Personal Expense Tracker (PET) is a desktop-based financial management application that allows users to record and organize their financial activities.

The application includes separate user and administrator functionality, with an account approval mechanism and database-backed financial records.


## Project Background

This project was developed as part of my **Second Year Bachelor of Computer Applications (BCA)** coursework at **Kristu Jayanti College (KJC)**. It was undertaken to apply software development concepts, database management, and object-oriented programming to a practical financial management application.


## Features

### User Management
- User registration and authentication.
- Password hashing using PBKDF2-SHA256.
- User profile management.
- Account approval mechanism.

### Income & Expense Management
- Add and manage income records.
- Record and manage daily expenses.
- Store transaction amounts and dates.
- Maintain individual financial records.

### Savings Goals
- Create personal savings goals.
- Define target amounts and target dates.
- Track accumulated savings.

### Shopping List
- Add items to a personal shopping list.
- Track purchased and pending items.

### Reports
- Access financial reports through the reports module.
- Review recorded financial information.

### Administrator Management
- Dedicated administrator interface.
- Review and approve registered accounts.
- Manage account approval status.

---

## Technology Stack

| Component | Technology |
|---|---|
| Programming Language | Visual Basic .NET |
| Framework | .NET 8 |
| GUI Framework | Windows Forms |
| Database | Microsoft SQL Server |
| Database Connectivity | ADO.NET |
| SQL Provider | Microsoft.Data.SqlClient |
| Authentication | PBKDF2-SHA256 Password Hashing |
| IDE | Visual Studio |

---

## Project Structure

```text
Personal-Expense-Tracker/
│
├── PET.sln
│
├── PET/
│   ├── PET.vbproj
│   │
│   ├── database/
│   │   ├── setup.sql
│   │   └── upgrade-password-storage.sql
│   │
│   ├── Resources/
│   ├── My Project/
│   │
│   ├── DatabaseConfiguration.vb
│   ├── PasswordHasher.vb
│   │
│   ├── Registration.vb
│   ├── Form1.vb
│   ├── Dasboard.vb
│   ├── income.vb
│   ├── expense.vb
│   ├── Savings_goal.vb
│   ├── tobuylist.vb
│   ├── reports.vb
│   ├── admin.vb
│   └── userprofile.vb
│
├── .gitignore
└── README.md
```

---

## Prerequisites

Before running the application, ensure you have:

- Windows operating system.
- .NET 8 SDK.
- Microsoft SQL Server Express or another SQL Server instance.
- SQL Server Management Studio (SSMS).
- Visual Studio or a compatible .NET development environment.
