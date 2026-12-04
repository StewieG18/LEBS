# LEBS – Laboratory Equipment Borrowing System

## 📌 Project Overview

The **Laboratory Equipment Borrowing System (LEBS)** is a desktop-based application designed to manage laboratory equipment borrowing and returning activities. It helps laboratory administrators and staff organize equipment records, monitor borrowing transactions, manage student and staff information, and generate reports.

The system aims to make laboratory equipment management more organized, efficient, and convenient.

## 🎯 Objectives

- Manage student and staff records.
- Maintain an organized inventory of laboratory equipment.
- Record equipment borrowing transactions.
- Monitor equipment returns and conditions.
- Track borrowed, returned, and overdue equipment.
- Generate reports and view system statistics.
- Provide centralized settings for system management.

## ✨ Features

### 1. Dashboard
- Displays an overview of laboratory activities.
- Shows important system statistics.

### 2. Student Management
- Add, view, update, and delete student records.
- Maintain student information.

### 3. Staff Management
- Add, view, update, and delete staff records.
- Manage staff information.

### 4. Equipment Management
- Register laboratory equipment.
- Update equipment information.
- Monitor total and available quantities.
- Track equipment conditions.

### 5. Borrow Equipment
- Record equipment borrowing transactions.
- Assign equipment to students.
- Set borrowing and expected return dates.

### 6. Return Equipment
- Record returned equipment.
- Monitor returned equipment conditions.
- Update equipment availability.

### 7. Reports and Analytics
- View borrowing and return records.
- Monitor overdue equipment.
- View equipment inventory reports.
- Display important system statistics.

### 8. Settings
- Manage account information.
- Configure system information.
- Set borrowing rules.
- Manage notification preferences.
- Access database backup and restore options.

## 🛠️ Technologies Used

- **Programming Language:** C#
- **Framework:** .NET Framework 4.7.2 (Windows Forms)
- **Database:** Microsoft SQL Server (local instance, managed with SQL Server Management Studio)
- **Data Access:** `System.Data.SqlClient`
- **IDE:** Microsoft Visual Studio 2022
- **Platform:** Windows Desktop Application

## 💻 System Requirements

- Windows operating system
- Microsoft Visual Studio 2022 (with the .NET desktop development workload)
- .NET Framework 4.7.2 targeting pack
- A locally installed Microsoft SQL Server instance (Express, Developer, or Standard)
- SQL Server Management Studio (SSMS) – optional but recommended for managing the database
- The SQL Server service (`MSSQLSERVER` or `SQLEXPRESS`) must be running

## 🚀 Installation and Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/StewieG18/LEBS.git
   ```

2. Open the downloaded project folder.

3. Locate and open the Visual Studio solution file (`.sln`).

4. Confirm the SQL Server connection string in `App.config`.

   The default configuration targets the default local SQL Server instance with
   Windows authentication:

   ```xml
   <connectionStrings>
       <add name="LEBS"
            connectionString="Data Source=.;Initial Catalog=LEBS;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;MultipleActiveResultSets=True;Application Name=LEBS;"
            providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

   Change `Data Source` if your instance has a different name:

   | SQL Server instance        | `Data Source` value        |
   | -------------------------- | -------------------------- |
   | Default instance           | `.` or `(local)`           |
   | SQL Server Express         | `.\SQLEXPRESS`             |
   | LocalDB (developer only)   | `(localdb)\MSSQLLocalDB`   |

   If you use a SQL Server login instead of Windows authentication, replace
   `Integrated Security=True` with `User ID=your_user;Password=your_password;`.

5. Build the solution by selecting **Build → Build Solution**.

6. Run the application using **Start** or press `F5`.

   On first launch the application automatically creates the `LEBS` database,
   its tables, constraints, indexes, default settings, and the existing seed
   records. No manual database setup is required.

### Optional: create the database with SSMS

The same schema is available as a standalone script. If you prefer to create
the database yourself:

1. Open **SQL Server Management Studio** and connect to your local instance.
2. Open `Database\LEBS_SQLServer.sql`.
3. Click **Execute**.

The script is idempotent, so it is safe to run multiple times. It creates the
database when missing and only inserts seed data into empty tables.

## 🗄️ Database

The application uses a local Microsoft SQL Server database named `LEBS`.

| Table            | Purpose                                             |
| ---------------- | --------------------------------------------------- |
| `Users`          | Login accounts and roles (`Admin`, `Staff`)         |
| `Students`       | Student records                                     |
| `Staff`          | Staff records                                       |
| `Equipment`      | Equipment inventory and available quantities        |
| `BorrowRecords`  | Borrowing transactions                              |
| `ReturnRecords`  | Returned quantities and equipment condition         |
| `SystemSettings` | Configurable system, borrowing, and notification options |

Relationships and safeguards preserved from the original schema:

- Unique student numbers, staff numbers, equipment codes, and usernames.
- Foreign keys protecting students, staff, and equipment that are referenced
  by borrowing or return records.
- Check constraints for quantities, statuses, and equipment conditions.
- Indexes on borrowing/return lookup columns.

> **Note:** `Database\LEBS.db` and `Database\LEBS.sqbpro` are the legacy SQLite
> files. They are no longer referenced by the project and are kept only as a
> historical copy of the original data. Do not use them with the application.

## 💾 Backup and Restore

The Settings form now uses native SQL Server backup files:

- **Backup** writes a `.bak` file using `BACKUP DATABASE`.
- **Restore** validates the selected `.bak`, restores over the current `LEBS`
  database, and restarts the application.

The selected backup folder must be accessible to the SQL Server service
account. Saving to a folder denied to that account produces a clear error
message.

## 📂 Project Structure

```text
LEBS/
│
├── LoginApp/
│   ├── Form1.cs                  # Login Form
│   ├── Form2.cs                  # Dashboard
│   ├── Form3.cs                  # Students
│   ├── Form4.cs                  # Staff
│   ├── Form5.cs                  # Equipment
│   ├── Form6.cs                  # Borrow / Return Equipment
│   ├── Form8.cs                  # Reports and Analytics
│   ├── Form9.cs                  # Settings / Backup / Restore
│   ├── Form10.cs                 # User Account Management
│   ├── DatabaseHelper.cs         # SQL Server connection and setup
│   ├── PasswordHelper.cs         # PBKDF2 password hashing
│   └── Database/
│       └── LEBS_SQLServer.sql    # SQL Server schema + seed data
│
├── README.md
└── LEBS.sln
```

*Note: The actual folder structure may vary depending on the Visual Studio project configuration.*

## 👥 Intended Users

- Laboratory Administrators
- Laboratory Staff
- Authorized Personnel

## 📌 Project Status

**Development in Progress**

LEBS is currently being developed. Features and functionalities may be improved or updated as development continues.

## 📄 License

This project is developed for educational and academic purposes.

---

**LEBS – Laboratory Equipment Borrowing System**  
*Making Laboratory Equipment Management Easier and More Organized.*
