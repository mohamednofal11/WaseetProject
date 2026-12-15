<div align="center">

# 🏠 Waseet (وسيط)

**A real-estate marketplace for Sadat City, Egypt, connecting property owners, brokers, and real-estate offices with people looking for a home.**

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-9.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Language](https://img.shields.io/badge/UI-Arabic_(RTL)-green)

[![Live Demo](https://img.shields.io/badge/Live_Demo-waseetcity.runasp.net-2ea44f?logo=googlechrome&logoColor=white)](https://waseetcity.runasp.net)

</div>

---

## Table of Contents

- [Overview](#overview)
- [Live Demo](#live-demo)
- [Screenshots](#screenshots)
- [Features](#features)
- [User Roles](#user-roles)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Project Structure](#project-structure)
- [Offices & Employees Module](#offices--employees-module)
- [Security](#security)
- [Roadmap](#roadmap)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)

---

## Overview

Waseet lets people list, search, and manage properties for sale or rent in Sadat City. Individual owners, independent brokers, and full real-estate **offices with their own staff** can all publish listings, and visitors can browse by area, type, price, and more, save favourites, and contact advertisers.

The interface is fully **Arabic (right-to-left)**. All data comes from the database; the application ships with **no demo accounts or fake listings**.

## Live Demo

The platform is deployed and running at **[waseetcity.runasp.net](https://waseetcity.runasp.net)** (hosted on MonsterASP.NET).

Deployment steps are documented in [`DEPLOY_MONSTERASP.md`](DEPLOY_MONSTERASP.md).

## Screenshots

<table>
  <tr>
    <td align="center"><b>Home</b><br><img src="docs/01-home.png" width="420"></td>
    <td align="center"><b>Property types</b><br><img src="docs/03-property-types.png" width="420"></td>
  </tr>
  <tr>
    <td align="center"><b>Search & filters</b><br><img src="docs/04-search-results.png" width="420"></td>
    <td align="center"><b>Admin dashboard</b><br><img src="docs/02-admin-dashboard.png" width="420"></td>
  </tr>
  <tr>
    <td align="center"><b>Office dashboard</b><br><img src="docs/05-office-dashboard.png" width="420"></td>
    <td align="center"><b>Office employees</b><br><img src="docs/06-office-employees.png" width="420"></td>
  </tr>
  <tr>
    <td align="center" colspan="2"><b>Owner payments</b><br><img src="docs/07-owner-payments.png" width="420"></td>
  </tr>
</table>

## Features

### For visitors and seekers
- Browse and search properties with filters (listing type, property type, area, price, size, rooms, finishing)
- Property details page with image gallery, location, related properties, and advertiser info
- Advertiser profile pages
- Save properties to **Favourites**
- Offices appear with their **company name and logo** on listings

### For owners, brokers, and offices
- Add, edit, and delete listings with up to **6 images** per property
- Listings are **sent for admin review** before they are published
- Personal dashboard with the status and view count of every listing
- Messages and conversations, purchases, and payments pages

### For real-estate offices (agency accounts)
- Manage **office profile and logo**
- **Invite employees** (account is created directly, no email flow needed)
- Per-employee **permissions**: View, Add, Edit, Manage
- **Assign listings to employees** and re-assign them later, with full assignment history
- Suspend or reactivate employees

### For administrators
- Admin dashboard with live counters for users, listings, and items awaiting review
- Review and approve new listings and **edits to existing listings**
- Manage all listings, users, and real-estate offices
- Handle **verification requests**, **reports**, payments, and contact messages
- Notifications for new activity

### Platform
- **78 Sadat City areas** (districts, neighbourhoods, industrial zones) seeded out of the box
- Secure image uploads validated by **file content** (not by file name)
- Login attempt tracking, CSRF protection on all forms

## User Roles

| Role | Registers by | Can publish | Description |
|------|--------------|:-----------:|-------------|
| **Seeker** | Self-registration | ❌ | Searches properties, saves favourites |
| **Owner** | Self-registration | ✅ | Lists their own properties |
| **Broker** | Self-registration | ✅ | Independent broker with a professional profile |
| **Agency** | Self-registration | ✅ | Real-estate office: manages company data, employees, and assignments |
| **Agent** | Invited by an agency | ➖ | Office employee, works inside the office within granted permissions |
| **Admin** | Created via configuration | ➖ | Moderates listings, users, offices, verification requests, and reports |

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 9 MVC (Razor views) |
| ORM | Entity Framework Core 9 (Code First, Migrations) |
| Database | Microsoft SQL Server (Express / LocalDB / full) |
| Auth | Cookie authentication, policy-based authorization |
| Passwords | ASP.NET Core Identity password hasher |
| Frontend | Razor + vanilla CSS and JavaScript (design tokens, RTL) |

## Architecture

Three-layer solution with a clear dependency direction (`PL → BLL → DAL`):

```mermaid
flowchart LR
    PL["WaseetProject (PL)<br/>Controllers · Views · Security · Storage"] --> BLL["WaseetProject.BLL<br/>Services · ViewModels · Mapping"]
    BLL --> DAL["WaseetProject.DAL<br/>Entities · DbContext · Repositories · Migrations"]
    DAL --> DB[(SQL Server)]
```

- **DAL**: entities, `WaseetDbContext`, repositories, EF Core migrations.
- **BLL**: business logic in services, view models, mapping, and result/error types.
- **PL**: MVC controllers, Razor views, authorization policies, and file storage.

## Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (Express, LocalDB, or a full instance)
- Rider, Visual Studio 2022+, or VS Code

### Run locally (for developers)

```bash
git clone https://github.com/mohamednofal11/WaseetProject.git
cd WaseetProject

dotnet restore
dotnet run --project WaseetProject/WaseetProject.PL.csproj --launch-profile https
```

Then open **https://localhost:7063**.

On first run the application automatically:
1. Creates the database and applies all migrations
2. Seeds the base data: roles, property categories and types, and Sadat City areas

### Create the first admin (optional)

```bash
cd WaseetProject
dotnet user-secrets set "Admin:Email" "you@example.com"
dotnet user-secrets set "Admin:Password" "a-strong-password-of-10-characters-or-more"
```

The admin account is created on the next start if no admin exists in the database.

## Configuration

The connection string lives in `WaseetProject/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=WaseetProject;Trusted_Connection=True;TrustServerCertificate=True"
}
```

For LocalDB:

```
Server=(localdb)\MSSQLLocalDB;Database=WaseetProject;Trusted_Connection=True;TrustServerCertificate=True
```

> **Never commit real credentials.** Use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) or environment variables for anything sensitive.

### Database migrations

```bash
# add a migration
dotnet ef migrations add <Name> --project WaseetProject.DAL --startup-project WaseetProject

# apply manually (the app also applies them on startup)
dotnet ef database update --project WaseetProject.DAL --startup-project WaseetProject
```

## Project Structure

```
WaseetProject.slnx
├── WaseetProject.DAL/          Data access layer
│   ├── Entities/               User, Property, Area, Company, BrokerProfile, PropertyAssignment, ...
│   ├── Configurations/         EF Core entity configurations
│   ├── Contexts/               WaseetDbContext
│   ├── Repository/             Repository interfaces and implementations
│   └── Migrations/
├── WaseetProject.BLL/          Business logic layer
│   ├── Services/               Auth, Owner, Seeker, Employee, OfficeAccess, Admin, ...
│   ├── ViewModels/
│   ├── Mapping/
│   └── Common/                 Role names, PropertyScope, service results
├── WaseetProject/              Presentation layer (ASP.NET Core MVC)
│   ├── Controllers/
│   ├── Views/
│   ├── Security/               Policies, role home routes, site navigation
│   ├── Storage/                Image storage and content validation
│   ├── Data/                   DbSeeder
│   └── wwwroot/                CSS, JS, uploads
└── docs/                       Additional documentation
```

## Offices & Employees Module

An agency (real-estate office) can build a team and control who does what.

**Ownership model.** The office owner is a user with the `agency` role whose `BrokerProfile` points to a company. Employees are `agent` users whose `BrokerProfile` points to the **same company**. Listings created by an employee are stored under the office owner and assigned to that employee.

**Permissions** (flags, stored on the employee's profile):

| Permission | Allows |
|------------|--------|
| `View` | See the listings assigned to them |
| `Add` | Create listings (implies View) |
| `Edit` | Edit assigned listings (implies View) |
| `Manage` | Everything above, on **all** office listings, including delete |

Employee management, listing assignment, and company data stay **agency-only**.

**Assignment history.** Assignments are stored in a `PropertyAssignment` table (`AssignedAt` / `EndedAt`). A filtered unique index guarantees a listing has at most one *current* assignee. Re-assigning closes the previous record and opens a new one inside a transaction.

**Two independent switches.** `User.IsActive` is controlled by the platform admin; `BrokerProfile.IsMembershipActive` is controlled by the office. An office cannot override an admin suspension.

**Isolation.** Every employee operation is scoped by the office's company, so one office can never see or modify another office's staff or listings.

Full details: [`docs/OFFICE_EMPLOYEES.md`](docs/OFFICE_EMPLOYEES.md)

## Security

- Passwords hashed with the ASP.NET Core Identity hasher
- Anti-forgery validation on all state-changing requests
- Policy-based authorization (`AdminOnly`, `AgencyOnly`, `Publisher`, `ListingsAccess`, ...)
- Image uploads checked by **magic bytes** (JPEG, PNG, WEBP only) with size limits, files stored under generated names
- Login attempt throttling
- Office data isolation by company scope

## Roadmap

- [ ] Email invitation flow for employees
- [ ] Separate contact details per employee on listings
- [ ] Automated tests
- [ ] CI pipeline

## Troubleshooting

| Problem | Fix |
|---------|-----|
| `Cannot open database` | SQL Server is not running, or the connection string is wrong |
| Home page says it could not load properties | Database unreachable; check the console output under `Startup` |
| `MSB3027` / file locked by `WaseetProject.PL` on build | A previous instance is still running. Stop it, or run `taskkill /IM WaseetProject.PL.exe /F`, then rebuild |
| `ERR_CONNECTION_REFUSED` on localhost | The server is not running. Start it and wait for `Now listening on` |
| Favourites do not save | You must be logged in, and the site must be opened from the server |

## Contributing

1. Fork the repository and create a feature branch: `git checkout -b feature/my-feature`
2. Keep changes small and follow the existing layering (PL → BLL → DAL)
3. Make sure `dotnet build` passes with no new errors
4. Open a pull request describing what changed and why

---

<div align="center">

Built with ❤️ for Sadat City

</div>
