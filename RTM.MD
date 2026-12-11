# Requirements traceability matrix

SRS v1.4.0 identifies CR-005 as proposed. Confirm approval with the instructor before claiming full conformance.

A local status describes the recorded checkout or historical checkpoint. Hosted Azure smoke, workflow runs, production performance, deployment URL and video evidence are pending. C12 and C15 are open decisions in [Final-Remediation-Decisions.md](docs/Final-Remediation-Decisions.md).

The second-remediation evidence includes 137 passing cases in each configuration, the released ZIP's revision and checksum, isolated RCSI contention over HTTPS, safe HTTP 500 correlation and a five-page Edge comparison. Hosted, full accessibility and operational claims remain subject to the per-row limitations below. See [SECOND-REMEDIATION.md](SECOND-REMEDIATION.md).

| Requirement | Status | Evidence |
|---|---|---|
| AC-001 | VERIFIED (local) | EventsController, EventsHttpTests and Lesson 03 Edge checks cover search/location, Category intersection, retained criteria, ordering, first/last and empty results. |
| AC-002 | PARTIAL | AuthenticationHttpTests covers create, login, challenge, return and logout in the active browser. C12 remains open for revocation of a previously issued session. |
| AC-003 | VERIFIED (local) | OrganizerEventHttpTests and Lessons 05–06 cover owned create, validation, Edit, Publish, Cancel and eligible Delete with SQL readback. C15 is a pending policy decision. |
| AC-004 | VERIFIED (local) | OrganizerEventHttpTests and Lesson 07 cover enrollment, My Registrations, own cancellation and updated availability. |
| AC-005 | VERIFIED (local) | RegistrationServiceTests and OrganizerEventHttpTests cover duplicate, status, ownership, Category and capacity guards with SQL readback. Live membership remediation is recorded in FINAL-REMEDIATION.md. |
| AC-006 | VERIFIED (local) | OrganizerEventHttpTests covers own roster, foreign ordinary Organizer refusal and the authorized dual-role roster. Live Organizer membership and owner-scoped writes were verified with existing and fresh sessions. |
| AC-007 | VERIFIED (local) | Admin controllers, OrganizerEventHttpTests and Lesson 08 cover role assignment, Category CRUD, 10/25/50 pagination, and cross-owner cancellation. CR-005 approval and hosted demonstration remain pending. |
| AC-008 | PARTIAL | Local application restart and isolated backup/restore preserve data. Approved host restart/redeployment remains pending. |
| AC-009 | VERIFIED (local) | SQL-backed HTTP covers expected refusals, including missing Category after concurrent deletion and deleted Category selection during Event edit. The Production interruption exercise verified four correlated generic 500 responses and recovery. Session revocation is tracked separately under FR-ACC-005. |
| AC-010 | VERIFIED (local) | The corrected Debug and Release builds each passed 147 cases, including the 115 historical cases. The source comparison retained all 441 original xUnit assertion calls with their operands and predicates. The expanded mutation evidence is recorded below. |
| AC-011 | PARTIAL | See individual NFR rows for accessibility, compatibility, performance and host limits. C12 remains open. |
| AC-012 | PENDING | Requires approved Azure deployment and hosted end-to-end evidence. |
| AC-013 | VERIFIED (local) | A clean clone outside OneDrive followed the README for tool installation, restore, build, Debug tests, process-scoped fictional accounts, four migrations and HTTPS startup. Hosted setup remains subject to the Lesson 10 handoff. |
| BR-AUT-001 | Local | Atributos, challenge, AccessDenied y antiforgery. Pruebas HTTP de los tres roles autenticados. |
| BR-AUT-002 | PARTIAL | Live membership, owner checks and separately scoped dual-role roster behavior verified locally. Exhaustive dual-role mutation coverage remains pending. |
| BR-AUT-003 | VERIFIED (local) | Policy queries current Administrator membership. After SQL revocation the former administrator's existing cookie was denied on GET and POST. |
| BR-AUT-004 | Local | Atributos, challenge, AccessDenied y antiforgery. Pruebas HTTP de los tres roles autenticados. |
| BR-CAT-001 | VERIFIED | SQL Server unique index rejected case variants and HTTP forms displayed field errors. |
| BR-CAT-002 | VERIFIED (Lesson 02 schema) | Applied SQL Server foreign key uses NO_ACTION for category deletion. |
| BR-EVT-001 | VERIFIED (local) | EventInputModel and OrganizerEventHttpTests cover invalid chronology including equal times; SQL check constraint also enforces it. |
| BR-EVT-002 | VERIFIED (local) | Fixed-clock HTTP tests covered Draft publication before, at and after start. |
| BR-EVT-003 | VERIFIED (local) | EventInputModel and OrganizerEventHttpTests reject non-positive capacity on Create and Edit. The SQL check constraint independently protects capacity. |
| BR-EVT-004 | VERIFIED (local) | Organizer HTTP forms reject missing Category; SQL FK protects persistence. The create vs. Category removal race was verified on the audit base. |
| BR-EVT-005 | VERIFIED (Lesson 02 catalog) | Fixed-clock relational regression and Edge confirmed Published future-start eligibility. |
| BR-EVT-006 | VERIFIED (local) | HTTP and coordinated-write tests verified cancellation refusal at or after start. |
| BR-EVT-007 | Local | Catálogo, cancelación y negativa a republicar Cancelled. HTTP con estados y reloj fijo. |
| BR-EVT-008 | VERIFIED (local) | A persisted Registration prevented Draft deletion. |
| BR-EVT-009 | VERIFIED (local) | Published capacity below the current Registration count was rejected in SQL Server-backed HTTP tests. |
| BR-EVT-010 | Local | Delete bloqueado por inscripción, mínimo de capacidad y rechazo de edición de Cancelled. SQL/HTTP con relectura. |
| BR-REG-001 | Local | Autenticación, par único, cupo bajo bloqueo, elegibilidad, cancelación propia y recálculo. |
| BR-REG-002 | Local | Autenticación, par único, cupo bajo bloqueo, elegibilidad, cancelación propia y recálculo. |
| BR-REG-003 | Local | Autenticación, par único, cupo bajo bloqueo, elegibilidad, cancelación propia y recálculo. |
| BR-REG-004 | Local | Autenticación, par único, cupo bajo bloqueo, elegibilidad, cancelación propia y recálculo. |
| BR-REG-005 | Local | Autenticación, par único, cupo bajo bloqueo, elegibilidad, cancelación propia y recálculo. |
| BR-REG-006 | Local | Autenticación, par único, cupo bajo bloqueo, elegibilidad, cancelación propia y recálculo. |
| FR-ACC-001 | VERIFIED (local) | Prior HTTPS registration plus regression coverage for a submitted email over the documented 256-character boundary and no persisted account. |
| FR-ACC-002 | VERIFIED (Lesson 04) | HTTP regressions rejected missing display name, mismatched confirmation, weak password and duplicate email without an extra row. |
| FR-ACC-003 | VERIFIED (Lesson 04) | Identity cookie admitted the signed-in account to the protected participant page. |
| FR-ACC-004 | VERIFIED (local) | AuthenticationHttpTests covers generic invalid login. AccountController uses Identity password verification and never repeats a protected POST after login. |
| FR-ACC-005 | PARTIAL | POST logout, cookie removal in the active browser and antiforgery are verified. C12 remains open for revocation of a previously issued ticket. |
| FR-ACC-006 | VERIFIED (local) | Anonymous access challenges for Participant, Organizers and Administrators are covered in the HTTP suite. Signed-in unauthorized users are denied. |
| FR-ACC-007 | VERIFIED (local) | Existing GET return and external-URL rejection tests passed. A challenged Registration POST returns through login to Details without repeating the write. |
| FR-ADM-001 | VERIFIED (local) | Tested direct routes with an authenticated non-Administrator. |
| FR-ADM-002 | VERIFIED (local) | Clean Production fixture, repeated Administrator bootstrap, Organizer grant, concurrent role writes and existing Organizer-cookie revocation verified with SQL readback. |
| FR-ADM-003 | VERIFIED (local) | Authenticated HTTP verified page sizes, first/middle/last links, malformed and out-of-range requests, HTTP 400, empty state, and retained redirect state. |
| FR-ADM-004 | VERIFIED (local) | Browser and HTTP verified eligible cross-owner cancellation and persistence. |
| FR-ADM-005 | VERIFIED (local) | Browser and HTTP tested valid create, trimming and duplicate rejection. |
| FR-ADM-006 | VERIFIED (local) | HTTP verified unchanged-name Edit and case-insensitive conflict refusal. A separate connection removed the Category before the Edit UPDATE; HTTP returned 404 and SQL readback confirmed integrity. |
| FR-ADM-007 | VERIFIED (local) | Browser deleted an unused Category and HTTP tests preserved a referenced Category and its Event. |
| FR-EVT-001 | VERIFIED (Lesson 05) | HTTPS browser and SQL Server HTTP regressions verified creation with the authenticated organizer ID. |
| FR-EVT-002 | VERIFIED (Lesson 05) | Creation persisted Draft status even when the request included a different status. |
| FR-EVT-003 | VERIFIED (local) | HTTPS create/edit and SQL-backed HTTP tests exercised all required form fields. |
| FR-EVT-004 | VERIFIED (Lesson 05) | SQL Server HTTP tests covered required input, chronology, capacity, and Category existence. |
| FR-EVT-005 | VERIFIED (Lesson 05) | Organizer management returned only owned Events. The Location label and value rendered at laptop and mobile widths. |
| FR-EVT-006 | VERIFIED (Lesson 06) | HTTP and SQL Server regressions verified owned Draft and Published edits and denied foreign or Cancelled edits. |
| FR-EVT-007 | VERIFIED (local) | Organizer Published transition verified in browser and SQL Server HTTP tests. |
| FR-EVT-008 | VERIFIED (local) | Browser and HTTP confirmed future Publish makes the Event publicly discoverable. |
| FR-EVT-009 | VERIFIED (local) | Organizer Cancel verified by browser and refused for ineligible time/status. |
| FR-EVT-010 | VERIFIED (local) | Cancelled Event retained its row and rendered the direct Details notice. |
| FR-EVT-011 | VERIFIED (local) | Safe confirmation GET, delete POST and current Registration guard verified. |
| FR-REG-001 | VERIFIED (local) | Authenticated eligible Registration persisted in LocalDB. |
| FR-REG-002 | VERIFIED (local) | Details showed confirmation after the SQL commit. |
| FR-REG-003 | VERIFIED (local) | Service regression and SQL unique pair index covered duplicate prevention. |
| FR-REG-004 | VERIFIED (local) | Two independently authenticated requests produced one success, one full refusal and one row. |
| FR-REG-005 | VERIFIED (local) | SQL Server regressions denied Draft, Cancelled and exact-start enrollment. |
| FR-REG-006 | VERIFIED (local) | Authenticated Mine listed current owned Registration rows and cancellation ownership was enforced. |
| FR-REG-007 | VERIFIED (local) | Owner cancellation removed the row before start, and exact-start and foreign attempts were refused. |
| FR-REG-008 | VERIFIED (local) | Browser Details changed remaining capacity from zero to one after cancellation. |
| FR-REG-009 | VERIFIED (local) | Owned read and authorized dual-role exception verified, with generic foreign denial for an ordinary Organizer. |
| FR-REG-010 | VERIFIED (local) | The dual-role HTTP exercise observed two rows and remaining capacity 28 of 30. |
| FR-SRH-001 | VERIFIED | SQL Server catalog regression and Edge confirmed Published future-start eligibility. |
| FR-SRH-002 | VERIFIED | SQL Server regression confirmed chronological ordering and the ID tie-breaker. Edge confirmed the seed chronology. |
| FR-SRH-003 | VERIFIED (Lesson 02 public Details) | SQL Server test loaded Category and Organizer. Edge returned 200 for Published IDs 1–3 and 6, and 404 for Draft ID 4 and missing ID 999999. |
| FR-SRH-004 | VERIFIED | Browser and SQL Server confirmed the configured capacity and availability changes on register and cancellation. |
| FR-SRH-005 | VERIFIED | SQL Server regression matched independently by title and location within the public catalog. |
| FR-SRH-006 | VERIFIED | SQL Server regression combined search and Category and excluded records outside the selected Category. |
| FR-SRH-007 | VERIFIED | SQL Server regression returned zero results for a term that matched a Draft only. |
| FR-SRH-008 | VERIFIED | Cancelled direct Details display the notice, catalog excludes Cancelled, and Lesson 07 verifies registration refusal. |
| FR-SRH-009 | VERIFIED | SQL Server and HTTP regressions covered supported sizes, page boundaries, tied dates, and malformed values. |
| NFR-ACC-001 | PARTIAL | Edge and HTTP confirmed field names and associations on tested forms. Invalid Create/Edit capacity has an accessible description in the Edge accessibility tree. A screen-reader session remains unverified. |
| NFR-ACC-002 | PARTIAL | Tab traversed 13 Administrator controls at 320 CSS px, including the skip link, navigation and primary action. Historical catalog keyboard coverage remains below. Full keyboard-only workflows and browser zoom remain unverified. |
| NFR-ACC-003 | PARTIAL | Razor applies semantic headings and navigation and renders aria-current on the matching primary destination. Public pagination state is documented below. Broader assistive-technology checks remain pending. |
| NFR-COM-001 | Parcial | Catálogo histórico Edge/Chrome y 26 URLs en tres anchos con Edge. Faltan flujos protegidos en segundo navegador y host aprobado. |
| NFR-COM-002 | PARTIAL | Administrator Event Oversight with a 200-character unbroken title fit 320, 390 and 1280 CSS px in Edge. Authenticated Organizer validation fit 320 px. Actual browser zoom, additional protected workflows in a second browser and the approved host remain unverified. |
| NFR-PER-001 | Parcial | Ensayo histórico local de escala SRS. Entorno aprobado sin medir. |
| NFR-PER-002 | VERIFIED (local) | EventsController composes eligibility, search, filter, ordering, Skip and Take in SQL. Lesson 03 and Lesson 09 evidence covers the bounded query. A07 was remediated for repeated sizes and empty page ranges. |
| NFR-REL-001 | Local | Persistencia, negativas sin escritura parcial y cupo. Reinicio y restore histórico. Azure pendiente. |
| NFR-REL-002 | Local | Persistencia, negativas sin escritura parcial y cupo. Reinicio y restore histórico. Azure pendiente. |
| NFR-REL-003 | Local | Persistencia, negativas sin escritura parcial y cupo. Reinicio y restore histórico. Azure pendiente. |
| NFR-SEC-001 | PARTIAL | Local ownership and live Organizer membership verified for GET/POST. Approved host and operational access controls remain pending. |
| NFR-SEC-002 | Local | Identity, hashing del framework y antiforgery probado en mutaciones. |
| NFR-SEC-003 | Local | Identity, hashing del framework y antiforgery probado en mutaciones. |
| NFR-SEC-004 | Local, detección limitada | Historial alcanzable y JSON revisados por patrones. Custodia del host pendiente. |
| NFR-SEC-005 | VERIFIED (local) | Four Production HTTPS requests returned generic 500 responses during a real LocalDB outage, including two signed-in requests. Unique references correlated to SQL 4060. Matched cookies, tokens, account markers and connection details were absent from the fault HTML and tested log sink. |
| NFR-USA-001 | Parcial | Navegación por rol, feedback y confirmaciones observados. Faltan recorridos asistivos y datos adversos. |
| NFR-USA-002 | Parcial | Navegación por rol, feedback y confirmaciones observados. Faltan recorridos asistivos y datos adversos. |
| NFR-USA-003 | Parcial | Navegación por rol, feedback y confirmaciones observados. Faltan recorridos asistivos y datos adversos. |
| NFR-USA-004 | Parcial | Navegación por rol, feedback y confirmaciones observados. Faltan recorridos asistivos y datos adversos. |
| UC-001 | VERIFIED (local) | Lessons 02–03 and 07 cover upcoming catalog, filters, pagination, Details, availability and direct Cancelled notice. Deployed demonstration remains pending. |
| UC-002 | PARTIAL | AuthenticationHttpTests covers account creation, login, challenge, return and active-browser logout. C12 and the deployed demonstration remain pending. |
| UC-003 | Local | Inscripción, confirmación/cupo, Mine y cancelación propia. Demostración remota pendiente. |
| UC-004 | Local | Inscripción, confirmación/cupo, Mine y cancelación propia. Demostración remota pendiente. |
| UC-005 | VERIFIED (local) | OrganizerEventHttpTests and Lessons 05–07 cover owned management and guarded transitions. Organizer role revocation is verified locally. Deployed demonstration remains pending. |
| UC-006 | VERIFIED (local) | OrganizerEventHttpTests and Lesson 08 cover the owned roster, availability counts, foreign denial and authorized dual-role access. Deployed demonstration remains pending. |
| UC-007 | VERIFIED (local) | Fresh migrations and two idempotent Production bootstraps, role grant through real HTTP and SQL readback. Hosted demonstration remains pending. |
| UC-008 | VERIFIED (local) | Admin.Events and CancelEvent cover all owners, all statuses, bounded pagination, eligibility and SQL persistence. CR-005 approval and deployed demonstration remain pending. |

## Definitive remediation evidence

The top-level matrix contains 106 distinct IDs, with an exact normalized identifier match to the instructor's SRS v1.4.0. The dated checkpoints below retain their original scope.

- C02: `CategoryDeletedBetweenEditReadAndSaveReturnsNotFound` passed in the isolated Debug run. A second LocalDB connection deleted the Category immediately before the EF UPDATE. The HTTP response was 404 and SQL readback found neither the deleted row nor a replacement or linked Event.
- A1: The advisory concerns ASP.NET Core Identity passkey processing. CEMS uses password-based Identity and exposes no passkey attestation/assertion endpoint. The installed dependency and shared runtime versions are still in scope for patching. Identity and EF references now use 10.0.16 on `net10.0`. Restore and initial Debug build completed with no warnings. [Microsoft GHSA-47j5-f64q-w7xc advisory](https://github.com/advisories/GHSA-47j5-f64q-w7xc)
- C18: GitHub Actions uses upload v7 and download v8. The reusable CI uploads a named artifact containing the release ZIP and checksum using default archive mode. CD downloads that name from the same run and checks the inner ZIP's SHA-256. The Node 24 runner generation is supported by the GitHub-hosted runner strategy. Hosted CI/CD remains pending. [Upload release notes](https://github.com/actions/upload-artifact/releases) · [Download release notes](https://github.com/actions/download-artifact/releases)
- NuGet reported no known vulnerabilities in direct or transitive dependencies of either project against the configured sources. Warnings were not suppressed.
- A2–A6: Edge 158.0.4370.61 rendered authenticated Administrator Event Oversight at 320, 390 and 1280 CSS px without horizontal overflow for an unbroken 200-character title. Thirteen sequential keyboard focus stops had a 3 px solid outline and a minimum measured contrast of 7.37:1 against the surrounding surface. Organizer Create and Edit hid the empty summary and exposed the capacity error through the associated field description in the accessibility tree. The exercise observed zero CSP violation entries and zero requests to external origins. It used width emulation and the accessibility tree. Actual zoom and screen-reader operation remain unverified.
- C09: The first campaign detected 18 individual groups. Four baseline runs aborted before executing a test because the test host could not load Azure.Core. Fresh isolated runs detected all four remaining mutations. Results confirm 22 detected groups against clean passing baselines, including distinct signatures for Administrator ordering, tied IDs and bad page size. Seven classifier controls passed. A Roslyn syntax comparison with `ce1ecd9` retained all 441 assertion invocations, including operands and predicates. Four moved to the shared last-seat verification helper. All 115 historical cases appeared in both corrected regressions.
- B1: Two independently authenticated HTTPS sessions each received HTTP 302 after competing for capacity one. One saw registration confirmation and one saw the full-event refusal. An independent SQL query returned one persisted registration and no constraint violations. The lock in RegistrationService remains in place.
- B2: Four HTTPS 500 responses had distinct references ending in `23`, `25`, `27` and `29`, each with SQL error 4060 in the restricted diagnostic log. Anonymous Home remained HTTP 200. The six table fingerprints matched across the outage, sole registration remained intact and HTTPS recovered after 5.29 s. The independent SQL check verified ONLINE, no constraint violations and no test listener or residual test process. The original launcher returned 1. The exit-code study reproduced a missing ExitCode on Windows PowerShell and verified the retained-handle correction with known child exit codes 0 and 7. The retained-handle launcher is preserved as evidence. The full SQL interruption evidence comes from the separate application report and SQL readback.

Local evidence is retained in `artifacts/definitive-remediation/`, including the initial authenticated-error failure, the corrected Retry, independent SQL readback, browser captures, mutation TRX files and regression results. This directory is ignored by Git.

- Clean committed revision `ef7eac35484159d193ddc67855d09fd4e327d7d1` produced 147 passing Debug cases and 147 passing Release cases, with no skipped cases. The README smoke check applied four migrations to a new isolated catalog and returned HTTPS 200.
- Release ZIP `cems-release-ef7eac3.zip` contains 144 files that matched their published counterparts by SHA-256. The assembly ProductVersion embeds the functional commit. The package SHA-256 is `63CD26782F8540A3263745C290A2E52CB1601FEAE79B1BB2D32247C957C5B7C2`. The extracted package returned HTTP 200 and the expected CSP in the local Production smoke.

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

## Lesson 03 evidence (2026-12-08)

- 21 xUnit cases passed with SQL Server LocalDB, including the inherited Details, capacity, and seed cases. The omitted-size action test returned four fixture records, one page, and size 10. HTTP host tests exercised MVC binding and Razor for a malformed page (200, first page) and malformed or unsupported sizes (400 with the shared error document).
- Size 25 split tied start times across the first and second pages in the 55-row regression. The second page started at Workshop 26, and the two pages had no duplicate IDs. Size 10 and size 50 also produced the expected boundary rows.
- Edge headless verified the two-event baseline in an isolated Development database at `http://localhost:5081`. With 52 added fictional workshops, the unfiltered total was 54. Sizes 10, 25, and 50 had final pages with four events. The size-25 middle page displayed 26–50 and all four navigation links. The Academic workshop filter showed 52 results and clamped page 999 to page 3 with two rows. Next and Last retained search, Category, and size. Submitting a new search returned page 1. Clear kept size 25. Bad sizes rendered HTTP 400, malformed and nonpositive page numbers returned page 1 with HTTP 200, and a nonmatching search rendered no range or links. Visible keyboard focus, the local stylesheet, and absence of horizontal overflow were verified at 1280 and 390 CSS pixels. The disposable database was cleaned up.
- In the temporary ordering exercise, SQL logged `ORDER BY [e].[StartDateTime]` after removing the ID tie-breaker. The page counts stayed stable in the sample, but a tied pair can straddle a page boundary with no SQL guarantee of its order. Removing `pageSize` from the Next link caused the browser URL check to report a missing size instead of 25. Restoring both expressions recovered the intended ordering and retained criteria.

```mermaid
flowchart LR
    A["GET /Events?search=Library&categoryId=1&page=999&pageSize=25"] --> B["MVC binds four untrusted query values"]
    B --> C["Validate page size and compose Published, future, text, and category predicates"]
    C --> D["SQL Server COUNT of matching records"]
    D --> E["Clamp page to matching range"]
    E --> F["SQL Server sorts by start and ID, then retrieves one bounded page"]
    F --> G["Razor derives range and links from EventSearchViewModel"]
```

The matching count determines the last page. The page query retrieves only the selected slice. The server applies public eligibility before fetching records and sending HTML to the browser.

### Pagination decision

| Criterion | Current offset pages | Keyset continuation |
|---|---|---|
| Direct access and Last | Page numbers and a counted last page | Sequential continuation by default |
| SQL work | Deep offsets can scan or skip many matches | A composite index can seek from the last start and ID |
| Concurrent inserts | Earlier inserts can shift offsets | Earlier inserts leave an existing forward cursor valid |
| URL | Page number and existing filter parameters | Cursor token plus filter parameters |
| Complexity | Normalize a number and count matches | Encode and validate a cursor and define backward behavior |

Keep offset pagination for the course catalog because its contract requires direct pages and Last. For a larger sequential feed, compare execution plans and latency for deep offset and an indexed keyset query. Keyset loses the catalog's direct navigation, and mutable event dates can still move records while a visitor browses.

## Lesson 04 evidence

- Build succeeded with zero warnings or errors and all 30 LocalDB-backed xUnit cases passed. The registration cases used real MVC form submissions. Missing display name and unequal confirmation produced field errors, weak password produced Identity feedback, and duplicate email produced an account conflict. Database assertions confirmed the three invalid submissions created no row and duplicate registration left one row.
- On a populated disposable database, `20261208235822_AddIdentityAuthentication` preserved the existing Event ID, Category ID, and `OrganizerId` of `seed-organizer-001`. Both Event foreign keys survived. SQL Server showed the new email, username, and role indexes. Migration review confirmed the forward migration adds Identity columns and tables and keeps the existing user and Event tables. The rollback removes the added schema.
- A disposable legacy user with the configured Administrator email and an empty normalized email caused Development startup to report the conflict. SQL Server showed zero roles and zero role assignments. After removing that fixture row, startup created the two expected stable role memberships and retained the original Event ownership.
- Edge headless on `https://localhost:5081` verified account creation, the anonymous Login redirect and local return, each of the Participant, Organizer, and Administrator identity labels, and logout at 390 CSS pixels. The catalog and Published Details remained reachable, malformed page size returned 400, and missing Details returned 404. The browser database and credentials were disposable.

| Request or session boundary | Observed result |
|---|---|
| Anonymous GET /Participant | Redirect to Login with /Participant as the return URL. |
| Login with an unknown email or wrong password | Same generic error and no protected session. |
| Valid credentials and local return | Identity issued an application cookie. Next request to /Participant returned 200. |
| Valid credentials and nonlocal return | Redirect to Events on the local site. |
| POST logout without antiforgery token, then with token | First request returned 400 and protected access stayed available. Second ended the session and the following protected GET redirected to Login. |
| Test-only organizer endpoint before and after role assignment | 403 before trusted assignment, 200 after a fresh sign-in. Participant access remained 200. |

```mermaid
sequenceDiagram
    participant Browser
    participant MVC
    participant Identity
    Browser->>MVC: GET /Participant
    MVC-->>Browser: Challenge, then local Login URL
    Browser->>MVC: GET Login with client-controlled return URL
    MVC-->>Browser: Form and antiforgery token
    Browser->>MVC: POST email, password, token, return URL
    MVC->>Identity: Validate credentials after antiforgery validation
    Identity-->>Browser: Protected application cookie
    MVC-->>Browser: Local redirect
    Browser->>MVC: GET /Participant with application cookie
    MVC->>Identity: Validate ticket and reconstruct principal
    MVC-->>Browser: Authorize authenticated principal and render participant page
```

The application derives the caller from the validated Identity ticket. A typed URL still reaches authorization, and an arbitrary client identity header has no role in constructing the principal.

## Lesson 05 evidence

- The 42-case LocalDB suite passed. The application and tests compiled successfully. MVC HTTP tests covered organizer-only access, owner-scoped Manage, server-assigned Draft status and owner, invalid create and edit without writes, and 404 for foreign or ineligible Edit resources. SQL verification of the exact equal-start/end case confirmed the existing row was unchanged, the submitted location survived validation, and Category options were rebuilt.
- Edge headless on `https://localhost:5081` verified the management Location label and value, form labels, and absence of horizontal overflow at 1280 and 390 CSS pixels. A fictional Draft submitted with equal start and end redisplayed chronology feedback and retained Location and Category. A corrected submission created the Draft and redirected to Manage. The owner edited its location. The SQL query returned exactly one record with the expected owner, Draft status, and edited location. Public Details returned 404 and a catalog search returned zero cards.

```mermaid
flowchart TD
    A["POST Create or Edit with editable fields"] --> B["Organizer role and antiforgery filters"]
    B --> C{"Edit request?"}
    C -->|Yes| D["Find owned Draft by route ID or return 404"]
    C -->|No| E["Resolve Identity organizer and assign Draft for new row"]
    D --> F["Check bound required fields, chronology, capacity, and stored Category"]
    E --> F
    F -->|Invalid| G["Rebuild Category options and render validation feedback"]
    F -->|Valid| H["Assign editable values and save through SQL constraints"]
    H --> I["Redirect to Manage"]
```

Role membership establishes organizer access, and the Edit predicate checks ownership independently. Create derives the owner and status from server state. A later refactor could share the editable-field assignment after the form and ownership checks. Regressions should preserve invalid form values, foreign-ID denial, server-assigned ownership and status, and the unchanged rows after rejection.

## Lesson 06 evidence

- All 66 xUnit cases passed on LocalDB. HTTP regressions verified Published and Cancelled states, direct-link visibility, physical Draft deletion, safe confirmation GET, editable Published fields, unchanged refused edits, and role, antiforgery, and owner checks.
- Three fixed-clock Publish cases verified Draft remains Draft when the start is one second before or equal to the clock, and can become Published when the start is one second later.
- Edge HTTPS on a disposable database verified publication and cancellation feedback, Cancelled Details with the explicit notice, public catalogue exclusion, and the deletion warning associated with the confirmation button. Manage fit 1280 and 390 CSS pixels. SQL readback found zero rows for the deleted Draft and retained status 2 for the cancelled Event.
- Public Details returns 404 for Drafts. Manage links to `/Events/DraftDetails/{id}` for owned Draft previews. An authenticated Organizer received 200 for an owned Draft and a generic 404 for a foreign Draft or a missing ID. The denied response omitted the foreign title. The role gate precedes the owner and Draft predicates, and 404 masks resource existence.

| Owned starting status | Publish | Cancel | Delete | Edit |
|---|---|---|---|---|
| Draft | Published only before start | Refused | Removed after POST confirmation | Validated editable fields |
| Published | Refused | Cancelled only before start | Refused | Validated editable fields |
| Cancelled | Refused | Refused | Refused | Refused |

Every command requires Organizer authorization, a valid token, and an owner-scoped lookup. Lesson 07 adds the Registration-to-Event foreign key and checks that Draft deletion requires zero current rows and that Published capacity cannot fall below the current row count. Registration, capacity edits, and deletion must coordinate on the same Event record while re-reading counts and changing state.

## Lesson 07 evidence

- A fresh disposable LocalDB database applied `20261209040906_AddRegistrations`. SQL Server listed the unique `IX_Registrations_UserId_EventId` and the Event lookup index. Migration review confirmed restrictive Event and User foreign keys, with the pre-existing Event and Identity tables retained.
- For Event ID 1, a separate SQL connection held the Event update lock in session 53. The authenticated Edge Registration request became session 52, waiting on `LCK_M_U`. After releasing the blocker, the browser displayed confirmation and remaining capacity changed from 1 to 0. My Registrations listed the event, and cancellation returned remaining capacity to 1. Final SQL readback found zero current Registration rows and capacity 1. Details fit 1280 and 390 CSS pixels.
- All 83 xUnit cases passed. Two separate authenticated HTTP clients contended for a Capacity 1 Event, using an antiforgery token from each session. One redirect displayed registration confirmation, the other displayed the full-capacity alert, and SQL Server retained exactly one row belonging to the confirmed participant. The concurrent Register vs Published Edit tests preserved count ≤ capacity. Tests also rejected exact-start register/cancel, missing Event references, Cancelled registration and deletion of a Draft with a current Registration.

| Operation with capacity 20 and 19 current registrations | First lock holder | Second request after lock release | Result |
|---|---|---|---|
| Register and edit capacity to 19 | Register counts 19 and commits the twentieth row | Edit sees 20 and refuses 19 | Count 20, capacity 20 |
| Same operations | Edit counts 19 and commits capacity 19 | Register sees 19 out of 19 and refuses | Count 19, capacity 19 |
| Both read without the lock | Both can read count 19 before either commits | Both may accept their writes | Count 20, capacity 19 is possible |

User/Event pair uniqueness is enforced by the SQL unique index. An invalid Event ID is blocked by the SQL foreign key. Capacity is an aggregate invariant enforced by the locked count-and-insert transaction. Organizer deletion checks for existing Registration rows under the Event lock and the restrictive foreign key protects the physical delete.

## Lesson 08 evidence

- In a populated disposable database, the preflight queries found no case-insensitive trimmed duplicates and no overlength names. Migration `20261209041715_EnforceCategoryNameUniqueness` preserved the existing Category ID and gave Name a 100-character Unicode limit with the explicit case-insensitive collation. The model retains the restrictive Event relationship.
- Edge HTTPS at `https://localhost:5081` verified Admin oversight page clamping, HTTP 400 for size 37, and rendering at 1280 and 390 CSS pixels. Administrator-only oversight showed one current registration on the Event card through the SQL projection, with no participant-list link. The owner signed in separately and saw the fictional participant on the authorized roster. Administrator cancellation kept the original Event, Organizer ID, and current Registration; SQL readback showed Cancelled status and count 1.
- Edge also verified a Category name was trimmed, a case-variant duplicate showed a field error, and an unused Category was removed through its confirmation form.
- All 99 xUnit cases passed on LocalDB. The dual-role foreign roster test displayed two fictional participants and capacity 28 of 30, and ordinary foreign Organizer returned 404 without either contact. Tests confirmed Organizer grant/removal on fresh sign-in, unchanged Event ownership, and preservation of a referenced Category and Event after a confirmed deletion attempt. Whitespace and overlength input created no Category rows.

```mermaid
flowchart LR
    A["Browser POST /AdminCategories/DeleteConfirmed/{id}"] --> B["Identity and Administrator authorization"]
    B --> C["Antiforgery filter"]
    C --> D["Controller reads the Category and Event references"]
    D --> E["SQL Server restricts deletion if referenced"]
    E --> F["Redirect and rendered confirmation or refusal"]
```

Direct action tests reach the controller decision, relational tests observe constraints and persisted rows, HTTP tests add role, token, and routing behavior, and browser checks add rendered labels, feedback, and layout.

## Lesson 09 evidence (2026-12-09)

- The inherited Release baseline passed all 99 LocalDB cases. The focused locking run observed SQL Server blocking for both orders of five operation pairs, with fresh SQL readback checking status, start, owner and Registration count. The first focused Production test needed the time zone supplied as a host setting before startup. The corrected focused run passed, including HTTP 429, independent remote address partitions, recovery, role action audit and roster denial.
- In a disposable local Production run at `https://localhost:5082/`, a temporary exception in Home returned HTTP 500, a generic recovery page, and reference `0HNQLLOB98I5P:00000001`. The same reference appeared in the bounded diagnostic log alongside the exception type. The HTTP log recorded status 500. The response and captured logs omitted the fault's private marker, stack trace and connection information. The controller was restored byte for byte and the disposable database was removed.
- Automated Production diagnostics confirmed method, path, status and duration for 200, 429 and 500. The captured data excluded the tested password, cookie, query marker, antiforgery values, exception message and connection string. A rejected create persisted no user, and the normal form resumed after the test budget replenished.
- The local single-client Production rehearsal used 500 fictional Events and 2,000 Registration rows. Five HTTPS catalog requests with Workshop search and size 25 took 11.8–44.6 ms. Five Details requests took 8.7–9.8 ms. Edge 158.0.4370.61 and Chrome 158.0.8127.108 both rendered the catalog, and CSS responded 200. These timings describe localhost. The instructor-approved deployment environment remains to be measured.
- SQL Server COPY_ONLY backup and checksum-verified restore to a separate disposable database preserved 500 Events, 2,000 Registrations, five users, one Category and four migration history rows. The test databases and backup were cleaned up.
- The Release run passed 111 of 111 cases with zero skipped, and produced `artifacts/cems-release.zip` with SHA-256 `9F67D3663AA8825B69B1590FF120F45AEC9C7578A420E4D4C3986E79F78F9558`. Archive inspection confirmed `web.config`, the production application assembly, and absence of the intentional fault marker, test assemblies and test results. GitHub-hosted execution is pending.
- Running the published output locally in Production returned HTTP 200 for Home. The versioned CSS URL also returned 200 with `text/css`, Brotli content encoding, an ETag, and `Cache-Control: no-cache`. This verifies the packaged static asset path and restored Home action.
- The post-restoration rebuild had zero warnings and errors. Its separate LocalDB regression run passed all 111 tests, with zero failed or skipped. EF reported no model changes pending a migration. CI YAML passed local parsing and inspection of the SQL test gate, package step order, and default failure conditions.

## Lesson 10 local preflight (2026-12-09)

- All 111 Release cases passed again, with zero failed or skipped. The CI/CD workflow files parsed locally. Verified the reusable CI prerequisite, `main` plus explicit enablement gate, protected environment reference, deploy-only OIDC permission, and same-commit ZIP name. The actual ZIP matched its SHA-256 and a modified byte sequence failed that check.
- The EF CLI generated the idempotent migration SQL. Applying it twice to a separate disposable LocalDB database left four migration history entries each time. SQL Server warned about theoretical maximum clustered composite key lengths on Identity's logins, tokens, and roles tables. The migration and the tested Identity operations succeeded with application-generated identifiers.
- In an authenticated disposable Administrator HTTP session, 36 Events gave four pages at size 10, two at size 25, and one at size 50. The first, middle, and last pages showed the expected navigation links. Malformed and negative page values selected the first page, excess values selected the last, invalid size returned 400, and an empty database displayed the explicit empty-state message.
- No hosted CI/CD, Azure provisioning, live smoke check, or production migration was executed. The course time-zone policy, production cost and host authorization remain open. The [handoff](docs/Lesson-10-Handoff.md) and [demonstration checklist](docs/Demonstration-Checklist.md) record the remaining live acceptance evidence.

## Final remediation evidence

- `TestResults/FinalRemediationDebug.trx` and `TestResults/FinalRemediationRelease.trx` each record **115 passed, 0 failed, 0 skipped**. Both build commands reported zero warnings and errors. The original 111 cases remain, including the expanded grant/removal test.
- SQL-backed HTTP checks denied Organizer GET and POST immediately after membership removal with both the old cookie and a fresh sign-in. The old cookie retained ordinary Participant access, and a fresh read confirmed the Event fields and owner were unchanged.
- The new Release at `https://localhost:5085` produced two POST 302 responses from independent participant sessions. Follow-up Details returned one confirmation and one Full alert. SQL confirmed capacity 1 and persisted count 1.
- At `https://localhost:5086`, the Production Release returned Home 200 and a generic Events 500 with reference `0HNQM97TA1AIT:00000001` after a real missing-catalog SQL error. The same reference and the HTTP 500 status were present in the logs. The tested database name, instance, connection metadata and stack details were absent. Separate integration tests covered both GET and Login POST.
- The ZIP contains 154 entries and matches SHA-256 `36B363DECF70626868F6B16539C112419C72E43801FFF9A39F19E6643E37268D`. See [FINAL-REMEDIATION.md](FINAL-REMEDIATION.md) for archive inspection and residual risks.
