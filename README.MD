# Campus Events Management System (CEMS)
Course Project #1 — ASP.NET Core MVC, Razor and project-owned CSS.

## Lesson 01 — MVC checkpoint
Prerequisites: .NET 10 SDK and Git. From the solution root:
```sh
dotnet restore
dotnet build
dotnet test
dotnet run --project src/CampusEvents
```
Open the printed URL; inspect Home, Privacy and Events. The Events preview should display Student Research Showcase at Student Center. Verify navigation and keyboard focus at narrow and desktop widths. For HTTPS run `dotnet dev-certs https --trust` and use `--launch-profile https`.

Verified with .NET SDK 10.0.404 and Edge. See [RTM.MD](RTM.MD) for the build, test, HTTP and browser observations. [PROGRESS.md](PROGRESS.md) tracks the remaining lessons and deployment.
