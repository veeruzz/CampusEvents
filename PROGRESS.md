# CEMS progress

## Lesson 00–01 checkpoint

- The 12 instructor Markdown files are available in the sibling `../FullStack` folder. The capstone rubric is v1.2.0 and the SRS is v1.4.0.
- Working branch `lesson-01` starts at `d48dec0`. SDK 10.0.404 and EF CLI 10.0.15 confirmed.
- Restore, build and the single xUnit controller test passed on 2026-12-07. The build completed with zero warnings and errors.
- Kestrel HTTP checks and Edge browser checks passed. See RTM.MD for responses, navigation, keyboard focus and viewport measurements.
- Started `MSSQLLocalDB` (17.0.1000.7) outside the restricted environment and confirmed `Running`. The restricted query could not access its registry configuration.
- The rubric requires demonstrations of two independently authenticated requests competing for the last seat and a safe unexpected-error response. Both are pending.

## Lesson 02 checkpoint

- Branch `lesson-02` starts at verified Lesson 01 commit `17f4865`.
- Added the catalog models, SQL Server context, Development initializer, catalog and Details views, and SQL Server test fixture. Migration `20261207055359_InitialCemsCatalog` was verified against LocalDB.
- On 2026-12-08, restore and build passed with .NET SDK 10.0.405. The six SQL Server cases passed. Edge verified the catalog, Details, 404 responses, keyboard focus, responsive widths, and empty state. Completed the seed upgrade, restart, relational integrity, and query mutation exercises. See [RTM.MD](RTM.MD) for evidence.
- Development used UTC−04:00. Course approval of the time policy remains to be confirmed. Search, filtering, and pagination follow in Lesson 03.
