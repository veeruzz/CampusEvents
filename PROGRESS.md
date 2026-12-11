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
| Tarea | Validación obligatoria en producción realizada. Publicación documental autorizada por el propietario. |
| Base | final-remediation-02, HEAD 4144a7fb663868c5d2026b7eb2de9e0dcb4edf7d, commit funcional ef7eac35484159d193ddc67855d09fd4e327d7d1 |
| Actualizado | Validación funcional, persistencia y rendimiento en Azure. |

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

## Publicación y CI en GitHub

- Publicado el checkpoint `760241be7eb162ef22820c8624c0ea59a5afada9` como `main`. El clon público sin asistente de credenciales devolvió el mismo SHA. [Repositorio](https://github.com/veeruzz/CampusEvents)
- CI alojado exitoso en 11 min 36 s, con compilación Release, pruebas SQL Server y carga del TRX y ZIP. `CEMS_DEPLOY_ENABLED` está ausente y el trabajo de Azure quedó omitido. [Ejecución](https://github.com/veeruzz/CampusEvents/actions/runs/48718975404)

## Checkpoint de Azure y CD

- Azure for Students está activa y mantiene el límite de gasto en `On`. Los proveedores `Microsoft.Web`, `Microsoft.Sql` y `Microsoft.ManagedIdentity` están registrados.
- El propietario seleccionó **Central US**. Azure confirmó App Service **Windows F1** gratuito, runtime **.NET 10 LTS** para Windows y Azure SQL Database **Basic**, 5 DTU y 2 GB.
- SQL Basic tiene una tarifa de catálogo de **USD 0,161 por día** en Central US. El costo recurrente máximo estimado de la configuración prevista es **USD 4,991 por un mes de 31 días**, sin complementos de pago.
- Zona de Production acordada: `America/Puerto_Rico`. CD sigue desactivado, con `CEMS_DEPLOY_ENABLED` sin configurar. Esta fase se cerró sin aprovisionar recursos ni iniciar consumo de crédito.
- Próxima tarea, previa autorización: aprovisionar en Central US el grupo `rg-cems-veeruzz`, el plan `asp-cems-veeruzz-f1`, la Web App `cems-veeruzz`, el servidor SQL `sql-cems-veeruzz`, la base `cemsdb` y la identidad administrada `id-cems-veeruzz-cd`. La selección de región no constituye autorización de aprovisionamiento.

### Intento autorizado de aprovisionamiento

- Se creó únicamente `rg-cems-veeruzz` en `centralus`. El grupo quedó en `Succeeded` y el inventario confirmó que está vacío. El plan Windows F1 fue rechazado con `RequestDisallowedByAzure`.
- La política de la suscripción `Allowed resource deployment regions` permite `westus2`, `spaincentral`, `francecentral`, `chilecentral` y `switzerlandnorth`. El catálogo regional consultado antes no reflejaba esta restricción. La comprobación previa de West US 2 mostró SQL Basic no disponible.
- Azure confirmó que el límite de gasto continúa en `On`. Azure CLI no devolvió el saldo estudiantil. El script de migraciones revisado sigue disponible con SHA-256 `39893415CBF366CB4E972ACB71168EFDEC3FC3DF68CEFD4B75EA27E18F8CFCEC`. La configuración de Production `America/Puerto_Rico`, las conexiones SQL y la federación OIDC quedan pendientes del host y la base autorizados. CD sigue desactivado.
- Se autorizó usar Spain Central con el grupo existente. La creación del plan `asp-cems-veeruzz-f1` solicitó F1, pero Azure creó un plan Linux. La lectura directa del recurso en ARM confirmó `sku.name=F1`, `sku.tier=Free`, `reserved=true` y cero aplicaciones. El inventario general y la respuesta inicial mostraron el SKU discrepante `U13`. Azure rechazó la Web App Windows por incompatibilidad con el plan. Se conservó el grupo y se detuvo el aprovisionamiento. Queda pendiente autorización para sustituir exclusivamente el plan vacío y confirmar el saldo antes de crear SQL Basic. CD sigue desactivado.
- Con autorización expresa se eliminó el plan Linux tras comprobar en ARM que era F1 Free y tenía cero aplicaciones. Se recreó por ARM con `reserved=false`. ARM confirmó F1 Free, Windows, Spain Central y `Succeeded`.
- Se creó `cems-veeruzz`, en estado `Running`, con runtime `v10.0`, HTTPS obligatorio, TLS mínimo 1.2, Production y `America/Puerto_Rico`. Azure asignó `cems-veeruzz.azurewebsites.net`. También se creó `id-cems-veeruzz-cd` en Spain Central. El hostname corresponde al host aprovisionado y queda pendiente verificar la aplicación tras el despliegue. CD sigue desactivado y SQL Basic espera confirmación del saldo.


### SQL de Production y preparación del primer despliegue

- El propietario confirmó el saldo estudiantil antes del aprovisionamiento. En Spain Central, Azure SQL dejó `cemsdb` Online en Basic, 5 DTU y 2 GB. El límite de gasto permanece activado. La Web App usa HTTPS obligatorio y `America/Puerto_Rico`.
- Se verificó el SHA-256 autorizado de `cems-sql-production-resume.ps1` (`ECC9AEAD4F1A72354AD35FAC1AA00D8220C795224A09510DE8A2721A8B16400A`). El script terminó con código 0. El historial SQL pasó de 0/4 a 4/4 migraciones. Se verificaron lectura y escritura con permisos limitados y rollback, y la configuración segura de la conexión en App Service. Se eliminó la regla de firewall temporal del operador. Permanecen las reglas de las dos IP de salida de la Web App.
- GitHub: el entorno `production` admite solo `main`, define `AZURE_WEBAPP_NAME=cems-veeruzz` y tiene los tres secretos requeridos por Azure Login. Azure: la identidad `id-cems-veeruzz-cd` tiene federación con GitHub Actions para ese entorno, con los identificadores de propietario y repositorio verificados y audiencia `api://AzureADTokenExchange`. Su rol Website Contributor se limita a la Web App.
- El workflow publicado en `main` (`760241be7eb162ef22820c8624c0ea59a5afada9`) coincide con el local. Requiere CI, verifica el SHA-256 del ZIP, solicita el token OIDC y comprueba por HTTPS que `/Events` devuelve HTTP 200 con el catálogo. [Ejecución exitosa de CI](https://github.com/veeruzz/CampusEvents/actions/runs/48718975404).
- `CEMS_DEPLOY_ENABLED` sigue ausente del repositorio y del entorno `production`. Pendiente autorización para configurarlo como variable del repositorio, lanzar el workflow en `main` y verificar el primer inicio de sesión OIDC, el despliegue y el catálogo público.

### Primer despliegue de producción

- Con autorización del propietario se configuró la variable del repositorio `CEMS_DEPLOY_ENABLED=true` y se inició el workflow desde `main`. [Ejecución 48837200272](https://github.com/veeruzz/CampusEvents/actions/runs/48837200272).

- Resultado: CI y CD exitosos para `760241be7eb162ef22820c8624c0ea59a5afada9`. GitHub Actions verificó el SHA-256 del ZIP, autenticó mediante OIDC, desplegó en la Web App existente y validó el catálogo.
- Una solicitud HTTPS independiente a [`/Events`](https://cems-veeruzz.azurewebsites.net/Events) devolvió HTTP 200 y el encabezado esperado del catálogo. Se usaron los recursos y permisos existentes, con el presupuesto estimado de hasta $4,991 en un mes de 31 días.


### Validación funcional en producción

URL: [catálogo HTTPS de CampusEvents](https://cems-veeruzz.azurewebsites.net/Events). Revisión desplegada `760241be7eb162ef22820c8624c0ea59a5afada9`.

| Requisito | Evidencia en producción |
|---|---|
| UC-001 | Catálogo y detalle públicos, búsqueda por título y ubicación, filtro por categoría y orden cronológico, con dos eventos ficticios publicados. |
| UC-002 | Alta ficticia, desafío al abrir Mine, inicio de sesión, retorno a Mine, refresco, cierre y nuevo desafío. |
| UC-003 | Inscripción confirmada y visible en Mine. |
| UC-004 | Consulta de la inscripción propia, cancelación y retiro de la acción de cancelación en Mine. |
| UC-005 | Borrador, edición, publicación, rechazo al consultar un borrador ajeno, cancelación por el propietario y borrado de otro borrador con verificación HTTP 404 posterior. El primer borrado devolvió HTTP 503 y dejó intacto el borrador de prueba original. |
| UC-006 | El organizador vio el participante y el cupo restante. Otro organizador recibió HTTP 404. |
| UC-007 | Alta, edición y borrado de categoría de prueba. Concesión y revocación de Organizer. El acceso de prueba se denegó en una sesión existente y en una nueva tras la revocación. |
| UC-008 | La vista de administración mostró eventos de dos organizadores. Se canceló un evento publicado ajeno y se comprobó que el registro siguió visible con estado Cancelled. |
| AC-008 | Cuenta ficticia, evento publicado e inscripción persistieron tras el reinicio de App Service. El primer ensayo de cuenta registró HTTP 503 durante la recuperación. Se verificó HTTP 200 al repetir el ensayo y volver a iniciar sesión. |
| AC-012 | Flujos de visitante, participante, organizador y administrador demostrados por HTTPS en Azure, con el despliegue de la Lección 10. |
| NFR-PER-001 | Azure SQL confirmó 500 eventos y 2.000 inscripciones vigentes. En condiciones de un usuario, 30 peticiones HTTPS al catálogo y dos detalles devolvieron HTTP 200 en 180–707 ms. Otras 15 navegaciones en Edge midieron 322–996 ms hasta `loadEventEnd`, todas HTTP 200, por debajo de unos 2 s. Se verificó la retirada de los dos lotes temporales de rendimiento y sus reglas temporales de firewall. |

La inicialización puntual comprobó cero membresías Administrator antes de usar el ZIP publicado y el comando documentado. La membresía ficticia se verificó en SQL. Se retiró la regla SQL temporal y no se instaló un inicializador permanente. Las credenciales se protegieron localmente con DPAPI. Se revocaron los roles Organizer de las cinco cuentas de prueba usadas en los ensayos.

Evidencia local en `artifacts/production-validation/`. Registros principales `functional-5f22162566.jsonl`, `functional-0316068db7.jsonl`, `performance-7a56c8275f70.jsonl`, `performance-d202294ff93b.jsonl` y los dos registros de la validación inicial. El manifiesto conserva el SHA-256 de los archivos. No se crearon recursos ni se cambiaron planes. El propietario autorizó publicar únicamente README.MD y PROGRESS.md.

## Reverificación definitiva de Claude: 2026-12-11

Decisión: **GO LOCAL.** Informe vigente: [CLAUDE-FINAL-REVERIFICATION.md](CLAUDE-FINAL-REVERIFICATION.md). Prevalece sobre la sección siguiente, que es histórica.

- 147/147 en Release y Debug. ZIP `63CD2678…5B7C2` probado en local. El único fallo de la prueba dinámica fue del guion, no de la aplicación.
- C01–C19 y A1–A6: cerrados en local, salvo C12 y C15.
- **Decisiones del propietario, 2026-12-11.** C12: riesgo residual aceptado para el alcance académico; **no corregido técnicamente**; la revocación individual de sesiones queda como mejora futura. C15: comportamiento actual aceptado según el SRS y la Lección 09, incluida la consecuencia sobre las inscripciones; sin reglas nuevas.
- No se recomienda otra remediación. Codex sigue inactivo.
- **Siguiente paso:** el propietario consulta al profesor y autoriza, por separado, GitHub y Azure. Aún no es entregable: faltan repositorio público, URL y videos.

## Auditoría de Claude: estado al cierre del 2026-12-10

Auditoría local **terminada**. Decisión: **NO-GO para entregar hoy; CONDITIONAL GO para corregir y publicar.**

- [CLAUDE-REVERIFICATION.md](CLAUDE-REVERIFICATION.md): estado de C01–C19, pruebas, lista priorizada para Codex y evidencias. Prevalece sobre esta sección si difieren.
- [FINAL-ACCEPTANCE.md](FINAL-ACCEPTANCE.md): decisión, condiciones, preguntas para el profesor y estimación académica.

### Punto exacto de reanudación

1. Codex espera, sin tomar el turno, hasta que se cumplan las tres condiciones del tablero.
2. Después, Codex corrige C02, A1, C04, C10 y A2, y **también C09 y los demás hallazgos de accesibilidad (A3–A6)**, por decisión del propietario, y regenera el ZIP. Claude reverifica. C12 y C15 esperan decisión del propietario.
3. El propietario consulta al profesor (bonificación 1, SRS, zona horaria, uso de IA) y autoriza GitHub y Azure.
4. Pendiente de autorización: limpiar catálogos temporales y archivos de Temp, y detener CEMS en 7464.

### Resultados

| Comprobación | Resultado |
|---|---|
| Regresión Release | 137/137, incluidas las 115 históricas |
| ZIP | SHA-256 `0601B1A72F59D55EDD5A7B47C12AEBCC53A71F1D73F7F4A9D0926EC246093961`; 144/144 archivos idénticos al compilado |
| Escenario integral (`v1.mjs`) | 181/183. Un fallo real (C02); el otro fue de la propia prueba |
| Bootstrap concurrente | 20/20 en 3 rondas |
| Bonificación 1 (última plaza) | 25/25 rondas, sin sobrecupo. La rúbrica pide mostrar una excepción de concurrencia; aquí el perdedor espera el bloqueo y recibe un rechazo sin excepción |
| Bonificación 2 (error seguro) | `b3r2.mjs offline`, 37/37: cuatro 500 genéricos, con y sin sesión, correlacionados con el log; recuperación en 5 s |
| Revocación de Administrator | `b3r2.mjs revoke`, 29/29; rol restaurado a `b@example.test`. POST con sesión nueva: NOT VERIFIED, aceptado por el propietario |
| Controles negativos del clasificador | 85/86. `03-admin-list` acepta cualquier `Assert.True() Failure`. Las 12 fallas reales se atribuyen cada una a un solo grupo |
| Mutaciones puntuales | 19 de 21 detectadas; 2 sobreviven |
| Visual y accesibilidad (Edge) | 98/103; los 5 fallos tienen una sola causa (A3). Reflow por emulación: el zoom real queda NOT VERIFIED. No equivale a conformidad WCAG |

### C01–C19, clasificación final en local

- **CLOSED en local:** C01, C03, C05, C06, C07, C08, C11 (con la limitación aceptada), C14, C17, C19.
- **PARTIAL:** C02, C04, C09, C10, C12, C13, C16. C09 baja de CLOSED: sobreviven mutaciones relevantes.
- **OPEN:** C18. **Pendiente de decisión del propietario, no aceptado:** C15. Tampoco está aceptado C12.

### Hallazgos por corregir (para Codex, cuando el propietario lo autorice)

| Prioridad | Hallazgo | Criterio de cierre y prueba de regresión |
|---|---|---|
| Alta | **C02.** Editar una categoría mientras se borra da HTTP 500 (39 de 40 rondas); datos íntegros. `AdminCategoriesController.cs:127-138` no captura `DbUpdateConcurrencyException` | Respuesta controlada, nunca 500. Prueba HTTP con borrado entre la lectura y el guardado |
| Alta | **A1.** Identity 10.0.15 con aviso moderado `GHSA-47j5-f64q-w7xc` (NU1902), sin registrar. Impacto en CEMS no evaluado | Actualizar a la versión corregida o documentar la excepción. Compilación sin NU1902 y suite completa |
| Media | **A2.** Foco invisible en botones azules (blanco sobre blanco); enlaces a 2,3–2,5:1. `site.css:28` y `:526`. El color de `:28` procede de la Lección 01 | Indicador de al menos 3:1. Repetir el recorrido con Tab |
| Media | **C12.** Una cookie copiada sigue válida tras cerrar sesión | Pendiente de decisión del propietario: corregir o aceptar por escrito. Si se corrige, prueba con la cookie antigua |
| Media | **C04, C10.** RTM con estados obsoletos; README sin URL, sin comandos de secretos y con una rama `main` que no existe | Contrastar cada fila y comando con el estado real |
| Baja | **A3.** `/Admin/Events` se desborda con un título de 200 caracteres sin espacios. `.management-card h2`, `site.css:564`, sin `overflow-wrap` | Sin desplazamiento horizontal a 320, 390 y 1280 px |
| Baja | **C13 / A4.** La CSP bloquea el `display:none` en línea del resumen de validación: viñeta roja vacía en Events/Create y Edit | Sin viñeta ni avisos CSP en consola |
| Baja | **A5.** Errores de formulario sin `aria-invalid` ni `aria-describedby`; botones repetidos sin nombre único; sin `aria-current` | Comprobarlo en el HTML generado |
| Baja | **A6.** La cabecera de Administrator ocupa 330 px a 320 px de ancho. Estético, no funcional | Revisión visual |
| Baja | **C18.** `upload-artifact` y `download-artifact` en v4 (la Lección 10 también usa v4) | Actualizar, o justificar |

**Huecos de cobertura, no defectos demostrados.** Ninguna prueba falla si se quita: el número SQL del log (`k-log-sql-number`); ni si se quitan a la vez (`s-combined-full-suite`, 137/137) la captura de FK en Edit de evento, el estado en Admin/ConfirmCancellation, los límites de C14 en título/ubicación, descripción y login, el bloqueo exclusivo y la guarda de Production del bootstrap, el hash de igualación de tiempo y HSTS. Codex debe añadir una prueba específica para cada una que se quiera proteger.

### Pendiente y limitaciones

- **Pruebas:** zoom real; GitHub, CI/CD alojado, Azure y URL (AC-012); videos.
- **Lecciones:** 00, 01 y 10 leídas íntegras; 02–09 solo en parte. No se puede afirmar una revisión completa de las once.
- **SRS:** la Lección 09 trata v1.4.0/CR-005 como aprobada; `CLAUDE.md` como propuesta. Consultar al profesor.
- **Dato alterado:** la prueba de teclado inscribió a `p4@example.test` en el evento 82 pero canceló **otra** inscripción suya. Solo afecta al catálogo temporal `main`.
- **Metadatos y datos:** en las pruebas `revoke` y `offline`, las 11 huellas de datos de `main` y de `empty` quedaron idénticas. De `CemsDevelopment` solo se comprobaron los metadatos; sus datos son NOT VERIFIED.

### Recursos que permanecen activos

| Recurso | Detalle |
|---|---|
| Proceso 26816 | CEMS en `https://localhost:7464`, catálogo `empty`. Los procesos 47000 y 38424 ya no existen; 7463 está libre |
| LocalDB | `MSSQLLocalDB` arrancada |
| Catálogo `main` | `CemsReverify_bdeb1c12aa4e403283c3e73ac2070cce`, ONLINE |
| Catálogo `empty` | `CemsReverify_44acc57bc72f480fa16997a3e0bf4670`, ONLINE |

Ningún Edge, Node ni proceso de pruebas de la auditoría sigue abierto, y no hay catálogos `CemsL02Test_*` residuales. `CemsDevelopment` está ONLINE. La limpieza requiere autorización. Si se reinicia el equipo, la aplicación se detendrá; los catálogos se conservan.

### Evidencias

**Respaldo persistente:** `C:\Users\iande\CampusEvents-Evidencias\2026-12-10-reverificacion`, con 355 archivos verificados. `MANIFIESTO-SHA256.csv` tiene SHA-256 `A1EE6E3B080FC4E34CB3A4E971CAC9F3E91AE7455CE42EF5DCE69063FCE31A3C`. Las rutas de la tabla están en su subcarpeta `reverificacion`. Los originales siguen en `C:\Users\iande\AppData\Local\Temp\claude\s\609741316844\scratchpad`, que Windows puede borrar.

| Evidencia | Ubicación y SHA-256 |
|---|---|
| Regresión | `tr\reverify-Release.trx` |
| Mutaciones 1–7 | `mut\results.json` `69A3F86A977653A3AD6948AF4F146F03F9C24BAC8FD998317B7D9EC050D95CDD`. Muestra `k-challenge-return` como ERROR por un fallo de consola; su TRX confirma que fue detectada |
| Mutaciones 8–21 | `mut\results-2.json` `4F2734CC50B0F891473E18B260A6C26BE4FCA850862D4E303CF5E8AFC68BCF71` |
| TRX de mutaciones | `mut\trx\` (21) |
| Visual | `w\shots-1796882174308\` (67 capturas); `w\logs\vis.mjs-1796882209382.json` `7DFA7788781792939C588083E8D64F9C116425D6F6A6E91F5DF3F7047D1A9BF5` |
| `check`, `revoke` y `offline` del 2026-12-10 | Archivos y SHA-256 en `CLAUDE-REVERIFICATION.md`, sección 8 |
| `b3.mjs check` fallido | `w\logs\b3.mjs-1796883701777.json` `3995FBEAEB09979C37BE3D9B9D1686F0BB517FF3969EE8D5AE988F4B93A52133` |
| Escenarios HTTP | `w\logs\v1.mjs-1796880388594.json`, `v2.mjs-1796880592014.json`, `b2.mjs-1796878867127.json` |

## Plan de remediación definitiva

| Hallazgos | Trabajo y evidencia requerida |
|---|---|
| C02, C17, bonificaciones | HTTP determinista y SQL real, estado persistido, referencia y diagnóstico acotado |
| A1, C18 | Aviso y versiones oficiales, auditoría NuGet y comprobación local del workflow |
| C09, C14 | Aserciones históricas, controles negativos y resultados individuales por mutación |
| A2–A6, C13, C16 | HTML y validación HTTP, navegador autenticado, teclado y tamaños; registrar límites de zoom y lector |
| C04, C10 | 106 filas contrastadas, README ejecutado en copia local fuera de OneDrive |
| C12, C15 | Presentar opciones y recomendación antes de cambios de sesión o de reglas |
| Armado de Release | Suite Debug y Release, commit limpio, ZIP y SHA-256; CI/CD, Azure y videos requieren evidencia externa |

### Resultados locales de la remediación definitiva

- C02 devuelve HTTP 404 cuando otra conexión elimina la categoría entre la lectura y el UPDATE. La prueba HTTP determinista comprueba la respuesta y la integridad en LocalDB.
- A1 actualiza Identity y EF a 10.0.16, con `net10.0`. NuGet no devolvió avisos para dependencias directas o transitivas. C18 actualiza las acciones de artefactos a upload v7 y download v8.
- C09 detectó 22 grupos de mutación por separado, con siete controles del clasificador. Se conservaron las 115 pruebas originales y sus aserciones. El Release corregido pasó 147 casos.
- A2–A6 y C13 se verificaron en Edge en las páginas y tamaños indicados en la RTM. El foco medido tuvo un contraste mínimo de 7,37:1. Zoom real y lector de pantalla siguen sin verificar.
- El primer ensayo de la bonificación de errores detectó que el 500 autenticado mostraba el correo de la cuenta. El layout corregido excluye la navegación y el estado de cuenta de esa página. El ensayo posterior verificó las dos bonificaciones, seis huellas de tablas intactas, cero infracciones de restricciones, catálogo ONLINE y puerto de ensayo libre. Se conserva la discrepancia del código de salida del lanzador junto con el informe y la comprobación SQL posterior.
- C04 y C10 se actualizaron en la RTM y el README. Las decisiones de C12 y C15 se presentan en [Final-Remediation-Decisions.md](docs/Final-Remediation-Decisions.md). Los resultados de la edición local, el empaquetado y los elementos pendientes de comprobación externa figuran en la [RTM](RTM.MD).

### Cierre y entrega del turno

- Commit funcional `ef7eac35484159d193ddc67855d09fd4e327d7d1`, árbol `9e62e4f97b5d13df99c3394e811fb4cb97946558`. El clon limpio pasó 147/147 en Debug y Release. Se verificaron 441 aserciones históricas, además de la presencia de los 115 casos.
- ZIP definitivo `cems-release-ef7eac3.zip`, 144 entradas, SHA-256 `63CD26782F8540A3263745C290A2E52CB1601FEAE79B1BB2D32247C957C5B7C2`. El paquete extraído sirvió el catálogo local en HTTPS. Se verificaron los tres ZIP históricos.
- Respaldo persistente `C:\Users\iande\CampusEvents-Evidencias\2026-12-10-remediacion-definitiva-ef7eac3`. Coinciden los 136 originales y sus copias. El manifiesto abarca 137 archivos y su SHA-256 es `12A0E3D0062BF6DCB90B3599574A606065E0647DA9538C4DEA1BBB7BEFAD400D`. También se verificaron los 355 archivos del respaldo histórico.
- El estudio del lanzador reprodujo el ExitCode ausente y verificó la corrección con procesos de salida conocida. Zoom real, lector de pantalla y comprobaciones alojadas siguen pendientes. Se entrega el turno en estado **LIBRE**. [Informe definitivo](docs/Definitive-Remediation.md)
