# Automobile Rental Management System

**A four-tier Windows desktop application for automobile rental agency operations and credit card information management.**

Developed by **Shahariar Fahim** · City Tech, The City University of New York · Software Development with .NET

[Desktop setup](#run-the-windows-desktop-application) · [Architecture](#system-architecture) · [Database integration](#database-integration) · [Web application source](docs/index.html) · [Architecture showcase & charts](docs/architecture.html)

**[Launch the web edition](https://shahariarfahimdev.github.io/Automobile-Rental-Management-System/)** — a browser version of the exact four-form desktop workflow and layout. Uses a separate synthetic relational fixture, not the real SQL Server database.

> The Windows Forms application is the real database-connected implementation. The browser edition reproduces the four Windows Forms screens and their implemented behavior using synthetic records and browser-local printer storage. It does not connect to a live database. It is not a payment-processing service.

## System overview

The application demonstrates how a desktop client communicates with business objects, a dedicated data access layer, and a relational database. Its first implemented feature is the credit card information search workflow: retrieve an existing training record, display its related company and bank information, clear results, and append a simulated print record to a local file.

| 4 architecture tiers | 3 Visual Studio projects | 4 Windows Forms | 5 tables in the search query |
| :---: | :---: | :---: | :---: |
| Presentation → Database | Client, Business, Data Access | Welcome → Search | Record + four reference tables |

## Technology stack

| Component | Technology |
| --- | --- |
| Desktop interface | Windows Forms, C#, .NET 10 |
| Development environment | Visual Studio 2026, .NET desktop development workload |
| Database | Microsoft SQL Server Express |
| Data connectivity | ADO.NET with Microsoft.Data.SqlClient 8.0.0 |
| Security maintenance | Microsoft.Bcl.Cryptography 10.0.16 (addresses the reported 10.0.15 advisory) |
| Architecture | Four-tier separation; factory, data access object, data transfer object |
| Simulated printing | Local append-only text output |
| Web demonstration | HTML, CSS, JavaScript with synthetic records |

## System architecture

```mermaid
flowchart TB
    UI["Presentation Layer<br/>Windows Forms desktop client"]
    BO["Business Object Layer<br/>CreditCard.Load and Print"]
    DAL["Data Access Layer<br/>Factory → Data Access Object"]
    DB[("Database Layer<br/>Microsoft SQL Server Express")]
    PR["Simulated local printer<br/>Network_Printer.txt"]
    UI -->|"Search request"| BO
    BO -->|"Select source and retrieve record"| DAL
    DAL <-->|"Parameterized SQL query / result"| DB
    DAL -->|"Data Transfer Object"| BO
    BO -->|"Display fields"| UI
    BO -->|"Append record"| PR
```

| Tier | Project / service | Responsibility |
| --- | --- | --- |
| Presentation | `ARMSWinDesktopClient` | Four editable Windows Forms, navigation and user input |
| Business object | `ARMSBOLayer` | Credit card object, load operation, print behavior and property mapping |
| Data access | `ARMSDALayer` | SQL Server factory, DAO interface, DTO, parameterized ADO.NET command |
| Database | SQL Server / `EZRentalDB` | Relational tables and trusted local connection |

The original Visual Studio project and class names remain intact so the academic solution builds with the required naming convention.

### Navigation

```mermaid
flowchart LR
    A["Welcome screen"] --> B["Enterprise Resource Planning portal"]
    B --> C["Credit Card Management portal"]
    C --> D["Credit Card Search"]
    D -->|"Exit"| C
    C -->|"Exit"| B
    B -->|"Exit"| A
```

## Database integration

The original project expects an existing educational database called `EZRentalDB`. It uses Windows integrated authentication, not embedded database passwords.

The search combines the credit card record with four reference tables so the interface displays readable company and bank names rather than only foreign-key codes.

```mermaid
erDiagram
    CREDITCARDPROCESSINGMERCHANTSERVICECOMPANY ||--o{ CREDITCARD : processes
    CREDITCARDNETWORKCOMPANY ||--o{ CREDITCARD : provides_network
    CREDITCARDISSUINGBANK ||--o{ CREDITCARD : issues
    CREDITCARDCORPORATEMERCHANTBANK ||--o{ CREDITCARD : merchant_bank
    CREDITCARD {
        varchar CreditCardNumber PK
        varchar CreditCardOwnerName
        tinyint CreditCardProcessingMerchantServiceCompanyCode FK
        tinyint CreditCardNetworkCompanyCode FK
        tinyint CreditCardIssuingBankCode FK
        tinyint CreditCardCorporateMerchantBankCode FK
        date ExpDate
        decimal CreditCardLimit
        decimal CreditCardAvailableCredit
        bit ActivationStatus
    }
```

*Diagram covers the five tables accessed by the current lookup, not all possible rental agency tables.*

### Request lifecycle

```mermaid
sequenceDiagram
    actor User
    participant Form as Search Form
    participant BO as CreditCard Business Object
    participant Factory as SQL Server Data Access Factory
    participant DAO as Credit Card Data Access Object
    participant DB as SQL Server
    User->>Form: Enter training record identifier
    Form->>BO: Load(key)
    BO->>Factory: GetDataSourceDAOFactory(SQLSERVER)
    Factory-->>BO: SQL Server factory
    BO->>DAO: GetRecordByID(key)
    DAO->>DB: SELECT ... WHERE CreditCardNumber = @CreditCardNumber
    DB-->>DAO: Matching row or no row
    DAO-->>BO: Data Transfer Object or null
    BO-->>Form: Loaded status and properties
    Form-->>User: Display result or not-found message
```

The DAO explicitly maps 20 selected columns to a transfer object; the form displays 16 result fields. The code handles nullable Address Line 2 and converts the DTO's date representation to the business object's date type.

## Feature scope and validation

| Capability | Sprint 1 scope |
| --- | --- |
| Windows Forms navigation | Implemented |
| SQL Server search by training record identifier | Implemented |
| Display related merchant, network and bank data | Implemented |
| Append record to simulated printer | Implemented |
| Clear and Exit | Implemented |
| Missing record / empty input message | Implemented |
| Registration, modification, deletion and listing | Planned, not implemented |
| Rental checkout, real payment processing | Outside current scope |

The desktop application was built and exercised on Windows with the academic SQL Server database. Manual testing covered navigation, search, print and validation, as reported by the project developer. This is not a claim of an independent security audit or production readiness.

## Run the Windows desktop application

### Requirements

- Windows with Visual Studio 2026 and the .NET desktop development workload.
- .NET 10 SDK and NuGet access.
- SQL Server Express and SQL Server Management Studio.
- An authorized classroom database or the isolated synthetic fixture below.

### Option A — use the existing classroom database

1. Clone or download this repository.
2. Open `ARMS.sln` in Visual Studio.
3. Verify SQL Server is running and the classroom database `EZRentalDB` exists.
4. Inspect `ARMSDALayer/SQLServerDAOFactory.cs`. The default connection uses `.\SQLExpress`, `EZRentalDB` and Windows Authentication. Adjust the server only if needed.
5. Select `ARMSWinDesktopClient` as the startup project.
6. Restore packages, then build and run.

### Option B — isolated synthetic database for a portfolio demonstration

The included [synthetic database setup](database/portfolio-demo.sql) creates a disposable **AutomobileRentalPortfolioDemo** database with five tables needed by the current query and three fabricated identifiers. It refuses to overwrite an existing database.

1. Review and run the script in SQL Server Management Studio against your local development instance.
2. In a **local copy only**, edit the existing connection string's catalog to `AutomobileRentalPortfolioDemo`. Keep Windows integrated authentication.
3. Build and run the desktop solution, then search for `DEMO-1001`, `DEMO-1002` or `DEMO-1003`.
4. Restore the original catalog before using the academic database.

The fixture is not the original classroom database, and never contains real payment-card numbers or personal data.

### Command line

From the repository root in a Windows terminal:

```powershell
dotnet restore ARMS.sln
dotnet build ARMS.sln
dotnet run --project ARMSWinDesktopClient
dotnet list ARMS.sln package --include-transitive --vulnerable
```

### Test checklist

| Test | Expected result |
| --- | --- |
| Search `DEMO-1001` (fixture) | A record and the linked company/bank names |
| Search `DEMO-1003` (fixture) | A second record with a different status |
| Search `DEMO-NOT-FOUND` | Not-found message and cleared data |
| Empty search | Not-found message |
| Print a loaded synthetic record twice | Two appended records in the local file |
| Print without a loaded record | No-data-to-print message |
| Clear | All fields reset |
| Exit from each form | Returns to the previous screen; welcome Exit closes app |

The simulated printer file is created alongside the desktop executable:
`ARMSWinDesktopClient/bin/Debug/net10.0-windows/Network_Printer.txt`.

## Security and data handling

- The query parameter binds the identifier rather than concatenating user input into SQL.
- Windows Authentication avoids hardcoded passwords.
- The classroom connection trusts the local server certificate; production deployments need validated TLS and proper certificate configuration.
- The desktop UI and print function expose full record fields by design for this **training exercise**. Use synthetic data exclusively. Production payment software requires masking, authorization, encryption, audit controls and applicable compliance measures.
- No database backups, payment data, generated print files, secrets or credentials should be published.
- The pin to Microsoft.Bcl.Cryptography 10.0.16 addresses the previously reported package advisory; repeat the NuGet audit after restoring packages. A dependency patch is not a complete security assessment.

## Web edition

The web edition follows the desktop application's original peach welcome form, cyan enterprise resource planning portal, thistle credit card portal and thistle search form. Start from the welcome screen and navigate to Credit Card Search. Click a synthetic identifier beneath the application window or enter `DEMO-1001`, `DEMO-1002` or `DEMO-1003`, then click Search. Print appends the synthetic record to browser-local storage; the separate printer viewer can download `Network_Printer.txt`. Unimplemented desktop buttons remain unimplemented. The web edition does not expose the Windows desktop or SQL Server runtime.

## Project layout

```text
Automobile Rental Management System
├── ARMS.sln
├── ARMSWinDesktopClient/   # Presentation
├── ARMSBOLayer/            # Business object
├── ARMSDALayer/            # Data access
├── database/
│   └── portfolio-demo.sql # Independent synthetic training fixture
└── docs/
    ├── index.html         # Four-screen Windows Forms web edition
    └── architecture.html  # Portfolio architecture & database charts
```

## Acknowledgments

Academic project for CST4708, Software Development with .NET Framework, at New York City College of Technology. Based on course architecture, instructor-provided templates and previous homework; implementation, integration, testing and documentation included AI-assisted development. This repository is an educational portfolio project, not an official commercial automobile rental product.

**Shahariar Fahim** · [GitHub profile](https://github.com/shahariarfahimdev)
