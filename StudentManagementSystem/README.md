# Student Management System

A Windows desktop application (WinForms) for registrar-office staff and administrators to manage student records and system user accounts, backed by a MySQL database.

> **Scope of this document:** Everything here describes the system **as it currently exists** in this source tree — implemented features, partially implemented features, and placeholders are clearly distinguished. Nothing planned-but-unbuilt is presented as working.

---

## Project Overview

The Student Management System is a desktop-only application built in C# on the Windows Forms (WinForms) stack. Its purpose is to digitize the day-to-day work of a school registrar:

- **Registrar staff** log in, register new students, browse the student list, and remove student records.
- **Administrators** additionally manage system accounts (create Admin / Registrar / other accounts and review them in a user list).

The application follows a layered design: UI forms and controls (`Forms/`, `Control/`), a domain model with validation (`Model/`), and data-access repositories (`UserRepository.cs`, `Database/StudentRepository.cs`) that talk directly to MySQL using parameterized SQL. Passwords are never stored in plain text — all hashing and verification is done with BCrypt.

There is **no web layer, no REST/HTTP API, and no separate backend service**. The WinForms client connects directly to MySQL using the credentials in its config file.

---

## System Features

| Feature | Status | Where |
|---|---|---|
| Login with BCrypt password verification and role resolution | ✅ Fully implemented | `Forms/LoginForm.cs`, `Model/User.cs`, `UserRepository.cs` |
| Forgot password → username lookup | ✅ Fully implemented | `Forms/ForgotPasswordForm.cs` |
| Reset password with policy enforcement (8+ chars, upper, lower, digit) | ✅ Fully implemented | `Forms/ResetPasswordForm.cs`, `UserRepository.UpdatePassword()` |
| Main dashboard with sidebar navigation (Home, New Student, Student, Courses, Enrollments, User Management, Log Out) | ✅ Fully implemented | `Forms/MainForm.cs` |
| New student registration (masked Student ID, validation, duplicate checks) | ✅ Fully implemented | `Control/NewStudentControl.cs`, `Model/Student.cs`, `Database/StudentRepository.cs` |
| `registeredBy` audit column auto-filled from the logged-in user via a MySQL trigger | ✅ Fully implemented | `Database/Script.sql`, `Database/StudentRepository.Insert()` |
| View all student records in a grid | ✅ Fully implemented | `Control/StudentControl.cs`, `StudentRepository.GetAllStudents()` |
| Delete a student record (with FK-restriction handling) | ✅ Fully implemented | `Control/StudentControl.DeleteSelectedStudent()` |
| Admin: create user accounts (Admin / Registrar / other) with auto-generated codes | ✅ Fully implemented | `Control/AdministratorControl.cs`, `UserRepository.CreateUser()` |
| Admin: list all users in a grid | ✅ Fully implemented | `UserRepository.GetAllUsers()` |
| Role-gated access to User Management | ✅ Fully implemented | `MainForm.ApplyRolePermissions()`, `MainForm.userBtn_Click()` |
| Student **Edit** (button exists but is not wired to any handler) | 🟡 Partially implemented | `Control/StudentControl.Designer.cs` — `button1` ("Edit") has no `Click` handler; update logic exists in `StudentRepository.Update()` and `Student.Save()` (upsert) but no UI path invokes it |
| `Administrator.DeleteAccount()` | 🟡 Partially implemented | Method exists but contains a `TODO` and never touches the database; also not wired to any button |
| `RegistrarStaff.UpdateStudent()` | 🟡 Partially implemented | Has a `TODO` comment but delegates to `Student.Save()`; never called from the UI |
| **Courses** module (grid + "+ Add Course" / "Edit" / "Save" buttons) | ⛔ Placeholder — UI only, no event handlers, no DB table | `Control/Course Control.cs`, `Course Control.Designer.cs` |
| **Enrollments** module (grid + "Enroll Student" / "Remove" buttons) | ⛔ Placeholder — UI only, no event handlers, no DB table | `Control/EnrollmentsControl.cs`, `EnrollmentsControl.Designer.cs` |
| Course / enrollment persistence, search/filter of students, audit trail UI, user deletion UI | ⛔ Not implemented | Not present in the codebase |

---

## Technology Stack

| Layer | Technology |
|---|---|
| Language | C# (nullable reference types enabled) |
| UI framework | Windows Forms (WinForms), .NET 6 or later (`ApplicationConfiguration.Initialize()` in `Program.cs` requires .NET 6+) |
| Database | MySQL (database name: `studentmanagementsystem`) |
| Data access | `MySqlConnector` (ADO.NET driver), raw parameterized SQL |
| Password hashing | `BCrypt.Net-Next` (`BCrypt.Net.BCrypt.HashPassword` / `Verify`) |
| Configuration | `System.Configuration` / `App.config` → `Secrets.config` |
| Fonts | "Century Gothic" is hard-referenced by the UI designers |
| IDE (expected) | Visual Studio 2022 / `dotnet` CLI on Windows |

> **Note:** The distributed source tree contains **no `.csproj`, `.sln`, or `packages.config`**, so the exact target framework and NuGet package versions cannot be read from the project itself. See [Installation and Setup](#installation-and-setup) for how to reconstruct the project.

---

## System Architecture

```
┌──────────────────────────────────────────────────────┐
│  Presentation layer (WinForms)                        │
│    Forms:  LoginForm → ForgotPasswordForm →           │
│            ResetPasswordForm, MainForm                │
│    Controls (loaded into MainForm.viewPanel):         │
│            NewStudentControl, StudentControl,         │
│            Course_Control (stub), EnrollmentsControl  │
│            (stub), AdministratorControl               │
├──────────────────────────────────────────────────────┤
│  Domain model layer (Model/)                          │
│    User (abstract) ── Administrator / RegistrarStaff  │
│         └─ SystemUser (fallback for other roles)      │
│    Student (validation + Save/Delete orchestration)   │
│    User.CurrentLoggedInUser (static session holder)   │
├──────────────────────────────────────────────────────┤
│  Data access layer                                    │
│    UserRepository.cs      (users, admin/staff tables) │
│    Database/StudentRepository.cs  (students table)    │
│    Raw parameterized SQL via MySqlConnector           │
├──────────────────────────────────────────────────────┤
│  MySQL database: studentmanagementsystem              │
│    users, Administrator, RegistrarStaff, Students     │
│    + trigger trg_students_before_insert               │
└──────────────────────────────────────────────────────┘
```

**Runtime flow:**

1. `Program.Main()` starts `LoginForm`.
2. On successful login, `UserRepository.GetUserByUsername()` loads the user and joins `Administrator` / `RegistrarStaff` to build the correct subclass; `User.Login()` verifies the BCrypt hash and stores the user in the static `User.CurrentLoggedInUser`.
3. `MainForm(currentUser)` is shown; `ApplyRolePermissions()` enables the **User Management** button only for Admins.
4. Sidebar buttons swap `UserControl`s in and out of `viewPanel` (`LoadViewControl()` / `ShowHomeView()`).
5. All persistence is synchronous, one short-lived `MySqlConnection` per operation, connection string read once from `ConfigurationManager.ConnectionStrings["DefaultConnection"]`.

---

## Project Directory Structure

```
SYSTEM/
├── Program.cs                     # Entry point: launches LoginForm
├── App.config                     # Points <connectionStrings> at Secrets.config
├── Secrets.config                 # (NOT included in the source) — must be created; holds DefaultConnection
├── UserRepository.cs              # User lookup, password update, account creation, user list
├── Forms/
│   ├── LoginForm.cs               # Login screen (eye toggle, forgot-password link, exit)
│   ├── ForgotPasswordForm.cs      # Username verification step
│   ├── ResetPasswordForm.cs       # New password + confirm, policy check, BCrypt update
│   └── MainForm.cs                # Dashboard shell, sidebar nav, role gating, view switching
├── Control/
│   ├── NewStudentControl.cs       # Student registration form (mask, validation, save)
│   ├── StudentControl.cs          # Student list grid + Delete (Edit button unwired)
│   ├── Course Control.cs          # Placeholder — no logic
│   ├── EnrollmentsControl.cs      # Placeholder — no logic
│   └── AdministratorControl.cs    # Admin: create user + user list grid (Delete button unwired)
├── Model/
│   ├── User.cs                    # Abstract base: Login (BCrypt), ChangePassword, permissions; SystemUser
│   ├── Administrator.cs           # Admin subclass: CreateAccount, DeleteAccount (stub)
│   ├── RegistrarStaff.cs          # Registrar subclass: RegisterStudent, UpdateStudent
│   └── Student.cs                 # Fields, Validate(), Save() (upsert), Delete(), GetFullName()
└── Database/
    ├── Script.sql                 # Schema: users, Administrator, RegistrarStaff, Students + trigger
    └── StudentRepository.cs       # CRUD for students; sets MySQL session var for the trigger
```

---

## User Roles and Permissions

Roles are stored as strings in `users.role`. `UserRepository` maps them to model classes; `MainForm` gates the UI.

| Role string | Model class | Declared permission (`GetPermissions()`) | What the UI actually allows |
|---|---|---|---|
| `Admin` | `Administrator` | "Full Access: Manage Accounts & System" | Everything a Registrar can do **plus**: the **User Management** view (button enabled only for Admin; the click handler re-checks and shows "Access Denied: Administrators only." otherwise). Can create Admin, Registrar, or arbitrary-role accounts and view the full user list. |
| `Registrar` | `RegistrarStaff` | "Limited Access: Register & Update Students" | Home, New Student, Student list, Courses/Enrollments (placeholder screens). Cannot open User Management. Registered students are stamped with the registrar's `userId` in `Students.registeredBy`. |
| Anything else | `SystemUser` | "Standard Access" (or "Full Access" if the role string literally equals `"Admin"`) | Same UI surface as a Registrar; logged in through the fallback path. |

Notes:

- `User.Login()` doubles as the old-password check for `ChangePassword()`; a successful login sets the static `User.CurrentLoggedInUser`.
- `NewStudentControl` branches on the concrete type: a `RegistrarStaff` saves through `RegisterStudent()` (which sets `RegisteredBy`), any other user type saves through `Student.Save()` with `RegisteredBy = CurrentUser.UserId`.

---

## Core Functionalities

### 1. Authentication (Login)

- Fields: username, password (masked, with show/hide eye toggle); Enter submits (`AcceptButton`), an "Exit" label closes the app.
- Empty input → warning dialog. Unknown username or wrong password → "Invalid username or password." A `SaltParseException` from BCrypt (e.g., a legacy/invalid hash) is treated as a failed login.
- On success: welcome dialog showing the role, then `MainForm` opens and the login form hides. Closing `MainForm` closes the app; **Log Out** reopens `LoginForm`.
- Database errors are caught and shown verbatim in a "Database Error" dialog.

### 2. Forgot / Reset password

1. **Forgot Password** link on the login screen opens `ForgotPasswordForm`.
2. The user enters a username; if it exists, `ResetPasswordForm(username)` opens.
3. New password policy is enforced in the UI: **≥ 8 characters, at least one uppercase letter, one lowercase letter, one digit**; the two password fields must match.
4. `UserRepository.UpdatePassword()` hashes the new password with BCrypt and issues `UPDATE users SET passwordHash = ... WHERE username = ...`.
5. There is **no identity verification** beyond knowing the username (no email OTP, no security question) — see [Current Limitations](#current-limitations).

### 3. Student registration (New Student)

- Student ID uses a masked textbox (`0000-00000`, e.g. `2026-00001`); incomplete mask is rejected.
- Year Level is a dropdown ("1st Year" … "6th Year"); the selected index + 1 is stored (1–6, matching the DB `CHECK` constraint).
- Date of Birth picker cannot be set to today or later (max = yesterday) and defaults to 18 years ago; a future/present date also fails `Student.Validate()`.
- Email must be a syntactically valid address (`System.Net.Mail.MailAddress`).
- Duplicate handling: the code checks `StudentRepository.Exists()` for the ID, shows a duplicate warning, and also handles MySQL error **1062** (duplicate key — covers the unique `email` column).
- Persistence: `StudentRepository.Insert()` first sets a MySQL session variable `@current_user_id` (the logged-in user's `userId`), then inserts; the `trg_students_before_insert` trigger fills `students.registeredBy` from that variable when it is `NULL`. `StudentRepository` auto-appends `AllowUserVariables=True` to the connection string so this works.
- After a successful save the form clears itself and raises a `StudentSaved` event (available for refreshing the student grid).

### 4. Student records (view / delete)

- The **Student** view loads all students ordered by last, then first name, with columns: Student ID, First Name, Last Name, Birth Date, Program, Year Level, Email.
- **Delete** asks for confirmation, deletes by Student ID, reloads the grid. MySQL error **1451** (FK restriction) is translated to a friendly message ("…existing enrollment records" — note the enrollment table itself does not exist in the schema yet).
- **Edit** is visible but currently does nothing.

### 5. User Management (Admin only)

- Form fields: username, password, role (free-text; `Admin` and `Registrar` are matched case-insensitively; any other value creates a generic `SystemUser` with that role string).
- Passwords are BCrypt-hashed at creation; `UserRepository.CreateUser()` runs the `users` insert plus the subclass insert (`Administrator` / `RegistrarStaff`) in one transaction.
- Codes are auto-generated from the new `userId` when left blank: `ADM-00X` for admins, `REG-00X` for registrars (office defaults to "Registrar Office"). MySQL error **1062** surfaces as "Username, admin code, or employee number already exists."
- The user grid shows: User ID, Username, Role, Code / Employee No, Office (joined from `users` + `Administrator` + `RegistrarStaff`).
- The screen's **Delete** button is not wired to any handler; account deletion is not implemented.

---

## Installation and Setup

> The source tree as distributed **does not compile by itself**: there is no `.csproj`/`.sln`, no `Properties/Resources.resx` (18 image resources are referenced by name), and no `Secrets.config`. The steps below reconstruct exactly what is missing.

### Prerequisites

- Windows 10/11 (WinForms target).
- .NET SDK 6 or newer (or Visual Studio 2022 with the **.NET desktop development** workload).
- MySQL Server 8.x running locally or reachable on the network.
- (Optional) MySQL Workbench or another SQL client to run the schema script.
- The **Century Gothic** font installed (referenced by every designer file).

### Step 1 — Create the database

```sql
CREATE DATABASE studentmanagementsystem;
USE studentmanagementsystem;
```

`Database/Script.sql` does **not** contain a `CREATE DATABASE` statement, and it defines the trigger `trg_students_before_insert` **before** it creates the `Students` table it targets, so executing the script top-to-bottom against a fresh database fails at the trigger statement. Recreate the schema in the correct order (statements taken verbatim from `Script.sql`, reordered):

1. Run the four `CREATE TABLE` statements — `users`, `Administrator`, `RegistrarStaff`, `Students` — exactly as written in `Database/Script.sql`.
2. Then run the `DELIMITER $$ … CREATE TRIGGER trg_students_before_insert … END$$ DELIMITER ;` block.

Table names are mixed-case (`Students`) while the trigger references `students`; on Linux MySQL (case-sensitive by default) this mismatches. Use `lower_case_table_names=1` (the Windows default) or normalize the casing.

### Step 2 — Reconstruct the project files (missing from the source tree)

1. Create a new WinForms project targeting `net6.0-windows` (or later) in this folder and include the existing `.cs` / `.resx` files, e.g.:

   ```xml
   <Project Sdk="Microsoft.NET.Sdk">
     <PropertyGroup>
       <OutputType>WinExe</OutputType>
       <TargetFramework>net6.0-windows</TargetFramework>
       <Nullable>enable</Nullable>
       <UseWindowsForms>true</UseWindowsForms>
       <ImplicitUsings>enable</ImplicitUsings>
     </PropertyGroup>
     <ItemGroup>
       <PackageReference Include="MySqlConnector" Version="2.*" />
       <PackageReference Include="BCrypt.Net-Next" Version="4.*" />
     </ItemGroup>
   </Project>
   ```
   *(This is reconstruction guidance — the original project file was not included in the source, so the real target framework and package versions are unknown.)*

2. Recreate `Properties/Resources.resx` (and `Properties/Resources.Designer.cs`) containing the image resources the designers reference by name: `logo`, `mainform`, `waev1`, `wave`, `wave2`, `blue_home`, `white_home`, `white_add`, `white_book`, `white_list`, `white_groups`, `whtie_logout`, `showEyeIcon`, `hiddenEyeIcon`, `_lock`, `mail`, `person`, `shield`.

### Step 3 — Create `Secrets.config`

`App.config` redirects its `<connectionStrings>` section to `Secrets.config` (which is not in the source tree). Create it next to `App.config`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
  <connectionStrings>
    <add name="DefaultConnection"
         connectionString="Server=localhost;Port=3306;Database=studentmanagementsystem;Uid=YOUR_DB_USER;Pwd=YOUR_DB_PASSWORD;"
         providerName="MySqlConnector.MySqlConnection" />
  </connectionStrings>
</configuration>
```

Set `Secrets.config`'s **Copy to Output Directory** = *Copy if newer* so `ConfigurationManager` finds it at runtime. `StudentRepository` automatically appends `AllowUserVariables=True` if the connection string does not already contain it (required for the `@current_user_id` session variable used by the trigger).

### Step 4 — Create the first user

The schema contains **no seed data** — no accounts exist after setup, and the UI can only create accounts from inside an Admin session (a chicken-and-egg problem). Seed the first Admin directly in MySQL, e.g.:

```sql
INSERT INTO users (username, passwordHash, role)
VALUES ('admin', '<BCrypt hash, e.g. $2a$11$…>', 'Admin');
INSERT INTO Administrator (userId, adminCode)
SELECT userId, 'ADM-001' FROM users WHERE username = 'admin';
```

(Generate the BCrypt hash with any BCrypt tool/library; the app verifies `$2a$`, `$2b$`, `$2y$` variants.)

---

## Environment Variables and Configuration

The application does not use environment variables. All configuration comes from:

| Item | Location | Used by |
|---|---|---|
| Connection string `DefaultConnection` | `Secrets.config` (referenced by `App.config` via `configSource`) | `UserRepository`, `StudentRepository` |
| `AllowUserVariables=True` | Appended by `StudentRepository` automatically | Enables `SET @current_user_id = …` before the insert that the trigger reads |
| Resource images | `Properties/Resources.resx` | All forms/controls (logos, nav icons, eye icons) |

There are no other settings files, no app-level secrets, and no environment-specific overrides beyond the connection string.

---

## Database Structure

Database: `studentmanagementsystem` (MySQL). Defined in `Database/Script.sql`.

### `users`
| Column | Type | Constraints |
|---|---|---|
| `userId` | INT | AUTO_INCREMENT, PRIMARY KEY |
| `username` | VARCHAR(50) | NOT NULL, UNIQUE |
| `passwordHash` | VARCHAR(255) | NOT NULL (BCrypt, 60 chars) |
| `role` | VARCHAR(50) | NOT NULL (`Admin`, `Registrar`, or other) |

### `Administrator` (subclass of `users`, shared PK)
| Column | Type | Constraints |
|---|---|---|
| `userId` | INT | PK, FK → `users(userId)` ON DELETE/UPDATE CASCADE |
| `adminCode` | VARCHAR(50) | NOT NULL, UNIQUE |

### `RegistrarStaff` (subclass of `users`, shared PK)
| Column | Type | Constraints |
|---|---|---|
| `userId` | INT | PK, FK → `users(userId)` ON DELETE/UPDATE CASCADE |
| `employeeNo` | VARCHAR(50) | NOT NULL, UNIQUE |
| `office` | VARCHAR(100) | NOT NULL |

### `Students`
| Column | Type | Constraints |
|---|---|---|
| `studentId` | VARCHAR(20) | PRIMARY KEY (format `0000-00000` enforced by the UI mask only) |
| `firstName` | VARCHAR(100) | NOT NULL |
| `lastName` | VARCHAR(100) | NOT NULL |
| `birthDate` | DATE | NOT NULL |
| `program` | VARCHAR(100) | NOT NULL |
| `yearLevel` | INT | NOT NULL, `CHECK (yearLevel BETWEEN 1 AND 6)` |
| `email` | VARCHAR(150) | NOT NULL, UNIQUE |
| `registeredBy` | INT | NULL, FK → `users(userId)` ON DELETE SET NULL / UPDATE CASCADE |

### Trigger

`trg_students_before_insert` (BEFORE INSERT ON `students`): if `NEW.registeredBy IS NULL` and the session variable `@current_user_id` is set, it copies `@current_user_id` into `registeredBy`. The app sets this variable per-connection in `StudentRepository.Insert()`.

**There are no course or enrollment tables** in the schema, even though the UI contains placeholder screens for both and the delete-student error path mentions enrollments.

---

## API Documentation

There is **no HTTP/REST API** — this is a monolithic desktop application that queries MySQL directly. The programmatic surface for developers is the two repository classes and the domain model:

### `UserRepository` (namespace `StudentManagementSystem`)

| Method | Signature | Behavior |
|---|---|---|
| `GetUserByUsername` | `User? (string username)` | Joins `users` with `Administrator`/`RegistrarStaff`; returns an `Administrator`, `RegistrarStaff`, or generic `SystemUser`; `null` if not found. Falls back to default code/office values (`ADM-001`, `REG-001`, "Registrar Office") when columns are NULL. |
| `UpdatePassword` | `bool (string username, string newPlainPassword)` | BCrypt-hashes and updates `users.passwordHash`; returns whether a row was affected. |
| `CreateUser` | `bool (User user, out string errorMessage)` | Validates input, hashes the password unless it is already a BCrypt hash, inserts into `users` + `Administrator`/`RegistrarStaff` in a transaction, auto-generates `ADM-00X`/`REG-00X` codes, maps MySQL 1062 to a friendly message. |
| `GetAllUsers` | `DataTable ()` | Grid-ready list of all users with joined code/employee-no/office. |

### `StudentRepository` (namespace `StudentManagementSystem`)

| Method | Signature | Behavior |
|---|---|---|
| `Exists` | `bool (string studentId)` | Count check on `students`. |
| `Insert` | `bool (Student s)` | Sets `@current_user_id` session variable, then inserts; trigger fills `registeredBy`. |
| `Update` | `bool (Student s)` | Updates name, birth date, program, year level, email by `studentId`. |
| `GetAllStudents` | `DataTable ()` | All students ordered by `lastName, firstName` with UI-friendly column aliases. |
| `Delete` | `bool (string studentId)` | Deletes by ID. |

### Domain model helpers

- `User.Login(pw)` — BCrypt verify; sets `User.CurrentLoggedInUser` on success.
- `User.ChangePassword(oldPw, newPw)` — verifies the old password, rehashes in memory only (**not persisted** — persistence goes through `UserRepository.UpdatePassword()`).
- `Student.Validate()` — required fields, past birth date, year level 1–6, valid email.
- `Student.Save()` — upsert: `Update` when the ID exists, `Insert` otherwise; returns `false` without touching the DB when validation fails.
- `Administrator.CreateAccount(user, out errorMessage)` — delegates to `UserRepository.CreateUser()`.
- `Administrator.DeleteAccount(id)` — **stub** (`TODO`), always returns `true` without deleting anything.
- `RegistrarStaff.RegisterStudent(student)` / `UpdateStudent(student)` — validate, stamp `RegisteredBy`, save.

---

## How to Run the System

After completing [Installation and Setup](#installation-and-setup):

1. Start MySQL Server and confirm the `studentmanagementsystem` database and its four tables + trigger exist.
2. Ensure `Secrets.config` sits next to the built `SYSTEM.exe` (Copy to Output Directory enabled) with a valid connection string.
3. In Visual Studio: set the `SYSTEM` project as the startup project and press **F5**. From the CLI:
   ```
   dotnet run
   ```
4. Log in with a seeded account (see Step 4 of the setup). A Registrar sees Home / New Student / Student / Courses / Enrollments; an Admin additionally sees the enabled **User Management** button.
5. **Log Out** returns to the login screen; the **Exit** label on the login screen closes the application.

Expected runtime behavior: the app is fully synchronous; every DB operation opens and closes its own connection; errors are surfaced through message boxes (including raw MySQL error text for unexpected cases).
