# 👤 User Management System (ASP.NET Core MVC & EF Core)

A secure, full-stack user management web application built with **C#**, **ASP.NET Core MVC**, and **Entity Framework Core**. This application handles user onboarding, authentication, dashboard management, and persistent session state handling.

---

## ✨ Features

- **User Authentication:** Secure registration, login sequences, and manual session state controllers.
- **User Dashboard:** Customized dashboard views with dynamic user data rendering.
- **Database Persistence:** Integrated with Entity Framework Core for smooth data mapping and persistent user storage.
- **Responsive Interface:** Modern, user-friendly UI built with Razor Views and responsive styling.

---

## 🛠️ Tech Stack

- **Backend:** C#, ASP.NET Core MVC (.NET 8)
- **ORM / Data Access:** Entity Framework Core
- **Database:** PostgreSQL / SQL Server
- **Frontend:** HTML5, CSS3, Razor Views, Bootstrap / Tailwind CSS

---

## 🚀 Getting Started

Follow these instructions to get a local copy of the project up and running on your machine.

### Prerequisites

Ensure you have the following installed:

- [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later recommended)
- Database Server (e.g., [PostgreSQL](https://www.postgresql.org/) or [SQL Server](https://www.microsoft.com/sql-server))
- An IDE such as [Visual Studio Code](https://code.visualstudio.com/) or [Visual Studio](https://visualstudio.microsoft.com/)

---

### 📦 Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/PrazTech/UserManagementMVC.git
   cd UserManagementMVC
   ```
2. **Configure Database Connection**
- Open appsettings.json and update the connection string to match your database credentials:
  ```
  "ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=TaskTrackerDb;Username=postgres;Password=YOUR_PASSWORD_HERE"
  }
  ```
3. **Apply Database Migrations**
- Run the following command in your terminal to apply the EF Core migrations and set up the database schema:
```
dotnet ef database update
```
4. **Run the Application**
```
dotnet run
```
5. **Access the App**
- Open your browser and navigate to https://localhost:7xxx or http://localhost:5xxx (as displayed in your terminal output).