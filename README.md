# DVLD: Driving License Management System

A Windows desktop application for managing driver licensing: people, applications, tests, licenses, renewals, detention and international licenses.

Built with C# (.NET Framework, Windows Forms) and SQL Server, using a 3-tier architecture.

## Origin

This is the full real project from the ProgrammingAdvices roadmap by Dr. Mohammed Abu-Hadhoud (course 19, Full Real Project - DVLD). I built it while studying that course, following its design and requirements. It is a learning project, not a commercial product.

## What it covers

- People and users management, with login and permissions
- Application types, test types and license classes
- Local driving license applications
- Test appointments and test results (vision, written, street)
- Issuing licenses, renewals and replacements for lost or damaged ones
- Detaining and releasing licenses
- International driving licenses
- Password hashing and symmetric encryption helpers

## Architecture

```
DVLD11/
  DVLD11_PresentationLayer/   Windows Forms screens and user controls
  DVLD11_BusinessLayer/       business rules (cls*B classes)
  DVLD11_DataAccessLayer/     SQL Server access (cls*DA classes)
```

Each layer only talks to the next one down. The connection string is read from `App.config` (`DefaultConnection`).

## What I practiced

- Separating presentation, business and data access code
- ADO.NET with SQL Server
- Reusable user controls across many forms
- Validation and basic security (hashing, encryption)

## Getting started

1. Clone the repo.
2. Create the SQL Server database used by the course and update `DefaultConnection` in `App.config` for your machine.
3. Open the solution in Visual Studio, restore packages and run.

## Author

Ahmad AbdulRahim. Built while studying with ProgrammingAdvices.
