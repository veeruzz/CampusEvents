# Campus Events Management System (CEMS)
Course Project #1 — ASP.NET Core MVC, Razor and project-owned CSS.

## Lesson 01 — source draft, verification pending
Prerequisites: .NET 10 SDK and Git. From the solution root:
```sh
dotnet restore
dotnet build
dotnet test
dotnet run --project src/CampusEvents
```
Open the printed URL; inspect Home, Privacy and Events. The Events preview should display Student Research Showcase at Student Center. Verify navigation and keyboard focus at narrow and desktop widths. For HTTPS run `dotnet dev-certs https --trust` and use `--launch-profile https`.

No build or test has been executed in the authoring environment (SDK absent). Do not label this checkpoint verified until actual results are recorded. Database, identity, remaining workflows and deployment are not implemented. No live URL yet.
