# Campus Events Management System (CEMS)
Course Project #1 — ASP.NET Core MVC, Razor and project-owned CSS.

## Local setup

Prerequisites are the .NET 10 SDK, Git, SQL Server 2025 LocalDB, and the EF Core 10 CLI. From the solution root in PowerShell:

```powershell
sqllocaldb start MSSQLLocalDB
dotnet restore
dotnet build --no-restore
dotnet test --no-build
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/CampusEvents --no-build
dotnet run --project src/CampusEvents --no-build --launch-profile https
```

Before starting Development, set `SeedAccounts:Administrator:Email`, `SeedAccounts:Administrator:Password`, `SeedAccounts:Organizer:Email`, and `SeedAccounts:Organizer:Password` in Secret Manager for `src/CampusEvents`. Use distinct fictional accounts and unique passwords. If needed, trust the local HTTPS development certificate with `dotnet dev-certs https --trust`.

Open the printed HTTPS URL at `/Events`. Development startup adds missing fictional sample records and provisions the two classroom roles. The catalog lists future Published events by start time and ID. Its search, Category filter, and pagination run on SQL Server. The Development host used for verification was UTC−04:00.

Development configures the application clock to `America/La_Paz` for local exercises. Production requires an explicit `ApplicationTime__Zone` and protected `ConnectionStrings__DefaultConnection`. Configure Production only once the course time policy and hosting settings are approved.

Tests create and clean up separate migration-backed LocalDB databases. To use another authorized SQL Server test instance, set `CEMS_TEST_SQLSERVER` to a connection string targeting `master` with permission to create and drop test databases. Keep any credentials in local environment configuration.

See [RTM.MD](RTM.MD) for verification evidence and [PROGRESS.md](PROGRESS.md) for the course checkpoints.

## Release and operations

Run `dotnet build -c Release` and `dotnet test -c Release --no-build` before packaging. The reusable [CI workflow](.github/workflows/cems-ci.yml) runs the LocalDB suite and packages a Release ZIP and SHA-256 only after the test step succeeds.

- [Production readiness](docs/Production-Readiness.md)
- [Operations SOP](docs/Operations-SOP.md)
- [Recovery and incident response](docs/Recovery-and-Incident-Response.md)
- [Lesson 10 Azure handoff](docs/Lesson-10-Handoff.md)
- [Demonstration checklist](docs/Demonstration-Checklist.md)

The gated Azure workflow is prepared locally. A live URL and hosted CI/CD run will be recorded here after an approved deployment and successful smoke check.

The local remediation branch is `final-remediation-02`. The workflows use `main` as the integration branch and restrict deployment to `main`. Promotion requires owner approval and review of the changes before integrating into `main`.

The local Release from `0dfffcb018df16233a5137fff0d61eac8dd04f07` passed all 137 SQL Server tests. The ZIP and its SHA-256 are in `artifacts/second-remediation`. See [SECOND-REMEDIATION.md](SECOND-REMEDIATION.md) for the artifact digest, HTTPS evidence, visual checks and pending hosted verification.
