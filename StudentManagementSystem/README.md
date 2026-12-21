# OURSYSTEM — Student Management System

A desktop **Student Management System** for registrars and administrators, built with **C# WinForms (.NET 10)** and **MySQL**. It covers the full enrollment workflow: managing students, managing courses, enrolling students into courses, and administering user accounts — with role-based access, secure BCrypt password hashing, and a live sidebar search across the whole system.

---

## Table of Contents

1. [Features Overview](#features-overview)
2. [Technology Stack](#technology-stack)
3. [Project Structure](#project-structure)
4. [Getting Started](#getting-started)
5. [The Sidebar Search](#the-sidebar-search)
6. [Modules in Detail](#modules-in-detail)
7. [Roles & Permissions](#roles--permissions)
8. [Database Notes](#database-notes)
9. [Adding a New Module Control](#adding-a-new-module-control)

---

## Features Overview

| Area | What it does |
|---|---|
| **Login & Security** | Username/password login with BCrypt-hashed passwords, show/hide password toggle, and a "Forgot Password" flow that resets passwords (requires uppercase, lowercase, and a digit, min 8 chars). |
| **Home / Dashboard** | Welcome screen with quick navigation via the left sidebar. |
| **New Student** | Register a student: masked Student ID (`2026-00001` format), name, birth date, program, year level (1–6), and email — all validated before saving. |
| **Student Records** | View all students in a grid; edit or delete a selected student (deletion is blocked if the student already has enrollments). |
| **Courses** | Add / edit / delete courses directly in the grid (course code, name, units 1–12, department, description) with duplicate-code checks and batch save. |
| **Enrollments** | Enroll a student into a course for a school year & semester; edit by double-clicking a row; remove an enrollment. Duplicate (student + course + year + semester) is blocked. |
| **User Management** | Admin-only: create accounts (Admin / Registrar / other roles) and delete accounts. Admin codes (`ADM-00X`) and employee numbers (`REG-00X`) are auto-generated. |
| **Sidebar Search** | One live search box in the sidebar. Filters the current module's grid instantly, or — from the Home screen — opens a global results view showing matching **Students**, **Courses**, and **Enrollments** at the same time. Press **ESC** to clear. |

---

## Technology Stack

- **Framework:** .NET 10 (`net10.0-windows`), WinForms, high-DPI `PerMonitorV2`
- **Language:** C# (nullable enabled)
- **Database:** MySQL via [`MySqlConnector`](https://mysqlconnector.net/) 3.0
- **Password hashing:** [`BCrypt.Net-Next`](https://github.com/BcryptNet/bcrypt.net) 4.2
- **Configuration:** `System.Configuration.ConfigurationManager` — the connection string lives in `Secrets.config` (loaded through `App.config`), so credentials stay out of the source code.

---

## Project Structure

```
OURSYSTEM/
├── Program.cs                  # Entry point — launches LoginForm
├── StudentManagementSystem.csproj
├── App.config                  # Points configSource to Secrets.config
├── Secrets.config              # MySQL connection string (DO NOT COMMIT)
│
├── Forms/                      # Top-level windows
│   ├── LoginForm.cs / .Designer.cs
│   ├── ForgotPasswordForm.cs / .Designer.cs
│   ├── ResetPasswordForm.cs / .Designer.cs
│   └── MainForm.cs / .Designer.cs      # Main shell: sidebar + view panel
│
├── Control/                    # UserControl "pages" loaded into MainForm
│   ├── ISearchableControl.cs           # Interface: controls that respond to the sidebar search
│   ├── SearchFilterHelper.cs           # Shared DataTable RowFilter logic
│   ├── SearchResultsControl.cs / .Designer.cs   # Global search results view (Home search)
│   ├── NewStudentControl.cs / .Designer.cs
│   ├── StudentControl.cs / .Designer.cs
│   ├── EditStudentControl.cs / .Designer.cs
│   ├── Course Control.cs / .Designer.cs
│   ├── EnrollmentsControl.cs / .Designer.cs
│   ├── EnrollStudentFormControl.cs / .Designer.cs
│   └── AdministratorControl.cs / .Designer.cs
│
├── Database/                   # Data-access layer (SQL only, no UI)
│   ├── StudentRepository.cs     # GetAllStudents, SearchStudents, Insert, Update, Delete, Exists
│   ├── CourseRepository.cs      # GetAllCourses, SearchCourses, Insert, Update, Delete
│   └── EnrollmentRepository.cs # GetAllEnrollments, SearchEnrollments, lookups, Insert, Update, Delete
│
├── UserRepository.cs           # Users + Administrator + RegistrarStaff table access
│
├── Model/                      # Business objects & validation
│   ├── User.cs                 # Abstract base; static CurrentLoggedInUser
│   ├── Administrator.cs        # CreateAccount / DeleteAccount
│   ├── RegistrarStaff.cs       # RegisterStudent / UpdateStudent
│   ├── Student.cs              # Validate, Save, Delete
│   ├── Course.cs               # Validate, Save, Delete
│   └── Enrollment.cs           # Validate (school year, semester, status), Save, Delete
│
├── Properties/Resources.resx   # Icons, logo, wave images
└── Resources/                  # Raw image assets
```

> **Designer pattern:** every Form and UserControl is split into two files — `X.cs` (logic) and `X.Designer.cs` (layout auto-generated by the Visual Studio WinForms Designer). Never edit `.Designer.cs` by hand unless you know the designer format; the Visual Studio Designer will re-open them fine because all layout happens in `InitializeComponent()`.

---

## Getting Started

### Prerequisites

- **Visual Studio 2026** (or an SDK that targets `net10.0-windows`) with the **.NET Desktop** workload
- **MySQL Server** running locally or remotely

### Setup

1. **Restore the database.** Create the schema in MySQL (`users`, `Administrator`, `RegistrarStaff`, `students`, `Courses`, `Enrollments` tables). The insert triggers `trg_students_before_insert` and `trg_courses_before_insert` expect a `@current_user_id` MySQL session variable (the app sets this before each insert).

2. **Configure the connection.** Edit `Secrets.config`:

   ```xml
   <connectionStrings>
     <add name="DefaultConnection"
          connectionString="Server=localhost;Database=oursystem;User ID=youruser;Password=yourpassword;" />
   </connectionStrings>
   ```

3. **Build & run.** Open the project in Visual Studio, press **F5**. NuGet packages restore automatically (BCrypt.Net-Next, MySqlConnector, System.Configuration.ConfigurationManager).

4. **Log in** with an existing account seeded in your `users` table.

---

## The Sidebar Search

The search box at the top of the left sidebar (`filterText` in `MainForm`) is now a live, connected feature. It behaves differently depending on where you are:

```
┌─────────────────────┐
│  [ Search... ]      │  ← type here
│  + New Student      │
│  Home               │
│  Student            │
│  Courses            │
│  Enrollments        │
│  User Management    │
│  Log Out            │
└─────────────────────┘
```

### How it works

1. **While viewing a module** (Students, Courses, Enrollments, User Management):
   typing instantly filters that module's grid via a `DataView.RowFilter` on the already-loaded `DataTable` — no extra database round-trip per keystroke. The filter matches any text column, case-insensitively.

2. **While on the Home screen:** typing opens the global **Search Results** view (`SearchResultsControl`), which runs one SQL `LIKE` search across **students, courses, and enrollments** at the same time and stacks the three result sections vertically with live counts (e.g. `Students (3)`).

3. **Switching modules while searching:** the search text is forwarded to the newly-opened control, so the filter follows you.

4. **Clearing:** delete the text or press **ESC** in the search box to reset the current module's grid and return to the normal view.

5. **Edge cases handled:**
   - Editing/adding in the Courses grid temporarily suspends the filter so blank new rows are visible; it re-applies automatically after saving.
   - Searching in Enrollments while the enroll form is open does not filter behind the form; the filter applies when the form closes.
   - Searching the Student / Enrollment grids by partial year level or ID works because numeric columns are searched with a `CAST(... AS CHAR)` comparison server-side, and by a text-column-only filter client-side.
   - `LIKE` wildcards typed by the user (`%`, `*`, `[`, `]`) are escaped, so they match literally.

### The plumbing (for developers)

- **`ISearchableControl`** (`Control/ISearchableControl.cs`) — a two-method interface: `ApplySearch(string)` and `ClearSearch()`. Any `UserControl` that implements it automatically participates in the sidebar search.
- **`MainForm.filterText_TextChanged`** — routes the text to the active control; falls back to opening `SearchResultsControl` when no module is open.
- **`SearchFilterHelper.ApplyRowFilter`** — the one place that builds the `DataView.RowFilter` string (with wildcard escaping) for client-side filtering.
- **`SearchResultsControl`** — implements `ISearchableControl` too, so the results keep updating as you keep typing.
- **Repositories** — each repository gained a `Search…(string)` method (e.g. `StudentRepository.SearchStudents`) using parameterized SQL `LIKE` queries for the global search.

---

## Modules in Detail

### Authentication

- `LoginForm` — validates credentials against the `users` table; BCrypt-verified. On success it opens `MainForm` with the logged-in `User` and sets `User.CurrentLoggedInUser`.
- `ForgotPasswordForm` → `ResetPasswordForm` — enter a username, then set a new password (must be ≥ 8 chars with upper, lower, and a digit).

### Students

- `NewStudentControl` — registration form. The Student ID is masked (`0000-00000`, e.g. `2026-00001`). Validates email format, birth date in the past, and year level 1–6. Saves through `RegistrarStaff.RegisterStudent` (if the logged-in user is a Registrar) or `Student.Save`.
- `StudentControl` — lists all students (sorted by last name). **Edit** opens `EditStudentControl` in a dialog; **Delete** asks for confirmation and is blocked by the database if the student has enrollments (FK constraint 1451).

### Courses

- `Course_Control` — an editable grid: **+ Add Course** adds a row in place, **Edit** starts cell editing, **Save** validates and writes all changes (duplicates and invalid units are rejected), **Delete** (button or right-click menu) removes with confirmation.

### Enrollments

- `EnrollmentsControl` — lists enrollments with student & course info, school year, semester, status, date, and who encoded it. **Enroll Student** opens `EnrollStudentFormControl` inline; double-click a row to edit it; **Remove** deletes with confirmation.
- Validation lives in `Enrollment.Validate`: school year must be consecutive (`2026-2027`), semester one of 1st/2nd/Summer, status one of Enrolled/Completed/Dropped, and the date cannot be in the future.

### User Management (Admin only)

- `AdministratorControl` — create accounts by entering username / password / role (`Admin` or `Registrar`; any other text becomes a plain `SystemUser` with that role). The grid lists users with their admin code / employee number. Deleting your own logged-in account is blocked.

---

## Roles & Permissions

| Capability | Admin | Registrar |
|---|---|---|
| Register / edit / delete students | ✅ | ✅ |
| Manage courses | ✅ | ✅ |
| Enroll students | ✅ | ✅ |
| User Management (create/delete accounts) | ✅ | ❌ (button disabled) |

Roles are enforced in two places: the **UI** (`MainForm.ApplyRolePermissions` disables the User Management button for non-admins) and the **data layer** (`AdministratorControl` requires an `Administrator` instance).

---

## Database Notes

- Tables (as referenced by the repositories): `users`, `Administrator`, `RegistrarStaff`, `students`, `Courses`, `Enrollments`.
- `Enrollments` has a unique constraint on (student, course, school year, semester) — the app translates MySQL error **1062** into a friendly "already enrolled" message; **1451** into "student has existing enrollments"; **1452** into "student or course no longer exists".
- Insert triggers fill `registeredBy` / `createdBy` / `enrolledBy` from a `@current_user_id` session variable, which the repositories set before each insert (`AllowUserVariables=True` is appended to the connection string automatically).
- All queries are **parameterized** — including the new search methods — so user input never concatenates into SQL.

---

## Adding a New Module Control

Follow the same pattern as the existing controls so the sidebar search works automatically:

1. **Add a UserControl** named `XxxControl` with a **separate `XxxControl.Designer.cs`** for the layout (In Visual Studio: Project → Add → UserControl (Windows Forms); two files are generated for you automatically).
2. **Add a grid or list** and load it from a repository method that returns a `DataTable`.
3. **Implement `ISearchableControl`:**

   ```csharp
   public partial class XxxControl : UserControl, ISearchableControl
   {
       private string? activeSearchText;

       public void ApplySearch(string searchText)
       {
           activeSearchText = searchText;
           if (grid.DataSource is DataTable table)
               SearchFilterHelper.ApplyRowFilter(table, searchText);
       }

       public void ClearSearch()
       {
           activeSearchText = null;
           if (grid.DataSource is DataTable table)
               SearchFilterHelper.ApplyRowFilter(table, null);
       }
   }
   ```

4. **Add a sidebar button** in `MainForm.Designer.cs` and a click handler in `MainForm.cs` that calls `LoadViewControl(new XxxControl())`.

That's it — searching now works in your new module, including filter persistence across reloads.

---

*Built as a school enrollment management project. All UI text is in English; some code comments are in Cebuano/Taglish for the team.*
