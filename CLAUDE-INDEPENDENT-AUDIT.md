# Auditoría independiente de CEMS (Claude)

**Fecha:** 2026-12-09. **Objeto:** `final-remediation` @ `e5ff175` (funcional `ce1ecd9`) y `artifacts/final-remediation/cems-release.zip`.

## 1. Dictamen

La aplicación funciona bien en local y resuelve correctamente lo más difícil: cupo concurrente, propiedad de eventos, revocación de Organizer y errores seguros. No hay ningún defecto crítico. Hay **1 hallazgo alto, 9 medios y 9 bajos**.

**La entrega hoy vale 0 puntos acreditables**, porque no existen repositorio público, URL ni videos. Con lo anterior resuelto, el alcance es 100 + 10.

| Pregunta | Respuesta |
|---|---|
| Pruebas | Debug 115/115 y Release 115/115, ejecutadas por Claude |
| SRS | 88 conformes en local, 17 parciales, 1 pendiente de despliegue (total 106) |
| Bonificaciones | Ambas reproducidas en local sobre el ZIP; ninguna grabada |
| Antes de desplegar | Resolver C01: en Production no hay roles ni Administrador, y UC-007 falla |

**Cómo leer la evidencia.** *Ejecutado*: lo reprodujo Claude. *Suite*: lo cubre una prueba que pasó hoy. *Inspección*: solo lectura del código. Nada de lo siguiente se ejecutó en GitHub ni en Azure.

## 2. Método

- ZIP Release descomprimido en Temp y arrancado en Production con HTTPS, SQL Server LocalDB, base propia creada con `artifacts/cems-migrations.sql` y cuentas ficticias.
- Cerca de 140 comprobaciones HTTP con relectura SQL, cookies y tokens antiforgery por cuenta.
- 500 eventos y 2.003 inscripciones para escala. Edge 158 y Chrome 158 a 1280, 390 y 320 px, 23 páginas.
- Mutación: 8 grupos de defectos introducidos en una copia en Temp.
- Se contrastaron rúbrica y SRS completos. De las lecciones 01–10 se revisaron requisitos, ejercicios, entregables y matrices de verificación; **no se leyeron íntegras línea por línea**.

### NOT VERIFIED

| Verificación | Motivo |
|---|---|
| Ejecución alojada de CI y CD | Sin repositorio en GitHub; publicar no está autorizado |
| Azure, URL, AC-012, rendimiento y RCSI en el host | Sin despliegue autorizado |
| Videos y enlaces de entrega | No existen |
| Clon limpio con `git clone` | Lo prohíben las reglas del repositorio; se compiló una copia de los archivos versionados, sin errores |
| Recorrido completo por teclado, lector de pantalla y zoom | Solo se muestreó el teclado en Login |
| Cobertura de líneas | No hay colector instalado |
| Lista exacta de los 709 archivos de OneDrive | No figura en los registros locales consultados |
| Duración del acceso de un Administrador revocado (C11) | No se midió; los 30 min son el valor por defecto |

## 3. Correcciones para Codex, por prioridad

| Orden | ID | Severidad | Corrección | Cierre verificable |
|---:|---|---|---|---|
| 1 | C01 | Alta | Procedimiento seguro y reproducible que cree los roles y el primer Administrador en Production | Base recién migrada → login de Administrador → conceder Organizer da 302 |
| 2 | C03 | Media | Límite de 256 caracteres en el email del alta | Email de 273 caracteres → formulario con error, no 500 |
| 3 | C02 | Media | Tratar como rechazo controlado las colisiones de categorías y roles | Los tres casos concurrentes sin ningún 500 |
| 4 | C09 | Media | Pruebas que detecten las mutaciones supervivientes | Cada mutación relevante hace fallar una prueba |
| 5 | C06 | Media | Volver a una página válida tras iniciar sesión desde un POST | POST con sesión caducada → login → Details, no 405 |
| 6 | C07 | Media | Páginas propias para 400, 404 y 405 | Las rutas listadas muestran página con navegación |
| 7 | C08 | Media | Confirmación y estilo destructivo al cancelar | Cancelar un evento exige un segundo paso |
| 8 | C04 | Media | Completar `RTM.MD` con el estado real | Sin estados obsoletos ni referencias a A02/A04 abiertos |
| 9 | C10 | Media | README con despliegue y rama `main` | Un tercero despliega siguiendo solo el README |
| 10 | C05 | Media | Regenerar el ZIP **al final**, desde un commit limpio | La revisión incrustada coincide con el commit publicado |
| 11 | C11–C19 | Baja | Según tiempo; primero C16 y C13 | Ver sección 4.3 |

C05 va al final porque cualquier corrección anterior invalida el ZIP. Dependen del propietario, no de Codex: GitHub, Azure, videos, CR-005 y zona horaria.

## 4. Defectos confirmados

### 4.1 Alta

**C01 — Production queda sin roles ni Administrador.** Afecta FR-ADM-002, UC-007, AC-007.
- *Lugar:* `src/CampusEvents/Program.cs:123` siembra solo en Development; `AdminUsersController.cs:63`; `docs/Lesson-10-Handoff.md`, aprobación paso 2.
- *Ejecutado:* tras aplicar las migraciones, `AspNetRoles` tiene 0 filas. Con un Administrador creado a mano en SQL pero sin el rol Organizer, `POST /AdminUsers/GrantOrganizer/{id}` responde **500**.
- *Contexto:* no sembrar es lo que pide la Lección 10. El defecto es que el handoff dice «aprovisionar» sin dar pasos ejecutables; la propia lección exige resolverlo antes de probar UC-007/008.
- *Solución:* script SQL idempotente y revisado que cree ambos roles y asigne Administrador a un Id verificado, o un comando de operador. Sin credenciales en Git ni endpoint público.

### 4.2 Media

**C02 — 500 por operaciones simultáneas.** AC-009, SRS §11. *Ejecutado:*

| Caso | Rondas con 500 | Lugar |
|---|---:|---|
| Crear un evento mientras se borra su categoría | 23/25 | `EventsController.cs:288` (y `:390` por inspección) |
| Conceder Organizer, 3 envíos a la vez | 10/10 | `AdminUsersController.cs:63` |
| Borrar una categoría, 3 envíos a la vez | 10/10 | `AdminCategoriesController.cs:188` |

Los datos quedan íntegros; falla la respuesta. Un doble clic puede provocar los dos últimos. *Solución:* capturar el error 547 en Create/Edit, `DbUpdateConcurrencyException` al borrar y la colisión al conceder.

**C03 — Email largo en el alta produce 500.** FR-ACC-001, §11. `RegisterViewModel` no limita el email y la columna de Identity es `nvarchar(256)`. *Ejecutado:* anónimo con 273 caracteres → 500. *Solución:* `[StringLength(256)]`.

**C04 — RTM no está completada.** Rúbrica, 5 puntos compartidos. Los 106 IDs están, sin faltantes ni sobrantes, pero el título dice «working draft» y hay estados falsos o viejos: BR-EVT-001 («Form validation remains pending»), UC-001 («cancelled direct links remain pending»), AC-009 («111 pruebas», A02) y referencias a A04 ya corregido.

**C05 — El ZIP declara otra revisión.** `CampusEvents.dll` lleva incrustado `39d8a30`, anterior a la remediación, porque se empaquetó antes del commit `ce1ecd9`. El comportamiento sí incluye las correcciones (revocación y logs comprobados), pero la trazabilidad SHA↔paquete es incorrecta.

**C06 — Sesión caducada más POST termina en 405.** FR-ACC-007. *Ejecutado:* `POST /Registrations/Register/1` sin sesión → login con `ReturnUrl=/Registrations/Register/1` → GET → **405 vacío**. La cookie caduca a las 8 h sin renovación, así que puede ocurrir en uso normal.

**C07 — Errores sin página.** §11. 0 bytes en `/noexiste` (404), `/AdminCategories/Edit/9999` (404), cancelar una inscripción ajena (404), `/Events/Publish/1` (405) y POST sin token (400). Edge muestra su propia página de error. *Solución:* `UseStatusCodePagesWithReExecute`.

**C08 — Cancelación irreversible con un clic.** NFR-USA-003. «Cancel Event» (Organizer y Administrator) no confirma y BR-EVT-007 impide deshacer. `.button-danger` no tiene color propio: se ve gris del navegador en las capturas. Borrar un borrador sí confirma.

**C09 — La suite no detecta defectos graves.** De 8 grupos de mutaciones aplicados juntos, **7 sobrevivieron** y solo falló 1 prueba de 115:

| Mutación | Resultado |
|---|---|
| `Mine` muestra inscripciones de **todos** los usuarios | **Sobrevive** |
| Sin antiforgery en roles y categorías | **Sobrevive** |
| Lista de Administrator en orden inverso y sin código 400 | **Sobrevive** |
| Cookie sin Secure ni HttpOnly | **Sobrevive** |
| Contraseña sin dígito obligatorio | **Sobrevive** |
| Sin captura de FK al borrar categoría | **Sobrevive** (solo alcanzable en carrera) |
| Sin captura del índice único User/Event | **Sobrevive** (el bloqueo la hace casi inalcanzable) |
| Sin aviso de evento cancelado | Detectada |

Las cinco primeras son carencias reales; las dos últimas supervivientes pueden ser equivalentes. Al aplicarse juntas, una mutación podría enmascarar a otra dentro de la única prueba fallida.

**C10 — README y Git no permiten reproducir el despliegue.** Rúbrica, 5 puntos compartidos. No existe la rama `main`, que es la que activa ambos workflows. El README no da comandos para los secretos, remite el despliegue a un handoff sin comandos y no tiene URL.

### 4.3 Baja

| ID | Hallazgo | Evidencia |
|---|---|---|
| C11 | Un Administrador revocado conserva acceso con su cookie | Ejecutado: GET 200 y concedió un rol tras borrar su membresía en SQL. La aplicación no ofrece revocar Administradores. Duración no medida; por defecto Identity revalida a los 30 min |
| C12 | Autenticación mejorable | Sin bloqueo de cuenta (12 fallos y entra; decisión documentada). Login 38 ms si la cuenta existe y 1–5 ms si no. La cookie copiada sigue válida tras logout. El límite de 5/min sí funciona |
| C13 | Faltan CSP, `X-Content-Type-Options` y `Referrer-Policy` | Cabeceras observadas. La Lección 09 pide revisarlas |
| C14 | Textos sin límite | Título de 20.000 caracteres aceptado; columnas `nvarchar(max)` |
| C15 | Un evento Published puede moverse al pasado y volver al futuro | Ejecutado. El SRS no lo prohíbe; conviene decidirlo |
| C16 | Interfaz y accesibilidad | Ver sección 8 |
| C17 | El log de fallo solo guarda la excepción externa | Caída de SQL → `InvalidOperationException`. Añadir tipo interno y número SQL, sin mensaje |
| C18 | `upload-artifact@v4` y `download-artifact@v4` atrasadas (existen v7 y v8) y etiquetas mutables | Todas las etiquetas usadas existen |
| C19 | El script de migración falla con `sqlcmd` por defecto | Error 1934 por QUOTED_IDENTIFIER; con `-I` funciona. Documentarlo |

A09 de Codex (listas sin paginar) sigue vigente: `Manage` con unos 500 eventos pesa 628 KB.

## 5. Riesgos teóricos (no reproducidos)

- **Azure SQL en pausa automática.** No hay `EnableRetryOnFailure`; la primera petición tras la pausa podría dar 500. No basta activarlo: las transacciones manuales exigen `CreateExecutionStrategy`. Para la demo: despertar la base antes y ampliar `Connect Timeout`.
- **LocalDB en el runner de GitHub** y límite de 35 min: sin comprobar.
- **IP del cliente detrás del proxy:** si se viera una sola, todos compartirían los 5 intentos por minuto.
- **Índices de Identity** mayores de 900 bytes (A11): improbable con los identificadores actuales.

## 6. Dependencias del despliegue y del propietario

Repositorio público con `main`; ejecuciones de CI y CD; Azure, URL y migración (AC-012); UC-001–008 en la URL; ambos videos con subtítulos; aprobación de **CR-005** (SRS v1.3.3 aprobado, v1.4.0 propuesto) y de la zona horaria; rendimiento en el host. Además, `CLAUDE.md`, `AGENTS.md` y estos informes serían públicos: conviene confirmar la política del curso sobre IA.

## 7. Comprobaciones de las áreas críticas

| Área | Resultado |
|---|---|
| Revocación de Organizer | **Conforme.** Misma cookie: 6 GET y 5 POST rechazados al instante, sin escritura; sigue como Participant; la reconcesión también es inmediata |
| Propiedad y 404 ajeno | **Conforme.** Respuesta idéntica a un ID inexistente, salvo el token. El doble rol no puede modificar eventos ajenos |
| Error 500 y logs | **Conforme.** Con SQL fuera de línea: 4 páginas con 500 genérico y referencia presente en el log. Sin base, instancia, emails, tokens ni contraseñas |
| Recuperación | A los 3 s de volver SQL aún daba 500; después 200. Causa no aislada |
| Persistencia | **Conforme.** Cookie y datos sobreviven al reinicio del proceso |
| Inyección y redirección | **Conforme.** XSS codificado, SQLi sin efecto, 4 redirecciones externas rechazadas, sobreescritura de dueño y estado ignorada |
| Rendimiento local | Catálogo 2–4 ms y Details 1 ms de mediana; máximo 10 ms |
| Dependencias | Sin vulnerabilidades conocidas según NuGet |
| Secretos e historial | Sin claves, bases ni binarios en los commits; las contraseñas halladas son ficticias de prueba |
| ZIP | SHA-256 correcto, CRC sin errores, 154 entradas; sin PDB, fuentes, TRX ni configuración Development |
| CI/CD | Inspección: CI previa obligatoria, checksum, OIDC y compuerta. Sin ejecutar |
| Arquitectura | Adecuada al curso: MVC, EF Core, Identity, sin frameworks prohibidos. `EventsController` (592 líneas) concentra demasiado |

### Azure SQL y RCSI

Azure SQL activa RCSI por defecto y LocalDB no; nadie lo había probado. Con `READ_COMMITTED_SNAPSHOT ON` en LocalDB, 4 sesiones compitieron por 1 plaza en 30 rondas: **siempre exactamente 1 inscripción**. El bloqueo `UPDLOCK, HOLDLOCK` es compatible. Esto no sustituye una prueba en Azure.

### Bonificaciones

1. **Última plaza: verificada en local.** 4 sesiones × 20 rondas, más 30 con RCSI, sin sobrecupo. También inscripción contra reducción de cupo (25) y contra cancelaciones (15), sin 500. **Riesgo de puntuación:** la rúbrica pide explicar una «database concurrency exception and conflict response», pero aquí el perdedor espera el bloqueo y recibe 302 con «No places are currently available», sin excepción. Conviene explicar el bloqueo, mostrar la captura del 2601/2627 como segunda defensa y consultar al profesor.
2. **Error seguro: verificada en local.** Fallo SQL real, 500 genérico, referencia correlacionada y log limpio.

## 8. Diseño visual y accesibilidad

**Bien:** sin desbordamiento horizontal en 23 páginas × 3 anchos, contraste mínimo 7,37:1 en las páginas propias, un H1 por página, etiquetas en todos los campos y foco visible de 3 px.

**Aspecto:** limpio pero básico. Inicio casi vacío y con texto antiguo («Events preview»), tarjetas muy dispersas en escritorio, avisos sin color y cabecera móvil de unos 285 px.

**Mejoras (C16):** enlace para saltar al contenido, `aria-current`, nombres únicos en botones repetidos («Cancel Event»), estilo de campo en categorías, color en avisos y separación antes de los botones.

## 9. Los 106 identificadores del SRS

C = conforme en local; P = parcial; D = pendiente de despliegue. FR-ADM-003 y UC-008 quedan sujetos a CR-005.

| Grupo | Total | Conforme | Parcial o pendiente |
|---|---:|---|---|
| FR-ACC | 7 | 002, 003, 005, 006 | P: 001 (C03), 004 (C12, por tiempos), 007 (C06) |
| FR-SRH | 9 | 001–009 | — |
| FR-EVT | 11 | 001–011 | — |
| FR-REG | 10 | 001–010 | — |
| FR-ADM | 7 | 001, 003–007 | P: 002 (C01, C02) |
| BR-AUT | 4 | 001, 002, 004 | P: 003 (C11) |
| BR-EVT | 10 | 001–010 | — |
| BR-REG | 6 | 001–006 | — |
| BR-CAT | 2 | 001–002 | — |
| NFR-SEC | 5 | 002–005 | P: 001 (C11) |
| NFR-PER | 2 | 002 | P: 001 (falta el host) |
| NFR-USA | 4 | 001, 002, 004 | P: 003 (C08) |
| NFR-ACC | 3 | 001, 003 | P: 002 (teclado solo muestreado) |
| NFR-REL | 3 | 001–003 | — |
| NFR-COM | 2 | 001–002 | — |
| UC | 8 | 001, 003–006, 008 | P: 002 (C03, C06), 007 (C01) |
| AC | 13 | 001, 003–006, 010 | P: 002, 007, 008 (redespliegue), 009 (C02, C03, C07), 011, 013 (C10). D: 012 |
| **Total** | **106** | **88** | **17 P + 1 D** |

FR-EVT-011 y los límites de hora exacta se apoyan en la suite; el resto de FR y BR se ejercitó además por HTTP/SQL o captura, salvo detalles menores.

## 10. Las once lecciones

| Lección | Resultado |
|---|---|
| 00 (SRS) | Implementado en local; CR-005 sin aprobar |
| 01–02 | Conforme |
| 03 | Conforme: paginación verificada, 433 de 433 eventos sin duplicados y en orden |
| 04 | Conforme, con C03, C06 y C12 |
| 05–06 | Conforme, con C08 |
| 07 | Conforme |
| 08 | Conforme, con C02; paginación administrativa sin prueba automática (C09) |
| 09 | Conforme en local; cabeceras (C13) y RTM (C04) por cerrar |
| 10 | Preparado; C01, C10 y todo lo alojado pendientes |

## 11. Puntuación según la rúbrica

| Bloque | Máx. | Acreditable hoy | Preparación técnica | Alcanzable |
|---|---:|---:|---:|---:|
| Solución, código y migraciones | 5 | 0 | 5 | 5 |
| Pruebas y RTM | 5 | 0 | 4 (C04) | 5 |
| CI | 5 | 0 | 5 | 5 |
| CD | 5 | 0 | 4 (sin ejecutar) | 5 |
| Historial, higiene, README y URL | 5 | 0 | 3 (C10) | 5 |
| Video demo | 50 | 0 | — | 50 |
| Video código | 25 | 0 | — | 25 |
| **Total** | **100** | **0** | **21/25 del repositorio** | **100** |
| Bonificación | +10 | 0 | Ambas listas para grabar | +10 |

- **Hoy: 0/100.** Sin enlaces, la rúbrica impone cero automático.
- **Estimación realista tras corregir y entregar: 93–100, más hasta 10.** Es juicio del auditor: los 75 puntos de video dependen de la grabación y no se pueden medir ahora.
- **Sin C01** peligra parte de los 16 puntos de UC-001–008 y 8 de los 25 del walkthrough, que necesitan Organizers en el host.
- Penalizaciones: −15 por leer guion o no mostrar el rostro; −10 por día tarde, hasta −50.

## 12. Incidentes durante la auditoría

**OneDrive (709 archivos).** A las 19:46 Claude ejecutó `dotnet build … --no-incremental` en el proyecto, dentro de OneDrive. Esa orden borra y regenera `bin` y `obj`. Es la causa casi segura del aviso: hay 1.034 archivos recreados entre 19:46:45 y 19:46:49, todos en `bin` u `obj`. No se pudo obtener la lista exacta de los 709. Ningún archivo versionado, informe ni ZIP cambió. El propietario eligió conservarlos. Desde entonces todo se compiló en Temp. *Prevención:* sacar el proyecto de OneDrive o compilar siempre fuera.

**Escritura en `.git`.** `git fsck --lost-found` creó dos archivos en `.git/lost-found`. Inocuo, pero contrario a la regla. No se ha tocado después.

**Permisos no cargados.** La sesión se inició en `C:\WINDOWS\system32`, así que `.claude/settings.json` no se aplicó y las restricciones dependieron de seguirlas manualmente. Las próximas sesiones deben abrirse en la carpeta del proyecto.

**Bases de datos.** Se eliminaron `CemsClaudeAudit01` y `CemsClaudeAudit01b` (creadas por Claude) y la huérfana `CemsL02Test_af7a4d64…`, autorizada. La suite crea y elimina las suyas. `CemsDevelopment` no se tocó.

## 13. Evidencia

Temporal, en `C:\Users\iande\AppData\Local\Temp\claude\s\901100496969\scratchpad`; puede desaparecer al limpiar Temp.

| Archivo | SHA-256 |
|---|---|
| `tr-Debug\claude-Debug.trx` (115/115, en el proyecto) | `25258813…d9ccc` |
| `tr-base\claude-Release.trx` (115/115, en Temp) | `515f5b6d…87b70` |
| `tr-mut\mut.trx` (114/115, con mutaciones) | `c2954e94…c669a` |
| ZIP Release auditado | `36B363DECF70626868F6B16539C112419C72E43801FFF9A39F19E6643E37268D` |

Guiones `t1.mjs`–`t5.mjs` y `shots.mjs`, y capturas en `shots`, en la misma carpeta. Dos guiones marcaron fallos propios, aclarados al repetirlos: comparar páginas con token variable y truncamiento de `sqlcmd`.
