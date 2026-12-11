# Reverificación definitiva de CEMS (Claude)

**Fecha:** 2026-12-11. **Auditor:** Claude, independiente. **Rama:** `final-remediation-02`.
**Commit funcional:** `ef7eac35484159d193ddc67855d09fd4e327d7d1`. **HEAD:** `7eafe7d8659b8be964c18576ca5279c0de3d6464`.

## 1. Decisión

| Pregunta | Decisión |
|---|---|
| ¿La aplicación está lista en local? | **GO LOCAL** |
| ¿Procede pedir autorización para GitHub? | **Sí**, después de resolver la sección 8.1 |
| ¿Procede pedir autorización para Azure? | **Sí**, con CI alojado en verde, costo conocido y zona horaria confirmada |
| ¿Se puede entregar hoy? | **No.** Faltan repositorio público, URL y videos |

No queda ningún defecto conocido de la aplicación que bloquee la publicación y no se recomienda otro ciclo de remediación. El 2026-12-11 el propietario **aceptó expresamente** C12 y C15; **ninguno se ha corregido técnicamente** (sección 7). GO LOCAL no autoriza a publicar ni equivale a aceptación académica.

Este informe prevalece sobre `CLAUDE-REVERIFICATION.md` y `FINAL-ACCEPTANCE.md`, que describen la versión anterior (`0dfffcb`).

## 2. Cómo leer la evidencia

| Etiqueta | Significado |
|---|---|
| **Ejecutado** | Claude lo ejecutó en esta reverificación |
| **Codex** | Evidencia de Codex que Claude leyó y contrastó, sin repetirla |
| **Anterior** | Comprobado por Claude en una auditoría previa |
| **NOT VERIFIED** | Sin demostrar |

Todo es local. Nada se ejecutó en GitHub ni en Azure.

## 3. Pruebas ejecutadas

| Prueba | Resultado |
|---|---|
| Suite Release | 147/147, 0 omitidas, compilación sin avisos |
| Suite Debug | 147/147, 0 omitidas, compilación sin avisos |
| Vulnerabilidades NuGet | Ninguna en los dos proyectos. La salida no indica si incluyó dependencias transitivas; Codex informa que sí las comprobó |
| 115 casos históricos | Los 115 nombres siguen en la suite actual |
| 441 aserciones históricas | Las 441 de `ce1ecd9` siguen presentes con el mismo texto; ahora hay 548 |
| Migraciones | Script regenerado desde una copia de `ef7eac3`. Igual al histórico salvo la versión de EF (10.0.16 frente a 10.0.15) |
| ZIP en modo Production | Arrancó por HTTPS sobre un catálogo nuevo; bootstrap correcto |

### 3.1 Prueba dinámica del ZIP

Se ejecutó una vez. `run.ps1` terminó con **código 1** por una sola comprobación fallida, causada por el guion.

| Paso | Código | Resultado |
|---|---:|---|
| `p0` | 0 | Migraciones y cuenta inicial |
| `bootstrap` | 0 | Primer Administrator |
| `p1` | 0 | Comportamiento funcional y bonificación 1 |
| `browser` | **1** | Accesibilidad: un `FALLA`, defecto del guion |
| `p2` | 0 | Bonificación 2 reducida |

**Fallo del mecanismo de auditoría, no de la aplicación.** El guion inscribió a un usuario en `Teclado`, pero en My Registrations pulsó el primer botón de cancelar, que pertenecía a otra inscripción. SQL lo confirma: `Ultima3` quedó sin inscritos y `Teclado` conserva el suyo. La cancelación con teclado funcionó, sobre otro evento. No se repitió la ejecución.

**Ajuste de la prueba.** La ventana del límite de intentos se redujo a 1 segundo para no bloquear los guiones. Por tanto, esta prueba no evalúa el límite normal.

## 4. Hallazgos

### 4.1 C01–C19

| ID | Estado | Fundamento |
|---|---|---|
| C01 | CLOSED local | Ejecutado: sin roles antes del bootstrap; dos roles y un Administrator después |
| C02 | CLOSED local | Ejecutado: suite, con el caso determinista de categoría borrada durante Edit, y carreras sobre el ZIP sin 5xx. Límite: en ambas carreras de categoría el reparto fue uniforme, así que no demuestran que se alcanzara la ventana crítica; eso lo cubre la suite |
| C03 | CLOSED local | Ejecutado: correo de 273 caracteres rechazado con formulario |
| C04 | CLOSED local | La RTM contiene los 106 identificadores y distingue lo local de lo pendiente |
| C05 | CLOSED local | ZIP con 144 entradas y versión incrustada `1.0.0+ef7eac3…` |
| C06 | CLOSED local | Ejecutado: el POST sin sesión vuelve a Details |
| C07 | CLOSED local | Ejecutado: 400, 404 y 405 con página propia |
| C08 | CLOSED local | Ejecutado: abrir la confirmación no cancela |
| C09 | CLOSED local | Codex: 22 grupos de mutaciones detectados; Claude revisó los TRX uno a uno. Ver 4.3 |
| C10 | CLOSED local | Codex: recorrido del README en clon limpio. Faltan `main` y la URL, que son externos |
| C11 | CLOSED local | Ejecutado: GET denegado al instante. POST con sesión nueva: NOT VERIFIED, aceptado por el propietario el 2026-12-10 |
| C12 | **RIESGO ACEPTADO por el propietario (2026-12-11); no corregido** | Ejecutado: la cookie copiada antes de cerrar sesión sigue dando 200. Ver 7.1 |
| C13 | CLOSED local | Ejecutado: CSP, `nosniff` y Referrer-Policy; cero violaciones CSP |
| C14 | CLOSED local | Ejecutado: título, lugar y descripción excesivos rechazados |
| C15 | **COMPORTAMIENTO ACEPTADO por el propietario (2026-12-11); sin cambios** | Ejecutado: un Published pasó al 2025-01-01. Ver 7.2 |
| C16 | CLOSED local | Ejecutado: sección 6. Lector de pantalla NOT VERIFIED |
| C17 | CLOSED local | Ejecutado: nueve errores correlacionados con SQL 4060 en el log |
| C18 | CLOSED local | Inspección: upload v7 y download v8. Ejecución alojada pendiente |
| C19 | CLOSED local | Ejecutado: migraciones aplicadas con `sqlcmd -I -b` |

### 4.2 A1–A6

| ID | Estado | Fundamento |
|---|---|---|
| A1 | CLOSED local | Identity y EF 10.0.16; NuGet sin avisos |
| A2 | CLOSED local | Ejecutado: foco visible en todas las paradas del recorrido. Codex midió 7,37:1 |
| A3 | CLOSED local | Codex: título de 200 caracteres sin desbordamiento a 320, 390 y 1280 px |
| A4 | CLOSED local | Ejecutado: cero violaciones CSP |
| A5 | CLOSED local | Ejecutado: siete campos con `aria-invalid` y error asociado; ningún control sin nombre |
| A6 | CLOSED local | Codex: cabecera revisada a 320 px. Ejecutado: sin desbordamiento |

**500 con sesión iniciada.** Corregido. Ejecutado: siete peticiones autenticadas de Participant, Organizer y Administrator devolvieron 500 genérico sin datos protegidos.

### 4.3 Clasificación de lo pendiente

| Clase | Elementos |
|---|---|
| 1. Bloqueante para publicar | **Ninguno técnico.** Falta la autorización del propietario |
| 2. Bloqueante para entregar | Los requisitos externos de la sección 9 |
| 3. Requiere decisión expresa | C12 y C15, **ya aceptados**. Pendientes: bonificación 1, CR-005, zona horaria y contenido público (8.1) |
| 4. Mejora opcional | Ver lista, y la revocación individual de sesiones como mejora futura (7.1) |

Mejoras opcionales; ninguna justifica otro ciclo:

- Los grupos de mutación 10, 12 y 17 aceptan cualquier error 500 como detección. En la ejecución revisada la causa fue la correcta.
- El ZIP incluye bibliotecas de EF Design y Roslyn innecesarias.
- `/favicon.ico` devuelve 404.
- El párrafo inicial de la RTM cita 137 casos, dato histórico.
- `Manage` muestra todos los eventos propios sin paginar (A09).
- Azure SQL con pausa automática: conviene despertar la base antes de grabar.

## 5. Bonificaciones

### 5.1 Última plaza

- **Ejecutado sobre el ZIP:** 20/20 rondas con dos usuarios. Siempre una inscripción y un rechazo, sin sobrecupo. Ganadores 11 y 9.
- **Diferencia con la rúbrica.** La línea 91 pide «database concurrency exception». La Lección 07 enseña el bloqueo `UPDLOCK, HOLDLOCK`, que rechaza sin excepción. El índice único protege del duplicado, no del cupo. **No debe debilitarse el bloqueo ni provocarse una excepción artificial.**

### 5.2 Error seguro

Son dos pruebas distintas y **no equivalentes**:

| | Histórica, de Codex | Reducida, de Claude |
|---|---|---|
| Método | Catálogo OFFLINE y ONLINE, sin reiniciar la aplicación | Aplicación reiniciada contra un catálogo inexistente |
| Objeto probado | Compilación del clon, no el ZIP | ZIP definitivo |
| Errores | Cuatro 500, SQL 4060 | Nueve 500, SQL 4060, referencias distintas y correlacionadas |
| Inicio anónimo | 200 | 200 |
| Huellas de seis tablas | Idénticas | Idénticas |
| Recuperación sin reinicio | **Sí**, 5,29 s | **No evaluada** |

**Código de salida 1 del lanzador de Codex.** Fallo del ejecutor, no de la aplicación. Claude lo reprodujo: en PowerShell 5.1, sin retener el handle, `ExitCode` queda vacío. **La caída no se repitió tras corregir el lanzador.**

## 6. Accesibilidad

Ejecutado con Edge 158 sobre el ZIP:

| Comprobación | Resultado |
|---|---|
| 26 páginas a 1280, 390 y 320 px | 78 muestras sin desbordamiento, con un H1, idioma y controles con nombre |
| Contraste de texto | Mínimo 7,37:1 |
| Teclado | Inicio de sesión, enlace de salto, Details, inscripción y cancelación |
| Foco | Visible en todas las paradas del recorrido |
| Validación | Siete campos con su error asociado |
| Zoom real 200 % y 400 % | Sin desbordamiento en cuatro páginas |
| Lector de pantalla | **NOT VERIFIED** |

**Impacto académico del lector de pantalla:** bajo. Ni la rúbrica ni NFR-ACC-001–003 exigen una sesión con lector. **No se afirma conformidad WCAG.**

## 7. Decisiones del propietario sobre C12 y C15

### 7.1 C12: cookie copiada tras cerrar sesión

**No es un incumplimiento demostrado ni bloquea.** FR-ACC-005 pide terminar «the current authenticated session» y las lecciones 04 y 09 lo concretan en el navegador, que sí vuelve a Login. Una lectura estricta exigiría revocar también la copia.

**Recomendación:** aceptar el riesgo por escrito. Explotarlo exige haber robado antes la cookie, y la revocación de roles ya es inmediata. Añadir un almacén de sesiones ahora arriesga más de lo que protege.

**Decisión del propietario (2026-12-11): riesgo residual aceptado** para el alcance académico de CEMS. C12 **no está corregido técnicamente**: una cookie copiada antes de cerrar sesión sigue siendo válida después. **Mejora futura:** revocación individual de sesiones; las opciones técnicas están en `docs/Final-Remediation-Decisions.md`.

### 7.2 C15: mover un Published al pasado

**No es un incumplimiento.** BR-EVT-002 exige fecha futura solo al publicar, y la Lección 09 contempla que Edit mueva el inicio al pasado.

Consecuencia observada: el evento sale del catálogo y la inscripción permanece, porque ya no puede cancelarse.

**Recomendación:** aceptar el comportamiento y, si se desea, consultarlo. No añadir una regla que el curso no pide.

**Decisión del propietario (2026-12-11): comportamiento actual aceptado** conforme al SRS y la Lección 09, incluida la consecuencia sobre las inscripciones existentes. No se introducen reglas de negocio nuevas.

La RTM y `docs/Final-Remediation-Decisions.md` todavía describen C12 y C15 como pendientes, porque son anteriores y quedan fuera del commit autorizado. En este punto prevalece este informe.

## 8. Preguntas y riesgos

### 8.1 Decidir antes de publicar en GitHub

- **Correo en el historial.** Los commits usan un correo que no es `noreply`; quedaría público. Cambiarlo exigiría reescribir el historial, lo que **no se recomienda** sin decisión expresa.
- **Archivos sobre el uso de IA.** `CLAUDE.md`, `AGENTS.md` y los informes serían públicos.
- **Rutas personales.** Cuatro archivos versionados contienen la ruta del usuario de Windows.
- **Rama `main`.** No existe y es la que activa los workflows.

### 8.2 Preguntas para el profesor

1. **Bonificación 1:** ¿basta demostrar el bloqueo de la Lección 07 y el rechazo controlado, sin excepción?
2. **SRS:** la Lección 09 trata v1.4.0/CR-005 como aprobado y el propio SRS lo marca como propuesto. ¿Cuál rige?
3. **Zona horaria** de Production.
4. **Uso de IA:** ¿puede publicarse la documentación de los agentes?
5. **C15** (opcional): el propietario ya aceptó el comportamiento actual.

## 9. Requisitos externos para entregar

1. Autorización y creación del repositorio público con rama `main`.
2. Clonar y compilar desde el repositorio público.
3. CI alojado en verde.
4. Azure autorizado, con costo conocido y zona horaria aprobada.
5. CD alojado y despliegue correcto.
6. URL en `README.MD` y UC-001 a UC-008 probados en ella (AC-012).
7. Reinicio o redespliegue (AC-008) y rendimiento (NFR-PER-001) en el host.
8. Video demo de 5 a 7 minutos.
9. Video de código de 10 a 15 minutos, con rostro y sin leer guion.
10. Subtítulos revisados en ambos videos.
11. Enlaces comprobados en ventana privada.

## 10. Los 106 identificadores del SRS

| Estado | Cantidad | Identificadores |
|---|---:|---|
| Conforme en local | 97 | Los no listados abajo |
| Conforme en uso normal, con el riesgo C12 aceptado | 3 | FR-ACC-005, AC-002, UC-002 |
| Parcial | 5 | NFR-PER-001 y AC-008: falta el host. NFR-ACC-002: flujos de Organizer y Administrator completos solo con teclado. NFR-COM-001: flujos protegidos en un segundo navegador. AC-011: depende de los anteriores |
| Pendiente de despliegue | 1 | AC-012 |
| **Total** | **106** | |

FR-ADM-003, AC-007 y UC-008 quedan sujetos a CR-005, que **sigue propuesto**. Los ocho UC deben demostrarse en la URL. La RTM usa «PARTIAL» en más filas por prudencia; no es una contradicción que exija corregirla.

## 11. Las once lecciones

Prosa leída íntegramente. El código guiado se contrastó de forma mecánica.

| Lección | Resultado |
|---|---|
| 00 (SRS) | Implementado en local; CR-005 sin confirmar |
| 01–03 | Conforme |
| 04 | Conforme; riesgo C12 aceptado, no corregido |
| 05–06 | Conforme; comportamiento C15 aceptado en la edición |
| 07 | Conforme; discrepancia con la rúbrica en la bonificación 1 |
| 08 | Conforme |
| 09 | Conforme en local. Discrepancia: trata CR-005 como aprobado y propone otro archivo de trazabilidad; prevalece `RTM.MD`, exigido por la rúbrica |
| 10 | Preparado; ejecución alojada pendiente |

Las lecciones 09 y 10 usan nombres `Cems` y la 10 muestra net11.0. Mantener net10.0 es correcto: la Lección 10 pide conservar el destino real.

## 12. Integridad

| Elemento | SHA-256 o resultado |
|---|---|
| ZIP definitivo | `63CD26782F8540A3263745C290A2E52CB1601FEAE79B1BB2D32247C957C5B7C2`; 144 entradas, sin archivos sensibles |
| ZIP históricos | Los tres se conservan; los dos que tienen referencia (`36B363DE…` y `0601B1A7…`) coinciden con ella |
| Manifiesto histórico | `A1EE6E3B080FC4E34CB3A4E971CAC9F3E91AE7455CE42EF5DCE69063FCE31A3C`; 355 entradas sin diferencias |
| Manifiesto de Codex | `12A0E3D0062BF6DCB90B3599574A606065E0647DA9538C4DEA1BBB7BEFAD400D`; 137 entradas sin diferencias |
| Excepciones MSAL del escáner | **No son genéricas:** dos rutas, hash, número de coincidencias y forma exactos |
| Clon limpio | Codex. Claude **no lo repitió**: `git clone` está bloqueado por los permisos. Usó `git archive` |

**Entorno tras la prueba:** vigilante terminado, catálogo `ONLINE`, puerto 7391 libre y sin procesos propios. El proceso CEMS 26816, anterior a esta reverificación, sigue abierto y no se tocó. Catálogos históricos: presentes y `ONLINE`; no se compararon sus filas.

## 13. Estimación académica

**Hoy: 0/100**, porque no hay enlaces que entregar. Lo siguiente es juicio del auditor y supone completar la sección 9; 75 puntos dependen de videos que aún no existen.

| Bloque base | Máx. | Estimado |
|---|---:|---:|
| Solución, código y migraciones | 5 | 5 |
| Pruebas y RTM | 5 | 5 |
| CI | 5 | 4–5 |
| CD | 5 | 4–5 |
| Historial, higiene, README y URL | 5 | 4–5 |
| Video demo | 50 | 44–50 |
| Video de código | 25 | 22–25 |
| **Base** | **100** | **88–100** |

| Bonificación, por separado | Máx.* | Estimado |
|---|---:|---:|
| Última plaza | 5 | 2–5 |
| Error seguro | 5 | 4–5 |
| **Total de bonificación** | **10** | **6–10** |

\* La rúbrica da 10 puntos sin repartirlos; se supone 5 y 5.

**Mayor riesgo:** el despliegue. CI, CD y los casos de uso en la URL suman 46 puntos del video demo. **Penalizaciones:** −15 por leer guion o no mostrar el rostro; −10 por día de retraso, hasta −50.

## 14. Limitaciones

- Nada alojado está comprobado.
- Recuperación sin reinicio: solo la evidencia histórica de Codex.
- Mutaciones, clon limpio y A3: evidencia de Codex, no repetida.
- Lector de pantalla y POST con sesión nueva de un Administrator revocado: NOT VERIFIED.
- Segundo navegador en flujos protegidos: sin comprobar.

## 15. Evidencias

`C:\Users\iande\CampusEvents-Evidencias\2026-12-11-claude-reverificacion-ef7eac3`

- 39 archivos idénticos a sus originales. Manifiesto: `MANIFIESTO-SHA256.csv`, SHA-256 `4995D4C07FE4FC79DD88C4FBE6432C0ED267550BB1A70CFB8F3962D23B15EBC1`.
- No incluye perfiles de navegador. Un escaneo por patrones no halló cookies, tokens ni contraseñas reales. Los guiones contienen dos valores de entrada ficticios, sin cuenta asociada.
- La contraseña de las cuentas ficticias se generó al azar y no se guardó.

| Archivo | SHA-256 |
|---|---|
| `suite\Claude-Reverify-Release.trx` | `DCCBF8249C2F12285F2AD4F716E4B6038314AFFF4A70CFDA6C77143DA98A1CEF` |
| `suite\Claude-Reverify-Debug.trx` | `4B56959BEB38A297843631379F3EE2700C8A4138174BBB4F3D64C01C91A90975` |
| `migraciones-ef7eac3.sql` | `39893415CBF366CB4E972ACB71168EFDEC3FC3DF68CEFD4B75EA27E18F8CFCEC` |

Catálogo sintético conservado: `CemsClaude_f7730a0f14b84aeab5677aa302c8b6a3`.
