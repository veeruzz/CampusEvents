# Requirements traceability matrix — working draft

SRS v1.4.0 identifies CR-005 as proposed. Confirm approval with the instructor before claiming full conformance.

| Requirement | Status | Evidence |
|---|---|---|
| AC-008 | PENDING | Not verified |
| AC-010 | PENDING | Not verified |
| AC-013 | PENDING | Not verified |
| BR-AUT-001 | PENDING | Not verified |
| BR-AUT-002 | PENDING | Not verified |
| BR-AUT-003 | PENDING | Not verified |
| BR-AUT-004 | PENDING | Not verified |
| BR-CAT-001 | PENDING | Not verified |
| BR-CAT-002 | VERIFIED (Lesson 02 schema) | Applied SQL Server foreign key uses NO_ACTION for category deletion. |
| BR-EVT-001 | PARTIAL | SQL Server migration enables the chronological date constraint. Form validation remains pending. |
| BR-EVT-002 | PENDING | Not verified |
| BR-EVT-003 | PARTIAL | SQL Server rejected capacity zero. Organizer workflows remain pending. |
| BR-EVT-004 | PARTIAL | Applied SQL Server foreign key links Events to Categories. Organizer workflows remain pending. |
| BR-EVT-005 | VERIFIED (Lesson 02 catalog) | Fixed-clock relational regression and Edge confirmed Published future-start eligibility. |
| BR-EVT-006 | PENDING | Not verified |
| BR-EVT-007 | PENDING | Not verified |
| BR-EVT-008 | PENDING | Not verified |
| BR-EVT-009 | PENDING | Not verified |
| BR-EVT-010 | PENDING | Not verified |
| BR-REG-001 | PENDING | Not verified |
| BR-REG-002 | PENDING | Not verified |
| BR-REG-003 | PENDING | Not verified |
| BR-REG-004 | PENDING | Not verified |
| BR-REG-005 | PENDING | Not verified |
| BR-REG-006 | PENDING | Not verified |
| FR-ACC-001 | PENDING | Not verified |
| FR-ACC-002 | PENDING | Not verified |
| FR-ACC-003 | PENDING | Not verified |
| FR-ACC-004 | PENDING | Not verified |
| FR-ACC-005 | PENDING | Not verified |
| FR-ACC-006 | PENDING | Not verified |
| FR-ACC-007 | PENDING | Not verified |
| FR-ADM-001 | PENDING | Not verified |
| FR-ADM-002 | PENDING | Not verified |
| FR-ADM-003 | PENDING | Not verified |
| FR-ADM-004 | PENDING | Not verified |
| FR-ADM-005 | PENDING | Not verified |
| FR-ADM-006 | PENDING | Not verified |
| FR-ADM-007 | PENDING | Not verified |
| FR-EVT-001 | PENDING | Not verified |
| FR-EVT-002 | PENDING | Not verified |
| FR-EVT-003 | PENDING | Not verified |
| FR-EVT-004 | PENDING | Not verified |
| FR-EVT-005 | PENDING | Not verified |
| FR-EVT-006 | PENDING | Not verified |
| FR-EVT-007 | PENDING | Not verified |
| FR-EVT-008 | PENDING | Not verified |
| FR-EVT-009 | PENDING | Not verified |
| FR-EVT-010 | PENDING | Not verified |
| FR-EVT-011 | PENDING | Not verified |
| FR-REG-001 | PENDING | Not verified |
| FR-REG-002 | PENDING | Not verified |
| FR-REG-003 | PENDING | Not verified |
| FR-REG-004 | PENDING | Not verified |
| FR-REG-005 | PENDING | Not verified |
| FR-REG-006 | PENDING | Not verified |
| FR-REG-007 | PENDING | Not verified |
| FR-REG-008 | PENDING | Not verified |
| FR-REG-009 | PENDING | Not verified |
| FR-REG-010 | PENDING | Not verified |
| FR-SRH-001 | VERIFIED | SQL Server catalog regression and Edge confirmed Published future-start eligibility. |
| FR-SRH-002 | VERIFIED | SQL Server regression confirmed chronological ordering and the ID tie-breaker. Edge confirmed the seed chronology. |
| FR-SRH-003 | VERIFIED (Lesson 02 public Details) | SQL Server test loaded Category and Organizer. Edge returned 200 for Published IDs 1–3 and 6, and 404 for Draft ID 4 and missing ID 999999. |
| FR-SRH-004 | PARTIAL | Browser confirmed event fields and configured capacity. Active-registration availability remains pending. |
| FR-SRH-005 | PENDING | Not verified |
| FR-SRH-006 | PENDING | Not verified |
| FR-SRH-007 | PENDING | Not verified |
| FR-SRH-008 | DEFERRED | Cancelled ID 5 returned 404 under the Lesson 02 Published-only contract. |
| FR-SRH-009 | PENDING | Not verified |
| NFR-USA-004 | PENDING | Not verified |
| UC-001 | PARTIAL | Public catalog and Details verified. Search, filters, pagination, and registration availability remain pending. |
| UC-002 | PENDING | Not verified |
| UC-003 | PENDING | Not verified |
| UC-004 | PENDING | Not verified |
| UC-005 | PENDING | Not verified |
| UC-006 | PENDING | Not verified |
| UC-007 | PENDING | Not verified |
| UC-008 | PENDING | Not verified |

## Lesson 01 evidence (2026-12-07)

| SRS reference | Status | Observed evidence |
|---|---|---|
| §3.1–3.2 | PARTIAL | .NET SDK 10.0.404 restore succeeded. Build succeeded with 0 warnings and 0 errors. `Index_ReturnsViewWithExpectedTemporaryTitle` passed (1 total, 0 failed, 0 skipped). |
| §9.2 | VERIFIED (Lesson 01 scope) | Kestrel and `curl.exe`: `/`, `/Events` and `/Home/Privacy` returned 200 `text/html; charset=utf-8`. `/css/site.css` returned 200 `text/css`. `/Events/NoSuchAction` returned 404. Edge rendered the Events preview with heading hierarchy, navigation and footer. Browser input verified Tab, Shift+Tab, visible focus and Enter on Events. Shared links reached Privacy and Home. Home loaded its stylesheet and fit at 1280 and 390 CSS pixels. Events fit at 390 CSS pixels. Application logs confirmed `EventsController` handled the request. |

`/Home/Privacy` resolved through the conventional route to `HomeController.Privacy()`, `Views/Home/Privacy.cshtml` and `_Layout.cshtml`, returning a 200 HTML document. For the contract exercise, temporarily declaring `@model int` produced an HTTP 500 and a logged `System.InvalidOperationException` identifying the string/int mismatch. Restored `@model string`. An intentionally incorrect expected test title produced the expected `Assert.Equal()` failure. Restored the assertion and reran the suite successfully.

MSBuild ran with `-m:1 --disable-build-servers` and the build used `-p:UseSharedCompilation=false` in the restricted environment. The first restricted HTTP run needed `--Logging:EventLog:LogLevel:Default=None` because Windows denied writes to the event log. A subsequent run outside that restriction, using `dotnet run --project src/CampusEvents --no-build --launch-profile http` with default logging, started successfully on `http://localhost:5080`.

## Lesson 02 preliminary evidence (2026-12-07)

- The SQL Server migration `20261207055359_InitialCemsCatalog` applied successfully. Its execution log showed two foreign keys, both using `ON DELETE NO ACTION`, and check constraints for positive capacity and chronological event dates.
- The three tests passed on isolated migrated LocalDB databases. They verified catalog eligibility and order, 404 for Draft or missing IDs, and Published Details with materialized Category and Organizer.
- Local HTTP evidence showed `/Events` returned 200 with Library Research Night, Career Networking Lunch and Study Skills Workshop in that order. Details returned 200 for Published IDs 1 and 6, and 404 for Draft ID 4, Cancelled ID 5 and missing ID 2147483647. The full checkpoint is still in progress.

```mermaid
erDiagram
    Categories ||--o{ Events : categorizes
    AspNetUsers ||--o{ Events : organizes
    Categories { int Id PK }
    AspNetUsers { string Id PK }
    Events {
        int Id PK
        int CategoryId FK
        string OrganizerId FK
    }
```

`GET /Events/Details/{id}` matches the event ID and `Published` status before executing `SingleOrDefaultAsync`. EF Core uses the two stored foreign keys to load Category and Organizer. A matching Published event renders Details, while the tested Draft and missing IDs render `EventNotFound` with 404. Navigation objects are populated from the related tables.

## Lesson 02 verification (2026-12-08)

- `dotnet restore` and build passed with .NET SDK 10.0.405. Build reported zero warnings and errors. SQL Server LocalDB 17.0.1165.4 was running. The Development host used `SA Western Standard Time` (UTC−04:00). Course approval of the time zone remains to be confirmed.
- The applied migration history contained `20261207055359_InitialCemsCatalog`. SQL Server metadata showed both foreign keys use `NO_ACTION` and both check constraints are enabled.
- Six xUnit cases passed on migration-backed, fixture-owned LocalDB databases. The catalog regression covered the strict future boundary and tied dates. The positive Details regression inserted a Published Event with both relationships, retrieved it through the controller, and asserted the returned identity, Category and Organizer. The Draft/missing regression checked HTTP 404. The capacity test inserted valid related records, attempted to save a zero-capacity Event, asserted `DbUpdateException`, and used a fresh context to confirm the Events table remained empty. The fixture cleans up only its own GUID-named test database.
- The two seed exercise cases used a fresh migrated database and a disposable database with the original five samples. Two initializer runs left six distinct titles and one Study Skills Workshop with capacity 40 and a one-hour duration. The original five IDs and start dates survived. The initializer checks for missing titles under the seed organizer before inserting, so editing the recipe leaves existing rows in place.
- Edge headless on `http://localhost:5080/Events` (Development) received 200 and displayed Library Research Night, Career Networking Lunch, and Study Skills Workshop in that order. SQL Server retained the Draft (4), Cancelled (5), and past Published (6) records, which were absent from the catalog.
- Edge followed the public links to Details IDs 1–3 and received 200. The rendered pages showed descriptions, Category, location, start and end, Organizer, and configured capacity. Heading structure and definition-list label/value pairs were present. Tab reached each event link and the Details back link with a solid visible outline. Enter opened the Workshop. Catalog and Details fit at 1280 and 390 CSS pixels.
- Draft ID 4, Cancelled ID 5, and missing ID 999999 returned 404 with the controlled `Event Not Found` page. The response body showed a generic message and a back link. Published past ID 6 returned 200. The signed-in foreign-organizer rubric scenario requires the later Identity and ownership routes.
- During a catalog request, EF Core logged the SQL join to `Categories`, the predicate `[e].[Status] = 1 AND [e].[StartDateTime] > @now`, and `ORDER BY [e].[StartDateTime], [e].[Id]`. Filtering and ordering occurred before rows reached Razor. Result count remains unbounded in this lesson.
- In the query exercise, `ToQueryString()` before execution showed both predicates and both sort keys. The expected four titles materialized in this order: Earlier Seminar, Same-Time B, Same-Time A, Later Workshop. Removing the Published predicate on the local practice branch left the SQL cutoff and sorting intact, but materialized Draft Planning and Cancelled Mixer as well. The regression failed on the extra rows. Restoring the predicate returned the original four titles and the test passed. The practice branch and diagnostic lines were removed.
- On a fresh disposable Development database at `http://localhost:5081/Events`, applying the migration and starting CEMS seeded six records. Restarting CEMS preserved their IDs, titles, and start dates. After moving Published starts and ends into the past in that database, all six records remained. Edge received HTTP 200 and rendered “There are no upcoming published events to display.” with zero event cards. The disposable host and database were cleaned up.
