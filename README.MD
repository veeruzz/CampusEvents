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
dotnet run --project src/CampusEvents --no-build --launch-profile http
```

Open `http://localhost:5080/Events`. Development startup adds missing fictional sample records. The catalog lists future Published events by start time and ID. Follow a title to see its category, schedule, organizer, and configured capacity. The host uses local time for catalog eligibility. The Development host used for this checkpoint was UTC−04:00.

Tests create and clean up separate migration-backed LocalDB databases. To use another authorized SQL Server test instance, set `CEMS_TEST_SQLSERVER` to a connection string targeting `master` with permission to create and drop test databases. Keep any credentials in local environment configuration.

See [RTM.MD](RTM.MD) for verification evidence and [PROGRESS.md](PROGRESS.md) for the course checkpoints.
