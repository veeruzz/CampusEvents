# Campus Events Management System (CEMS)
Course Project #1 — ASP.NET Core MVC, Razor and project-owned CSS.

## Local setup

Install Git, a .NET 10 SDK providing ASP.NET Core 10.0.16 or later, and SQL Server 2025 Express LocalDB. Use the EF Core 10.0.16 CLI for the migration command. To rehearse from a clean local copy, clone the repository outside OneDrive and run the remaining commands from that clone.

```powershell
$source = git rev-parse --show-toplevel
$clone = Join-Path $env:TEMP ('cems-readme-' + [guid]::NewGuid().ToString('N'))
git clone --branch final-remediation-02 -- "$source" "$clone"
Set-Location "$clone"
dotnet --list-runtimes
$efTools = Join-Path $clone '.cems-tools'
dotnet tool install --tool-path $efTools dotnet-ef --version 10.0.16
sqllocaldb start MSSQLLocalDB
dotnet restore CampusEvents.slnx
dotnet build CampusEvents.slnx --no-restore
$env:CEMS_TEST_SQLSERVER = 'Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True'
dotnet test tests/CampusEvents.Tests/CampusEvents.Tests.csproj --no-build --no-restore
Remove-Item Env:CEMS_TEST_SQLSERVER
```

Use a fresh Development catalog and fictional seed accounts. The following variables apply to this PowerShell process and its children. Generate separate unique classroom passwords when prompted.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$catalog = 'CemsLocal_' + [guid]::NewGuid().ToString('N')
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=$catalog;Integrated Security=True;TrustServerCertificate=True"
$env:SeedAccounts__Administrator__Email = 'administrator@example.test'
$env:SeedAccounts__Organizer__Email = 'organizer@example.test'
$env:SeedAccounts__Administrator__Password = (Get-Credential -UserName 'administrator@example.test' -Message 'Enter the fictional Administrator password').GetNetworkCredential().Password
$env:SeedAccounts__Organizer__Password = (Get-Credential -UserName 'organizer@example.test' -Message 'Enter the fictional Organizer password').GetNetworkCredential().Password
& (Join-Path $efTools 'dotnet-ef.exe') database update --project src/CampusEvents --no-build
dotnet dev-certs https --check --trust
dotnet run --project src/CampusEvents --no-build --launch-profile https
```

Run `dotnet dev-certs https --trust` if the certificate check fails. If port 7080 or 5080 is occupied, use `--no-launch-profile -- --urls https://localhost:7180` in place of `--launch-profile https`. Stop your app with Ctrl+C and close the setup shell to end the process-scoped configuration. For reusable settings, use `dotnet user-secrets set 'SeedAccounts:Administrator:Email' 'administrator@example.test' --project src/CampusEvents` with the corresponding colon-delimited keys and values. Store credentials outside Git.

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

The production catalog is available at [cems-veeruzz.azurewebsites.net/Events](https://cems-veeruzz.azurewebsites.net/Events). The first deployment from `main` passed CI, authenticated to Azure via OIDC, and verified the catalog over HTTPS. [GitHub Actions run](https://github.com/veeruzz/CampusEvents/actions/runs/48837200272)

The local checkout uses `final-remediation-02`. The workflows expect an approved integration branch named `main` for pull request CI and promotion. See the Azure handoff for branch integration, environment approval, migration and smoke-test steps.

The definitive local Release was built from a clean clone of `ef7eac35484159d193ddc67855d09fd4e327d7d1`. Debug and Release each passed 147 SQL Server cases. The tested package is `artifacts/definitive-remediation/cems-release-ef7eac3.zip` with SHA-256 `63CD26782F8540A3263745C290A2E52CB1601FEAE79B1BB2D32247C957C5B7C2`. The extracted package passed the local HTTPS catalog check. See [Definitive remediation](docs/Definitive-Remediation.md) for the evidence and hosted delivery requirements.
