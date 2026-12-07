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
| BR-CAT-002 | PENDING | Not verified |
| BR-EVT-001 | PENDING | Not verified |
| BR-EVT-002 | PENDING | Not verified |
| BR-EVT-003 | PENDING | Not verified |
| BR-EVT-004 | PENDING | Not verified |
| BR-EVT-005 | PENDING | Not verified |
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
| FR-SRH-001 | PENDING | Not verified |
| FR-SRH-002 | PENDING | Not verified |
| FR-SRH-003 | PENDING | Not verified |
| FR-SRH-004 | PENDING | Not verified |
| FR-SRH-005 | PENDING | Not verified |
| FR-SRH-006 | PENDING | Not verified |
| FR-SRH-007 | PENDING | Not verified |
| FR-SRH-008 | PENDING | Not verified |
| FR-SRH-009 | PENDING | Not verified |
| NFR-USA-004 | PENDING | Not verified |
| UC-001 | PENDING | Not verified |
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
