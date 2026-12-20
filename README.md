# Data Privacy and Consent Management System

A centralized, database-backed C# console application built with .NET and Microsoft SQL Server to manage personal data principals, processing purposes, customer consent, data principal rights requests, and data retention policies in alignment with the Digital Personal Data Protection (DPDP) Act and the General Data Protection Regulation (GDPR).

---

## Table of Contents

- [Project Overview](#project-overview)
- [Project Objectives](#project-objectives)
- [Technology Stack](#technology-stack)
- [Application Architecture](#application-architecture)
- [Project Folder Structure](#project-folder-structure)
- [Application Modules](#application-modules)
- [Database Design](#database-design)
- [Business Rules and Validations](#business-rules-and-validations)
- [Database Setup Instructions](#database-setup-instructions)
- [Application Configuration](#application-configuration)
- [Prerequisites](#prerequisites)
- [How to Run the Application](#how-to-run-the-application)
- [How to Run Unit Tests](#how-to-run-unit-tests)
- [Reports](#reports)
- [Important Application Workflows](#important-application-workflows)
- [Exception Handling](#exception-handling)
- [Assumptions and Limitations](#assumptions-and-limitations)
- [Screenshots](#screenshots)
- [Future Enhancements](#future-enhancements)
- [Development and Documentation](#development-and-documentation)
- [Conclusion](#conclusion)

---

## Project Overview

Organizations collect and process customer personal data for multiple operational purposes such as order fulfillment, payments, customer support, analytics, and marketing. When consent records, customer privacy requests, and data retention timelines are maintained manually in spreadsheets, organizations face significant operational and compliance risks:

- Difficulty tracking whether valid consent exists for each customer and purpose.
- Risk of processing personal data without active, non-withdrawn, non-expired consent.
- Delays in tracking and fulfilling customer Access and Erasure requests within deadlines.
- Difficulty identifying personal data records that have exceeded their retention period or require mandatory legal retention.

The **Data Privacy and Consent Management System** replaces manual tracking with a centralized SQL Server database (`DataPrivacyConsentDB`) and a menu-driven console application. It supports core privacy workflows inspired by the **DPDP Act (India)** and **GDPR (Europe)**, enabling a **Data Principal** (customer) and a **Privacy Officer** to record consent, verify processing permissions, manage rights requests with 30-day deadlines, and enforce retention and erasure rules.

---

## Project Objectives

- Maintain customer (**Data Principal**) information.
- Manage **Processing Purposes** (including active/inactive status) and **Data Categories**.
- Map personal data categories to specific processing purposes.
- Record and withdraw customer consent with timestamps and optional expiry dates.
- Verify whether personal data processing is currently permitted for a principal and purpose.
- Manage customer **Access** and **Erasure** rights requests across defined lifecycle statuses.
- Set 30-day request deadlines and escalate overdue requests.
- Maintain **Retention Policies** with retention periods and legal-retention flags.
- Identify expired personal data records and support controlled erasure while blocking erasure when legal retention applies.

---

## Technology Stack

| Category | Technology / Package | Version / Target |
|---|---|---|
| Programming Language | C# | .NET (`net10.0`) |
| Framework | .NET | `net10.0` |
| Application Type | Console Application | Exe |
| Database | Microsoft SQL Server | Local / SSMS |
| Database Connectivity | ADO.NET (`Microsoft.Data.SqlClient`) | `8.0.0` |
| Configuration | `Microsoft.Extensions.Configuration`, `.FileExtensions`, `.Json` | `10.0.0` |
| IDE / Database Tool | Visual Studio & SQL Server Management Studio (SSMS) | — |
| Unit Testing | NUnit | `5.0.0` |
| Mocking Framework | Moq | `4.21.0` |
| Test Adapter & SDK | `NUnit3TestAdapter` / `Microsoft.NET.Test.Sdk` | `6.4.0` / `18.13.0` |
| Code Coverage | Coverlet (`coverlet.collector`) | `10.1.1` |

---

## Application Architecture

The application uses a strict **layered architecture**:

## MainMenu --->Service Layer--->DAO Layer--->SQL Server-- >Database

Main Layer

Handles console menu options and user input.

Service Layer

Contains business logic, validations, and business rules.

DAO Layer

Handles database operations such as inserting, updating, retrieving, and deleting records.

Entity Layer

Contains classes representing the database entities and report data.

Util Layer

Contains reusable utility classes, including database connection and console colour utilities.

Exception Layer

Contains custom exceptions used for handling application-specific errors.

### Layer Responsibilities

- **Main (`MainMenu.cs`, `Program.cs`):** `Program.cs` wires all DAO and Service dependencies and starts `MainMenu`. `MainMenu.cs` handles console menus, displays available IDs before selection, validates numeric/date inputs, calls Service methods, and formats user-friendly error messages via `DisplayError()`. It contains **no SQL queries or database connection code**.
- **Service (`Service/`):** Contains all business rules, existence checks, duplicate checks, status transition rules, date calculations (`RetentionEndDate`, 30-day `DueDate`), and input validation. Contains **no SQL queries or `SqlConnection` references**.
- **DAO (`Dao/`):** Contains all SQL queries and ADO.NET database operations (`SqlCommand`, `SqlDataReader`) using `DBConnection.GetConnection()`.
- **Entity (`Entity/`):** Plain C# model classes representing the eight database tables.
- **Exception (`Exception/`):** Custom domain exceptions inheriting from `DataPrivacyException`.
- **Util (`Util/`):** `PropertyUtil` reads `appsettings.json` and `DBConnection` creates `SqlConnection` objects.
- **Tests (`DataPrivacyConsentManagement.Tests/`):** NUnit + Moq unit test suites for Services, `MainMenu`, `Util`, Exceptions, and Entities.

---

## Project Folder Structure

```text
Data_privacy/
├── README.md
├── database query.sql                               Core table definitions (Purposes..PersonalDataRecord) & sample inserts
├── 03_Views.sql                                     
View definition (vw_ConsentDetails)
├── 04_Transactions.sql                             Sample SQL transaction scripts (commit & rollback)
├── 05_Reports.sql                                   
SQL reporting queries (R1, R2, R3)
├── DataPrivacyConsentManagement/                    
Main Console Application Project
│   ├── DataPrivacyConsentManagement.slnx            Visual Studio solution file
│   ├── DataPrivacyConsentManagement.csproj         
 Main project configuration (net10.0)
│   ├── Program.cs                                   Application entry point & dependency wiring
│   ├── appsettings.json                             Local DB connection string (gitignored)
│   ├── .gitignore                                   Excludes bin/, obj/, .vs/, appsettings.json
│   ├── Main/
│   │   └── MainMenu.cs                              Interactive console menus (Options 1–8)
│   ├── Service/                                      Service interfaces + 8 Service implementations
│   │   ├── IDataPrincipalService.cs / DataPrincipalService.cs
│   │   ├── IProcessingPurposeService.cs / ProcessingPurposeService.cs
│   │   ├── IDataCategoryService.cs / DataCategoryService.cs
│   │   ├── IPurposeDataCategoryService.cs / PurposeDataCategoryService.cs
│   │   ├── IConsentRecordService.cs / ConsentRecordService.cs
│   │   ├── IRightsRequestService.cs / RightsRequestService.cs
│   │   ├── IRetentionPolicyService.cs / RetentionPolicyService.cs
│   │   └── IPersonalDataRecordService.cs / PersonalDataRecordService.cs
│   ├── Dao/                                        
 DAO interfaces + 8 ADO.NET DAO implementations
│   │   ├── IDataPrincipalDao.cs / DataPrincipalDao.cs
│   │   ├── IProcessingPurposeDao.cs / ProcessingPurposeDao.cs
│   │   ├── IDataCategoryDao.cs / DataCategoryDao.cs
│   │   ├── IPurposeDataCategoryDao.cs / PurposeDataCategoryDao.cs
│   │   ├── IConsentRecordDao.cs / ConsentRecordDao.cs
│   │   ├── IRightsRequestDao.cs / RightsRequestDao.cs
│   │   ├── IRetentionPolicyDao.cs / RetentionPolicyDao.cs
│   │   └── IPersonalDataRecordDao.cs / PersonalDataRecordDao.cs
│   ├── Entity/                                    
domain entity classes
│   │   ├── DataPrincipal.cs
│   │   ├── ProcessingPurpose.cs
│   │   ├── DataCategory.cs
│   │   ├── PurposeDataCategory.cs
│   │   ├── ConsentRecord.cs
│   │   ├── RightsRequest.cs
│   │   ├── RetentionPolicy.cs
│   │   └── PersonalDataRecord.cs
│   ├── Exception/                                   custom exception classes
│   │   ├── DataPrivacyException.cs
│   │   ├── BusinessRuleViolationException.cs
│   │   ├── PrincipalNotFoundException.cs
│   │   ├── ConsentNotFoundException.cs
│   │   └── RightsRequestNotFoundException.cs
│   └── Util/
│       ├── PropertyUtil.cs                          Reads ConnectionStrings:DefaultConnection from appsettings.json
│       └── DBConnection.cs                          Creates SqlConnection instances
└── DataPrivacyConsentManagement.Tests/              NUnit Test Project
    ├── DataPrivacyConsentManagement.Tests.csproj   
    Test project configuration (NUnit, Moq, Coverlet)
    ├── DataPrincipalServiceTests.cs
    ├── ProcessingPurposeServiceTests.cs
    ├── DataCategoryServiceTests.cs
    ├── DataCategoryTests.cs
    ├── PurposeDataCategoryServiceTests.cs
    ├── ConsentRecordServiceTests.cs
    ├── RightsRequestServiceTests.cs
    ├── RetentionPolicyServiceTests.cs
    ├── PersonalDataRecordServiceTests.cs
    ├── UtilAndExceptionTests.cs
    ├── MainMenuTests.cs
    └── TestResults/
        └── DataPrincipalTests.cs
```

---

## Application Modules

All eight modules are accessible from the Main Menu (`MainMenu.cs`). Whenever an operation requires selecting an existing record by ID, the menu displays available IDs and identifying names first before prompting the user.

### 7.1 Data Principal Management (Option 1)
- Register a new Data Principal (Full Name, Email, optional Phone Number).
- View a Data Principal by ID.
- View all registered Data Principals.

### 7.2 Processing Purpose Management (Option 2)
- Add a processing purpose (e.g., *Order Processing*, *Marketing*, *Payment Processing*, *Customer Support*, *Analytics*) with optional description and `IsActive` flag (`Y/N`).
- View a processing purpose by ID.
- View all processing purposes.

### 7.3 Data Category Management (Option 3)
- Add a personal data category (e.g., *Personal Details*, *Contact Information*, *Address Information*, *Payment Information*, *Browsing Information*) with optional description.
- View a data category by ID.
- View all data categories.

### 7.4 Purpose and Category Mapping (Option 4)
- Assign a data category to a processing purpose.
- View all categories mapped to a selected processing purpose.
- View all purpose-category mappings.

### 7.5 Consent Management (Option 5)
- **Give Consent:** Record consent for an existing Data Principal and an active Processing Purpose, with an optional future expiry date (`yyyy-MM-dd` or blank for no expiry). Automatically sets status to `Active` and `GivenAt` timestamp.
- **View Consent by ID:** Display full details (`GivenAt`, `WithdrawnAt`, `ExpiresAt`, `ConsentStatus`).
- **View Consents by Principal:** List all consent records belonging to a selected principal.
- **Withdraw Consent:** Display the consent record, request `Y/N` confirmation, and update status to `Withdrawn` with `WithdrawnAt` timestamp.
- **Check Processing Permission:** Verify whether processing is **ALLOWED** or **DENIED** for a principal and purpose using `IsProcessingAllowed(principalID, purposeID)`.

### 7.6 Rights Request Management (Option 6)
- **Submit Rights Request:** Submit an `Access` or `Erasure` request for a principal; automatically sets status to `Received` and `DueDate` to 30 days after `RequestedAt`.
- **View Rights Request by ID / by Principal / All Requests:** Display request details including dates and any `RejectionReason`.
- **Update Request Status:** Transition non-terminal requests across valid statuses (`Received`, `InProgress`, `Completed`, `Rejected`, `Escalated`); prompts for a mandatory `RejectionReason` when setting status to `Rejected`.
- **Process Overdue Requests:** Escalate all `Received` or `InProgress` requests whose `DueDate` has passed to `Escalated`, then display updated statuses.
- **Process Erasure Request:** Inspect all non-erased personal data records for the request's principal; if any record's retention policy requires legal retention, reject the request with a reason; otherwise mark eligible records as erased (`IsErased = 1`) and mark the request `Completed`.

### 7.7 Retention Policy Management (Option 7)
- Add a retention policy with Policy Name, `RetentionPeriodDays` (`> 0`), `LegalRetentionRequired` (`Y/N`), and optional description.
- View a retention policy by ID.
- View all retention policies.

### 7.8 Personal Data Record Management (Option 8)
- Add a personal data record linking a Data Principal, Data Category, and Retention Policy with an optional description; automatically computes `RetentionEndDate` from `CreatedAt` and the policy's `RetentionPeriodDays`.
- View a record by ID, view records by principal, or view all records.
- **View Expired Records:** List non-erased records whose `RetentionEndDate` is earlier than the current database time (`GETDATE()`).
- **Erase Personal Data Record:** Confirm and mark an eligible record as erased (`IsErased = 1`), blocked if its retention policy requires legal retention.

---

## Database Design

Database Name: **`DataPrivacyConsentDB`**

### Tables

| # | Table | Purpose |
|---|---|---|
| 1 | `DataPrincipal` | Stores customer/data principal identities (`PrincipalID`, `FullName`, `Email`, `PhoneNumber`, `CreatedAt`). |
| 2 | `ProcessingPurpose` | Stores business purposes for data processing (`PurposeID`, `PurposeName` UNIQUE, `Description`, `IsActive`). |
| 3 | `DataCategory` | Stores categories of personal data (`CategoryID`, `CategoryName` UNIQUE, `Description`). |
| 4 | `PurposeDataCategory` | Junction table mapping many-to-many relationships between `ProcessingPurpose` and `DataCategory` with `UNIQUE (PurposeID, CategoryID)`. |
| 5 | `ConsentRecord` | Tracks consent status (`Active`, `Withdrawn`, `Expired`) and timestamps (`GivenAt`, `WithdrawnAt`, `ExpiresAt`) per principal and purpose. |
| 6 | `RightsRequest` | Tracks `Access` and `Erasure` requests, statuses (`Received`, `InProgress`, `Completed`, `Rejected`, `Escalated`), 30-day `DueDate`, `CompletedAt`, and `RejectionReason`. |
| 7 | `RetentionPolicy` | Defines retention durations (`RetentionPeriodDays > 0`) and whether `LegalRetentionRequired` applies (`PolicyName` UNIQUE). |
| 8 | `PersonalDataRecord` | Stores personal data records linked to a principal, category, and policy, with `CreatedAt`, `RetentionEndDate`, and `IsErased`. |
#### Database Tables
![Database Tables](screenshots/DatabaseTables.png)
### Relationships and Database View

- **Primary Keys:** Identity columns (`PrincipalID`, `PurposeID`, `CategoryID`, `PurposeCategoryID`, `ConsentID`, `RequestID`, `PolicyID`, `RecordID`).
- **One-to-Many Relationships:**
  - `DataPrincipal` → `ConsentRecord`, `RightsRequest`, `PersonalDataRecord`
  - `ProcessingPurpose` → `ConsentRecord`
  - `DataCategory` → `PersonalDataRecord`
  - `RetentionPolicy` → `PersonalDataRecord`
- **Many-to-Many Relationship:**
  - `ProcessingPurpose` ↔ `DataCategory` resolved via the **`PurposeDataCategory`** junction table (`PurposeID` FK, `CategoryID` FK, unique pair constraint).
- **Database View (`03_Views.sql`):** `vw_ConsentDetails` joins `ConsentRecord`, `DataPrincipal`, and `ProcessingPurpose` for consolidated consent reporting in SQL Server.



---

## Business Rules and Validations

All rules below are enforced in the Service layer (and backed by SQL constraints):

- **Existence Validation:**
  - `ConsentRecordService.GiveConsent` verifies the `DataPrincipal` exists (`PrincipalNotFoundException`) and the `ProcessingPurpose` exists and is active (`BusinessRuleViolationException`).
  - `RightsRequestService.SubmitRequest` verifies the `DataPrincipal` exists (`PrincipalNotFoundException`).
  - `PersonalDataRecordService.AddPersonalDataRecord` verifies the `DataPrincipal` (`PrincipalNotFoundException`), `DataCategory`, and `RetentionPolicy` (`BusinessRuleViolationException`) exist.
  - `PurposeDataCategoryService.AddPurposeDataCategory` verifies both `ProcessingPurpose` and `DataCategory` exist (`BusinessRuleViolationException`).
- **Duplicate Entry Prevention:**
  - `ProcessingPurposeService.AddPurpose`, `DataCategoryService.AddCategory`, and `RetentionPolicyService.AddRetentionPolicy` trim names and reject case-insensitive duplicates with `BusinessRuleViolationException`.
  - `PurposeDataCategoryService.AddPurposeDataCategory` prevents assigning the same category to the same purpose twice.
- **Consent Rules (`ConsentRecordService`):**
  - Giving consent requires an active purpose, a future `ExpiresAt` (if specified), and no existing active non-expired consent for the same principal and purpose (withdrawn or expired historical consents allow fresh consent).
  - Withdrawing consent requires the record to exist (`ConsentNotFoundException`), have status `Active`, and not be expired (`ExpiresAt <= DateTime.Now` throws `BusinessRuleViolationException`).
  - `IsProcessingAllowed` returns `true` **only** when the purpose exists and is active, a latest consent record exists with status `Active`, and `ExpiresAt` is either `null` or in the future.
- **Rights Request Rules (`RightsRequestService`):**
  - Only `Access` and `Erasure` request types are accepted; initial status is `Received` and `DueDate` is set to `RequestedAt + 30 days`.
  - Status updates validate against `Received`, `InProgress`, `Completed`, `Rejected`, and `Escalated` (case-insensitive, stored in canonical casing).
  - Terminal requests (`Completed` or `Rejected`) cannot be modified.
  - Updating a status to `Rejected` requires a non-empty `RejectionReason`; transitioning to `Completed` records `CompletedAt`.
  - `ProcessOverdueRequests` escalates `Received` and `InProgress` requests whose `DueDate < DateTime.Now` to `Escalated`.
  - `ProcessErasureRequest` applies only to `Erasure` requests in `Received`, `InProgress`, or `Escalated` status. If any non-erased record for the principal uses a policy with `LegalRetentionRequired = true`, the request is marked `Rejected` with a legal-retention reason and no records are erased; otherwise eligible records are erased and the request is marked `Completed`.
- **Retention & Erasure Rules (`RetentionPolicyService`, `PersonalDataRecordService`):**
  - Retention policies require `RetentionPeriodDays > 0`.
  - `PersonalDataRecordService.AddPersonalDataRecord` calculates `RetentionEndDate = CreatedAt.AddDays(policy.RetentionPeriodDays)`.
  - `PersonalDataRecordService.EraseRecord` blocks erasure with `BusinessRuleViolationException` if the record is already erased or its policy has `LegalRetentionRequired = true` (also guarded in SQL by `PersonalDataRecordDao.MarkRecordAsErased`).

---


## Application Configuration

The console application reads its database connection string from `DataPrivacyConsentManagement/appsettings.json` (which is copied to the build output directory and loaded by `Util/PropertyUtil.cs`).

Expected `appsettings.json` structure:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=DataPrivacyConsentDB;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

- Replace `YOUR_SERVER_NAME` with your SQL Server instance name (for example, `localhost` or `.\SQLEXPRESS`).
- Ensure `Database` matches `DataPrivacyConsentDB`.
- `Integrated Security=True` uses Windows Authentication, and `TrustServerCertificate=True` trusts the local SQL Server certificate for development.
- `DataPrivacyConsentManagement/.gitignore` excludes `appsettings.json` from Git so local connection strings are not committed.

---

## Prerequisites

- **.NET SDK** supporting `net10.0` (verified with `.NET 11.0.100` SDK targeting `net10.0`)
- **Visual Studio** (for opening `DataPrivacyConsentManagement\DataPrivacyConsentManagement.slnx`)
- **Microsoft SQL Server** and **SQL Server Management Studio (SSMS)**
- **NuGet package restore access** (for `Microsoft.Data.SqlClient` `8.0.0`, `Microsoft.Extensions.Configuration.*` `10.0.0`, `NUnit` `5.0.0`, `Moq` `4.21.0`, `NUnit3TestAdapter` `6.4.0`, `coverlet.collector` `10.1.1`)
- Configured `DataPrivacyConsentDB` database and `appsettings.json` before running the console application

---

## How to Run the Application

Open the project folder in the terminal and execute the following commands.

### Build the Application

```powershell
dotnet build
```

### Run the Application

```powershell
dotnet run
```

---

## How to Run Unit Tests

- **NUnit (`5.0.0`)** defines and runs the unit test suite.
- **Moq (`4.21.0`)** mocks DAO interfaces in Service tests and Service interfaces in `MainMenu` tests so business logic and console menus can be tested cleanly without requiring a live SQL Server connection.
- **Coverlet (`coverlet.collector` `10.1.1`)** measures line and branch coverage.
![Coverlet Code Coverage Report](screenshots/Coverlet_Report.png)

### Visual Studio Test Explorer
Open **Test → Test Explorer**, build the solution, and click **Run All Tests** to inspect individual test results across all Service, `MainMenu`, Utility/Exception, and Entity test classes.

### Latest Verified Test and Coverage Results
- **Test Execution:** **181 Passed**, 0 Failed, 0 Skipped (`Total: 181`).
- **Coverlet Coverage:** **71.95% line coverage** (`2,443 / 3,395` lines) and **79.08% branch coverage** (`673 / 851` branches).
  - All 8 Service classes: **100%** line and branch coverage.
  - All 5 Exception classes: **100%** line and branch coverage.
  - `MainMenu`: **91.59%** line coverage (`86.09%` branch coverage).
  - `DBConnection` & `PropertyUtil`: **100%** line coverage.
  - Note: The 8 DAO classes have **0%** coverage in unit tests because no live SQL Server integration test database is configured.

---

## Reports

The project includes three reporting requirements defined in **`05_Reports.sql`**:

| Report | Description |  |
|---|---|---|
| **R1 – Consent Rate by Processing Purpose** | Calculates total consents, active non-expired consents, and percentage `ConsentRate` grouped by `PurposeName`. | 
| **R2 – Rights Request Deadline Compliance** | Classifies rights requests as `Completed Within Deadline`, `Completed After Deadline`, `Escalated`, or `Not Completed`. 
| **R3 – Expired Personal Data Records** | Identifies non-erased records where `RetentionEndDate < GETDATE()`, along with legal-retention status. `PersonalDataRecordService.GetExpiredRecords()` and displays expired records and their policy's `LegalRetentionRequired` flag. |

---

## Important Application Workflows

### Workflow 1: Customer Consent
Register principal (Option 1 → 1) → Add or verify active processing purpose (Option 2) → Give consent with optional expiry (Option 5 → 1) → Check processing permission (Option 5 → 5) → Withdraw consent with confirmation if needed (Option 5 → 4).

### Workflow 2: Access Request
Select customer and submit an `Access` rights request (Option 6 → 1; due date set to +30 days) → Track status (Option 6 → 2/3/4) → Update status to `InProgress` and `Completed` (Option 6 → 5).

### Workflow 3: Erasure Request
Select customer and submit an `Erasure` rights request (Option 6 → 1) → Process Erasure Request (Option 6 → 7) → Service checks all non-erased `PersonalDataRecord` items for the principal against their `RetentionPolicy.LegalRetentionRequired` flag → Marks eligible records erased and completes request, **or** rejects the request with a legal-retention reason.

### Workflow 4: Retention Management
Create a retention policy with period in days and `LegalRetentionRequired` flag (Option 7 → 1) → Add a personal data record linked to the policy; `RetentionEndDate` is calculated automatically (Option 8 → 1) → Identify expired records (Option 8 → 5) → Review and erase eligible records (Option 8 → 6).

---

## Exception Handling

Custom exceptions in `DataPrivacyConsentManagement/Exception/`:

- `DataPrivacyException` — base application exception.
- `BusinessRuleViolationException` — thrown for domain violations (duplicate names/mappings, inactive purpose, active duplicate consent, expired consent withdrawal, invalid request type/status, terminal request edits, missing rejection reason, legal retention blocking erasure).
- `PrincipalNotFoundException` — thrown when a `PrincipalID` is not found in Service lookups (`GiveConsent`, `SubmitRequest`, `AddPersonalDataRecord`).
- `ConsentNotFoundException` — thrown when withdrawing a nonexistent `ConsentID`.
- `RightsRequestNotFoundException` — thrown when updating or processing a nonexistent `RequestID`.

In `MainMenu.DisplayError()`, `DataPrivacyException` and `ArgumentException` display their clear validation messages, `TypeInitializationException` displays a configuration hint for `appsettings.json`, and unexpected database/system exceptions (such as `SqlException`) display a generic non-technical error message so SQL details, queries, and paths are never exposed to the user. Failed operations return cleanly to the menu without crashing.

---


## Screenshots

No screenshot image files are currently stored in this repository. Once captured, place PNG/JPG screenshots inside a `docs/screenshots/` folder and link them below:

- **Main Menu:** `<!-- ![Main Menu](docs/screenshots/main-menu.png) -->` *(Placeholder — capture main menu screen)*
- **Data Principal Management:** `<!-- ![Data Principal Management](docs/screenshots/data-principal.png) -->` *(Placeholder)*
- **Consent Management:** `<!-- ![Consent Management](docs/screenshots/consent-management.png) -->` *(Placeholder)*
- **Processing Permission Check:** `<!-- ![Processing Permission Check](docs/screenshots/processing-permission.png) -->` *(Placeholder)*
- **Rights Request Management:** `<!-- ![Rights Request Management](docs/screenshots/rights-request.png) -->` *(Placeholder)*
- **Retention Policy Management:** `<!-- ![Retention Policy Management](docs/screenshots/retention-policy.png) -->` *(Placeholder)*
- **Personal Data Record Management:** `<!-- ![Personal Data Record Management](docs/screenshots/personal-data-record.png) -->` *(Placeholder)*
- **Unit Test Results:** `<!-- ![Unit Test Results](docs/screenshots/unit-tests.png) -->` *(Placeholder)*

---


## Conclusion

The **Data Privacy and Consent Management System** demonstrates how organizations can replace error-prone spreadsheets with a structured, database-backed application to manage customer data principals, consent lifecycles, processing permissions, 30-day rights requests, and legal-retention-aware data erasure. Developing the system using **C#**, **.NET**, **Microsoft SQL Server (ADO.NET)**, **NUnit**, **Moq**, and **Coverlet** reinforced clean layered architecture, separation of concerns, defensive validation, and maintainable unit testing.
