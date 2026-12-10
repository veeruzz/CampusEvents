# CEMS progress

## Lesson 00–01 checkpoint

- The 12 instructor Markdown files are available in the sibling `../FullStack` folder. The capstone rubric is v1.2.0 and the SRS is v1.4.0.
- Working branch `lesson-01` starts at `d48dec0`. SDK 10.0.404 and EF CLI 10.0.15 confirmed.
- Restore, build and the single xUnit controller test passed on 2026-12-07. The build completed with zero warnings and errors.
- Kestrel HTTP checks and Edge browser checks passed. See RTM.MD for responses, navigation, keyboard focus and viewport measurements.
- Started `MSSQLLocalDB` (17.0.1000.7) outside the restricted environment and confirmed `Running`. The restricted query could not access its registry configuration.
- This initial checkpoint left the last-seat and safe-error scenarios open. Their local verification is recorded below.

## Lesson 02 checkpoint

- Branch `lesson-02` starts at verified Lesson 01 commit `17f4865`.
- Added the catalog models, SQL Server context, Development initializer, catalog and Details views, and SQL Server test fixture. Migration `20261207055359_InitialCemsCatalog` was verified against LocalDB.
- On 2026-12-08, restore and build passed with .NET SDK 10.0.405. The six SQL Server cases passed. Edge verified the catalog, Details, 404 responses, keyboard focus, responsive widths, and empty state. Completed the seed upgrade, restart, relational integrity, and query mutation exercises. See [RTM.MD](RTM.MD) for evidence.
- Development used UTC−04:00. Course approval of the time policy remains to be confirmed. Search, filtering, and pagination follow in Lesson 03.

## Lesson 03 checkpoint

- Branch `lesson-03` starts at `d2f04a0`. The public catalog has SQL Server search, Category filtering, bounded pagination with sizes 10, 25, and 50, and an explanatory HTTP 400 for explicit invalid sizes.
- The 21-case LocalDB suite and the Edge browser scenarios for navigation, filters, query boundaries, focus, and responsive layout passed. The ordering and Next-link exercise was restored before committing. See [RTM.MD](RTM.MD).

## Lesson 04 checkpoint

- Branch `lesson-04` starts at `cfc9eae`. Identity registration, sign-in, sign-out, and participant authorization are in place, with Development-only role provisioning and the non-destructive Identity migration.
- The complete 30-case SQL Server suite passed. Edge HTTPS checked the three account types and logout, and the disposable migration exercise confirmed existing ownership and rejected a conflicting legacy email before assigning roles. Development credentials are configured outside Git. See [RTM.MD](RTM.MD).

## Lesson 05 checkpoint

- Branch `lesson-05` starts at `8344e14`. Organizer-only management, validated create and edit forms, server-assigned ownership and Draft status, and the Location exercise are complete.
- The 42-case LocalDB suite passed, including the independent equal-time boundary and foreign-owner Write denial. Edge HTTPS and a SQL readback verified create, edit, eligibility, and responsive rendering. See [RTM.MD](RTM.MD).

## Lesson 06 checkpoint

- Branch `lesson-06` starts at `dafc0ff`. Verified guarded publication and cancellation, deletion confirmation, Published editing, direct Cancelled Details, and owner-scoped Draft previews.
- All 66 SQL Server cases passed. Edge HTTPS and SQL readback verified lifecycle results and responsive management. The separate Organizer-only Draft preview preserves the public Draft 404 and verifies foreign-owner denial. See [RTM.MD](RTM.MD).

## Lesson 07 checkpoint

- Branch `lesson-07` starts at `e0fb347`. Registration data, live availability, protected registration/cancellation, My Registrations, and Registration-dependent Organizer rules are implemented.
- All 83 SQL Server cases passed, including two independently authenticated HTTP requests for one remaining place. Edge HTTPS demonstrated lock waiting, confirmation, and cancellation with SQL readback. See [RTM.MD](RTM.MD).

## Lesson 08 checkpoint

- Branch `lesson-08` starts at `d301331`. Organizer rosters, bounded Administrator Event oversight with SQL-derived counts, Organizer membership management, and Category CRUD and integrity are implemented.
- All 99 LocalDB cases passed. Edge HTTPS and SQL readback checked administrator counts, owner roster access, category migration and validation, and cancellation preserving ownership and registrations. See [RTM.MD](RTM.MD).

## Lesson 09 checkpoint

- Branch `lesson-09` starts at `c756dd1`. Release and the post-restoration build each passed all 111 SQL Server cases. Verified controlled parallel writers, the safe Production 500 and correlation reference, bounded HTTP/security diagnostics, account-rate limits, two major browsers, and LocalDB backup and restore.
- Local Release ZIP and checksum produced following the successful tests. The restored Home endpoint returned HTTP 200 from the published output. The reusable CI gate is committed as configuration. GitHub-hosted execution, production time approval and cloud deployment remain pending. See [RTM.MD](RTM.MD).

## Lesson 10 local preparation

- Branch `lesson-10` starts at `7426eeb`. Prepared the gated hybrid deployment workflow, approval and operations handoff, and demonstration checklist. Local workflow validation and Release checksum checks passed. The idempotent migration script applied twice to a disposable database with four migration entries.
- Final Release regression passed 111 of 111 cases. Hosted workflow runs, remote publication, Azure resources and live URL verification remain outside this local checkpoint.

## Final remediation

- Branch `final-remediation` starts at `39d8a30`. The original audit is retained in [FINAL-AUDIT.md](FINAL-AUDIT.md).
- Debug and Release builds reported zero warnings and errors. Both complete LocalDB runs passed 115 of 115. Revoked Organizer permissions were denied on GET and POST with existing and fresh cookies. A committed Event remained unchanged.
- Revalidated the two local bonus scenarios against the new Release. Two independent HTTPS sessions competed for one seat and SQL retained one Registration. A real SQL connection failure returned a correlated HTTP 500 without the protected fields in the tested log sink.
- The release bundle and checksum passed local inspection. Publication, deployment, institutional decisions, hosted workflow runs, and videos remain pending. See [FINAL-REMEDIATION.md](FINAL-REMEDIATION.md).

## Coordinación entre agentes

Codex y Claude comparten este único checkout. Este tablero es la referencia común desde el 2026-12-09.

| Campo | Valor |
|---|---|
| Turno de escritura | **LIBRE** |
| Tarea | Reverificación independiente de la segunda remediación C01–C19 |
| Base | final-remediation-02, Release funcional en 0dfffcb |
| Actualizado | Debug y Release 137/137, ambas bonificaciones locales y evidencia visual pública conservadas |

**Roles.** Codex implementa y corrige. Claude audita sin modificar código, pruebas, workflows ni Release. El propietario decide los cambios de rol, las autorizaciones y las discrepancias.

**Protocolo de turno**

1. **Comprobar.** Ejecutar `git status -sb` y leer este tablero. Si el turno es del otro agente o hay cambios ajenos sin commit, detenerse y avisar al propietario. Solo se permite leer.
2. **Tomar.** Cambiar el turno a `CODEX` o `CLAUDE`, con tarea y base. Compilar, probar y editar requieren el turno, porque `bin/`, `obj/` y LocalDB son compartidos.
3. **Trabajar.** Un solo agente activo. Sin clones ni worktrees permanentes. No descartar, guardar en stash ni reescribir trabajo ajeno.
4. **Ceder.** Dejar el árbol limpio con un commit autorizado, o listar aquí los archivos pendientes. Registrar resultado y siguiente paso, y volver a `LIBRE`.

Un turno que parezca abandonado solo lo libera el propietario. Los procesos abiertos de un agente no equivalen a tener el turno.

**Flujo de hallazgos.** `FINAL-AUDIT.md` y `FINAL-REMEDIATION.md` se conservan intactos como evidencia histórica de Codex. Claude registra sus hallazgos exclusivamente en `CLAUDE-INDEPENDENT-AUDIT.md`, con IDs `C01`, `C02`…. Codex no edita ese archivo: anota aquí la disposición de cada ID y actualiza `RTM.MD` con la evidencia. Claude reverifica y Codex no cierra sus propias correcciones. Antes de abrir o corregir algo, buscar su ID para no duplicarlo.

- La matriz C01–C19, las diferencias entre clasificación inicial y reclasificación, las evidencias de Release y los riesgos pendientes figuran en [SECOND-REMEDIATION.md](SECOND-REMEDIATION.md).
- Las validaciones alojadas de GitHub, Azure y los recorridos completos de accesibilidad quedan pendientes. Claude puede tomar el turno para reverificar el checkpoint local.
