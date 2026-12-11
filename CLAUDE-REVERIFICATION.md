# Reverificación independiente de C01–C19 (Claude)

**Fecha:** 2026-12-10. **Objeto:** Release funcional `0dfffcb`, HEAD `12a45e3`, rama `final-remediation-02`, ZIP `artifacts/second-remediation/cems-release-0dfffcb.zip`.

La decisión y la estimación académica están en [FINAL-ACCEPTANCE.md](FINAL-ACCEPTANCE.md). Los hallazgos originales, en [CLAUDE-INDEPENDENT-AUDIT.md](CLAUDE-INDEPENDENT-AUDIT.md).

## 1. Dictamen

De 19 hallazgos: **10 cerrados en local, 7 parciales, 1 abierto y 1 pendiente de decisión.** Ningún defecto conocido daña datos. El más grave es C02: editar una categoría mientras otra petición la borra devuelve HTTP 500.

**Cómo leer la evidencia**

| Etiqueta | Significado |
|---|---|
| Experimental | Claude lo ejecutó contra el Release y observó el resultado |
| Suite | Lo cubre una prueba automática que pasó (137/137) |
| Estática | Solo lectura del código; no demuestra el comportamiento |
| NOT VERIFIED | Ni ejecutado ni demostrado |

Todo es local. Nada se ejecutó en GitHub ni en Azure.

## 2. Estado de C01–C19

| ID | Estado | Fundamento |
|---|---|---|
| C01 | CLOSED local | Experimental: bootstrap concurrente, 20/20 comprobaciones en 3 rondas |
| C02 | **PARTIAL** | Los tres casos originales, corregidos. Caso nuevo: editar frente a borrar una categoría, 500 en 39 de 40 rondas |
| C03 | CLOSED local | Suite, y la mutación que quita el límite es detectada |
| C04 | **PARTIAL** | `RTM.MD` conserva filas obsoletas (sección 5) |
| C05 | CLOSED local | SHA-256 correcto; 144/144 archivos idénticos al compilado. Cualquier corrección exige regenerar el ZIP |
| C06 | CLOSED local | Suite, y la mutación es detectada |
| C07 | CLOSED local | Experimental y suite: páginas propias para 400, 404 y 405 |
| C08 | CLOSED local | Suite: confirmar no escribe; quitar la comprobación del dueño es detectado |
| C09 | **PARTIAL** | Sección 3.1 |
| C10 | **PARTIAL** | README sin URL, sin comandos para los secretos; la rama `main` no existe |
| C11 | CLOSED local, **con limitación aceptada** | Sección 3.2 |
| C12 | **PARTIAL** | Tiempos de login iguales (37,6 y 37,4 ms). La cookie copiada sigue válida tras cerrar sesión; el propietario **no lo ha aceptado** definitivamente |
| C13 | **PARTIAL** | Cabeceras presentes. La CSP bloquea un estilo en línea y deja una viñeta vacía (A4) |
| C14 | CLOSED local | Límites aplicados; sin prueba automática de título, ubicación, descripción y login |
| C15 | **Pendiente de decisión del propietario; no aceptado** | Un evento publicado puede moverse al pasado. El SRS no lo prohíbe. El «Accepted locally» de `SECOND-REMEDIATION.md` es histórico y de Codex, no una decisión del propietario |
| C16 | **PARTIAL** | Visual 98/103; quedan A2, A3, A5 y A6. Zoom real y lector de pantalla NOT VERIFIED |
| C17 | CLOSED local | Experimental: el log mostró tipo, causa y número SQL 4060. Ninguna prueba protege el número |
| C18 | **OPEN** | `upload-artifact` y `download-artifact` en v4. La Lección 10 también usa v4 |
| C19 | CLOSED local | Documentado: `sqlcmd -I -b` |

Cambio respecto a `PROGRESS.md`: **C09 pasa de CLOSED a PARTIAL.**

## 3. Cierres que exigen matices

### 3.1 C09: la suite no detecta todos los defectos

El criterio de cierre era «cada mutación relevante hace fallar una prueba». **No se cumple.**

- **A favor.** Los 8 grupos originales se detectan. De 21 mutaciones puntuales, 19 se detectan.
- **En contra.** Sobreviven dos:
  - `k-log-sql-number`: quitar el número SQL del log.
  - `s-combined-full-suite`: quitar **a la vez** la captura de FK al editar un evento, el estado en la confirmación del Administrator, los límites de C14, el bloqueo exclusivo y la guarda de Production del bootstrap, el hash de igualación de tiempo y HSTS. La suite sigue en 137/137.
- **Clasificador de mutaciones:** 85/86 controles. `03-admin-list` acepta cualquier `Assert.True() Failure`, así que podría atribuir mal un fallo. No ocurrió: las 12 fallas reales corresponden cada una a un solo grupo.

Son huecos de cobertura, no defectos demostrados.

### 3.2 C11: Administrator revocado

| Caso | Evidencia | Resultado |
|---|---|---|
| Sesión existente, GET `/Admin` | **Experimental** | Denegado |
| Sesión existente, POST `/AdminCategories/Create` | **Experimental** | Denegado, sin escritura |
| Sesión nueva, GET `/Admin` | **Experimental** | Denegado |
| Sesión nueva, POST | **NOT VERIFIED**; solo revisión estática | Sin resultado |
| Control: el nuevo titular, con una sesión anterior al cambio | **Experimental** | Accede solo mientras tiene el rol |

**Revisión estática del caso no verificado.** `AdminCategoriesController.cs:12` aplica `CurrentAdministrator` a todo el controlador, y `CurrentMembership.cs:12-23` consulta SQL en cada petición sin mirar el verbo ni la antigüedad de la sesión. Hace **esperar** una denegación, pero no la demuestra.

**Otras limitaciones.** El rol se cambió por SQL, porque CEMS no tiene pantalla para revocar Administrators. El propietario aceptó el caso NOT VERIFIED el 2026-12-10.

## 4. Pruebas ejecutadas el 2026-12-10

| Prueba | Resultado | Escritura artificial | Restauración |
|---|---|---|---|
| `b3r.mjs check` | 17/17 | Ninguna | — |
| `b3r2.mjs revoke` | 29/29 | Rol de `b@` a `a@example.test` | `b@` es de nuevo el único Administrator |
| `b3r2.mjs offline` | 37/37 | `SET OFFLINE` de `empty` | ONLINE |

`b3-recover.ps1` no hizo falta. El comando de `offline` devolvió 1 porque un paso **posterior** no pudo leer el log abierto por CEMS; el script devolvió 0.

### 4.1 Bonificación 2: error seguro

| Petición con `empty` fuera de línea | Respuesta | Referencia, presente en el log |
|---|---|---|
| Anónimo, GET `/Events` | 500 genérico | `0HNQN34C750B3:0000000D` |
| Anónimo, POST `/Account/Login` | 500 genérico | `0HNQN34C750B3:0000000F` |
| Con sesión, GET `/` | 500 genérico | `0HNQN34C750B3:00000011` |
| Con sesión, GET `/Registrations/Mine` | 500 genérico | `0HNQN34C750B3:00000013` |
| Control: anónimo, GET `/` (no usa SQL) | 200 | — |

- **Divulgación:** ni las páginas ni el log contienen conexión, catálogo, contraseña, correo ni pila. La búsqueda es por patrones conocidos.
- **Con sesión iniciada:** `_Layout.cshtml:5-8` consulta SQL para quien tiene sesión, salvo en la página de error. Esa excepción funciona.
- **Recuperación:** CEMS volvió a 200 a los 5 s, sin reiniciar. Los 500 intermedios duraron unos 2,6 ms, lo que apunta a un error de conexión guardado por SqlClient. Es una **inferencia**.

### 4.2 Bonificación 1: última plaza

25/25 rondas con cuatro sesiones: siempre una inscripción y tres rechazos, sin sobrecupo. Una ronda del escenario anterior (`v1.mjs`, 24/25) se atribuyó a la propia prueba y se repitió con `v2.mjs`.

**Diferencia con la rúbrica.** La línea 91 pide «trace database concurrency exception and conflict response». En CEMS **no hay tal excepción**: el segundo espera el bloqueo, ve el cupo lleno y recibe un 302 con «No places are currently available» (`RegistrationService.cs:32-64`).

No es un descuido: la Lección 07 exige ese diseño (líneas 451 y 1918-1920, control pesimista con `UPDLOCK, HOLDLOCK`) y su prueba espera «one `Success`, one `Full`» (línea 1172). **La rúbrica y la lección se contradicen.**

La única excepción de base de datos tratada en la inscripción es la del índice único (errores 2601/2627, `RegistrationService.cs:80`). Protege del **duplicado**, no del cupo: no debe presentarse como la del cupo.

### 4.3 Metadatos y datos

| Catálogo | Metadatos | Datos |
|---|---|---|
| `empty` | Sin cambios | 11 huellas SHA-256 idénticas |
| `main` | Sin cambios | 11 huellas SHA-256 idénticas |
| `CemsDevelopment` | Sin cambios | **NOT VERIFIED**: no se leyeron sus filas |

Los metadatos son nombre, id, estado y fecha de creación: **no demuestran** que las filas sean iguales. Cada huella cubre todas las filas de una tabla.

## 5. Correcciones para Codex

Codex es el siguiente agente, pero permanece inactivo hasta que finalice el commit documental, se verifique la integridad del repositorio y reciba las instrucciones definitivas del propietario. Claude reverifica cada cierre.

El propietario decidió el 2026-12-10 que C09 y todos los hallazgos de accesibilidad (A2–A6) se atiendan en la última remediación, sin depender de que sobre tiempo. El orden de ambas tablas es recomendación del auditor.

### Prioridad 1

| # | Hallazgo | Criterio de aceptación | Prueba de regresión |
|---:|---|---|---|
| 1 | **C02.** `AdminCategoriesController.cs:127-138` no captura `DbUpdateConcurrencyException` | Editar una categoría ya borrada da una respuesta controlada (404 o aviso), nunca 500 | HTTP determinista: borrar entre la lectura y el guardado; verificar respuesta y SQL. Debe fallar si se quita la captura |
| 2 | **A1.** Identity 10.0.15 con aviso moderado `GHSA-47j5-f64q-w7xc` (NU1902). Impacto en CEMS sin evaluar | Versión corregida, o excepción escrita y aceptada | Compilar sin NU1902; suite completa |
| 3 | **C04.** Filas de `RTM.MD`: 28, 30, 31 y 107 (dicen pendiente lo ya hecho); 13–15, 47, 111, 112 y 114 (citan A04, ya corregido); 17 (AC-009 dice VERIFIED para escrituras concurrentes pese a C02) | Ninguna fila contradice el estado real | Contrastar cada fila con su prueba o evidencia |
| 4 | **C10.** README sin comandos de secretos ni URL; `main` no existe | Una persona ajena clona, compila, prueba y arranca siguiendo solo el README | Recorrido en un clon limpio, con autorización |
| 5 | **A2.** Foco invisible en botones azules y a 2,3–2,5:1 en enlaces. `site.css:28` y `:526` | Indicador de al menos 3:1 en todos los controles | Repetir el recorrido con Tab y medir |

### Prioridad 2: misma remediación

6–9 y 11 son obligatorios por decisión del propietario. 10 (C18) es recomendación del auditor.

| # | Hallazgo | Criterio de aceptación | Prueba de regresión |
|---:|---|---|---|
| 6 | **C09.** Huecos de la sección 3.1 | Cada protección que se quiera conservar hace fallar una prueba al quitarla | Repetir las mutaciones **una por una**, no combinadas |
| 7 | **C13/A4.** La CSP bloquea `display:none` en Events/Create y Edit | Sin viñeta vacía ni avisos de CSP | Consola de Edge en ambas páginas; no relajar la CSP |
| 8 | **A3.** `/Admin/Events` se desborda con títulos largos sin espacios. `site.css:564` | Sin desplazamiento horizontal | Título de 200 caracteres a 320, 390 y 1280 px |
| 9 | **A5.** Errores sin `aria-invalid` ni `aria-describedby`; botones repetidos; sin `aria-current` | Presentes en el HTML | Prueba HTTP sobre el HTML generado |
| 10 | **C18.** Acciones de artefactos en v4 | Actualizar o justificar | CI alojado en verde |
| 11 | **A6.** Cabecera de Administrator de 330 px a 320 px | Más compacta, sin perder enlaces | Revisión visual |

Al terminar: suite completa en Debug y Release, **nuevo ZIP desde un commit limpio** y nuevo SHA-256.

### Decisiones del propietario

| Asunto | Decisión del propietario | Recomendación del auditor (no vinculante) |
|---|---|---|
| C11, POST con sesión nueva | **Aceptado** como limitación el 2026-12-10 | — |
| C09 y accesibilidad | **Atender** en la última remediación | — |
| C12, cookie tras cerrar sesión | **Pendiente; no aceptado** | Aceptar por escrito: es el comportamiento normal de cookies sin estado, y la corrección habitual cerraría todas las sesiones de la cuenta |
| C15, mover un evento al pasado | **Pendiente; no aceptado** | Aceptar; el SRS no lo prohíbe |
| Bonificación 1 | **Pendiente** | Consultar al profesor antes de grabar. No cambiar el bloqueo: contradiría la Lección 07 y arriesgaría el cupo |

## 6. NOT VERIFIED

- GitHub, CI/CD alojado, Azure, URL y AC-012.
- Videos y subtítulos.
- POST con sesión nueva de un Administrator revocado (C11).
- Zoom real y lector de pantalla. No se afirma conformidad WCAG.
- Datos de `CemsDevelopment`.
- Lecciones 02–09 leídas solo en parte; 00, 01 y 10, íntegras.
- El aviso A1 procede de una sesión anterior; no se volvió a consultar.

## 7. Incidencias de la auditoría

- `b3.mjs check` falló con el error SQL 451 antes de escribir. Lo sustituyeron `b3r.mjs` y `b3r2.mjs`.
- La prueba de teclado inscribió a `p4@example.test` en el evento 82 pero canceló **otra** inscripción suya. Solo afecta al catálogo temporal `main`.
- LocalDB y las dos aplicaciones aparecieron detenidas al reanudar; la causa no se investigó. Las evidencias seguían intactas.

## 8. Evidencias

**Respaldo persistente:** `C:\Users\iande\CampusEvents-Evidencias\2026-12-10-reverificacion`, fuera de Temp, OneDrive y Git.

- 355 archivos, cada uno con el mismo SHA-256 que su original. Las rutas de la tabla están en su subcarpeta `reverificacion`.
- Manifiesto: `MANIFIESTO-SHA256.csv`, SHA-256 `A1EE6E3B080FC4E34CB3A4E971CAC9F3E91AE7455CE42EF5DCE69063FCE31A3C`.
- Incluye también la auditoría inicial, la campaña de mutaciones de Codex y las diferencias entre scripts.
- Excluye perfiles de navegador, un archivo de cookies, compilaciones y binarios. No se hallaron secretos; las contraseñas de los scripts son ficticias. El ZIP Release no se copió: está en `artifacts/`.

Originales, en Temp: `C:\Users\iande\AppData\Local\Temp\claude\s\609741316844\scratchpad`.

| Archivo | SHA-256 |
|---|---|
| ZIP Release | `0601B1A72F59D55EDD5A7B47C12AEBCC53A71F1D73F7F4A9D0926EC246093961` |
| `tr\reverify-Release.trx` (137/137) | `58B358CE02E5DEBDC2B67B3B9ABA3B63405F57DB0ABDF39E172A4B919D3367DF` |
| `w\logs\b3r.mjs-1796946971225.json` (check) | `2F0CCB4CB9D259F5BCF20911B21A442F6B36659F6F766EF24EC52C0AA5409BAF` |
| `w\logs\b3-compare.mjs-1796947015015.json` (longitudes) | `B7DEBF5D71F8A1FB9B318186ED12EF541939254E9632B70EBAAEEF19A42B5309` |
| `w\logs\b3r2.mjs-1796947174410.json` (revoke) | `890A0F4701E2F701AA651D563072498959591494CE1DF889642EDD9381E59E7B` |
| `w\logs\b3r-original-holder-1796947173664.json` | `5D73006337EB79C52575C2AC4DBB56716C44633F09ED34109DF4622F86C11C21` |
| `w\logs\b3r2.mjs-1796947302450.json` (offline) | `4D23F63000B24B7F7A8EA2B506A537C58FB25B9A546163A502A1522300097867` |
| `w\logs\app-7464-195539.snapshot-tras-offline.out` (copia del log) | `95E260CC83CADBF359CC96DFA76663CE73EB1CD0E49EA76947B664BAD9E6392E` |
| `w\logs\v1.mjs-1796880388594.json` (escenario integral) | `2FFE137E53128154622C65405AE8EB158BD3EEC0CB399C279EBB2E785F252981` |
| `w\logs\v2.mjs-1796880592014.json` (bonificación 1) | `062AD3BC01F1DD36FA54720C2B96F6522C525FC32D1FE48D0641E93396C19CE4` |
| `w\logs\b2.mjs-1796878867127.json` (bootstrap) | `FBDFEDB2EEA552E3967E12B6F734C655069C3BA7FC0540CCDCF3A7CE7F3F9701` |
| `w\logs\vis.mjs-1796882209382.json` (visual) | `7DFA7788781792939C588083E8D64F9C116425D6F6A6E91F5DF3F7047D1A9BF5` |
| `mut\results.json` | `69A3F86A977653A3AD6948AF4F146F03F9C24BAC8FD998317B7D9EC050D95CDD` |
| `mut\results-2.json` | `4F2734CC50B0F891473E18B260A6C26BE4FCA850862D4E303CF5E8AFC68BCF71` |

`results.json` muestra `k-challenge-return` como ERROR por un fallo de consola; su TRX confirma que fue detectada.

Scripts: `b3r.mjs` `32CFDDD8…BE106`, `b3r2.mjs` `38BA28B2…5C9D0`, `b3-recover.ps1` `F216894B…29B91`, `lib.mjs` `75760721…8895B`.
