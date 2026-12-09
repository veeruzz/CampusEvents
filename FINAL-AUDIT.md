# Auditoría técnica final de CEMS

**Fecha:** 2026-12-09. **Objeto auditado:** `39d8a30` (`lesson-10`), código Release procedente de `7426eeb`. **Dictamen:** apto para ensayo local. Publicación, promoción a Azure y entrega académica todavía requieren resolver los hallazgos de prioridad alta y producir evidencia remota.

## Alcance y criterio

Se cotejaron los 12 documentos Markdown del proyecto en `../FullStack`: rúbrica y entrega Capstone v1.2.0 (revisión 2026.11.23.1), SRS v1.4.0 (Lesson 00) y Lessons 01–10. La v1.3.3 es la base aprobada según el encabezado del SRS. CR-005 figura propuesto en v1.4.0 aunque lecciones posteriores lo tratan como objetivo de implementación. El resultado de CR-005 se informa con esa salvedad. Los PDF teóricos de COMP2051/COMP2052 quedan fuera del corpus de requisitos y entrega específico de CEMS.

Se contrastaron código, vistas, migraciones, pruebas, historial, ZIP, workflows, RTM, PROGRESS, README y los cinco documentos de `docs/`. Se distinguió la observación repetida en esta auditoría de la evidencia histórica y de la inspección estática. Los resultados corresponden a SQL Server LocalDB y localhost. El informe no certifica un entorno aprobado, una medición alojada, un video ni un enlace externo.

## Hallazgos y condiciones de salida

| ID | Severidad | Evidencia y efecto | Recomendación y criterio de cierre |
|---|---|---|---|
| A01 | Bloqueante para entrega | No existe remoto Git, URL desplegada, ejecución alojada de CI/CD ni enlaces de videos. La rúbrica asigna cero por enlaces rotos/privados o material audiovisual no evaluable. AC-012 sigue abierto. | Tras autorización, verificar un clon público real, el CI que prueba SQL Server, publicación mediante el CD, URL viva y ambos enlaces desde una sesión privada. Registrar SHA, digest, migraciones y UC-001–008 en el host. |
| A02 | Alta, reproducido | El ZIP en Production respondió 500 ante una base LocalDB inexistente. HTML genérico y log de aplicación coincidieron en la referencia `0HNQLMBTM1O8Q:00000001`, con HTTP 500 en el log. El proveedor `Microsoft.EntityFrameworkCore.Database.Connection[20004]` también escribió el identificador de la base en el sink local. La configuración Production cubre Command, Query y Update, pero deja Connection habilitado. El nombre y detalles del destino son metadatos operativos internos. La evidencia actual de la bonificación de errores es parcial. | Filtrar/sanitizar esa categoría y evaluar otros caminos de fallo SQL. Repetir tanto el fallo controlado como el de conexión y comprobar respuesta, referencia y ausencia de destinos, credenciales y mensajes técnicos en el sink autorizado. |
| A03 | Alta, escenario condicional | `cems-deploy-azure.yml` arma el smoke URL con el nombre del recurso y el sufijo global. Un App Service con hostname seguro único utiliza dominio con hash y región. Puede haber despliegue correcto seguido de comprobación fallida o dirigida a otro destino. No se ejecutó Azure. | Resolver `defaultHostName` de la Web App autorizada o consumir el URL real de la acción y verificar el host exacto. Confirmar la identidad de la respuesta, no sólo el status 200. [Referencia oficial de App Service](https://learn.microsoft.com/en-us/azure/app-service/reference-app-settings?tabs=kudu%2Cnode) |
| A04 | Alta, reproducido | Tras retirar Organizer por HTTP en la base desechable, SQL confirmó cero membresías para esa cuenta. `GET /Events/Manage` dio 200 antes del retiro y 200 después con la misma cookie. Una nueva sesión obtuvo 403. La prueba existente abre un cliente nuevo y no detecta la persistencia de la autorización anterior. Se verificó la lectura inmediata, no la duración máxima ni una escritura con el ticket anterior. | Definir una ventana máxima de revocación, garantizarla y probar lectura y escritura con la misma cookie tras retirar el rol. |
| A05 | Alta, controles pendientes | La zona productiva requiere un valor explícito. Faltan aprobación de zona/DST, cuentas iniciales y procedimiento de alta de Administrador en Production, permisos DML reales, TLS/host, custodia del key ring y autoridad OIDC. Production omite conscientemente la siembra de Development. Sin preparar identidades, categorías y eventos autorizados, un GET 200 puede mostrar un catálogo vacío y dejar inaccesible la demo. | Revisar control por control en el entorno aprobado con credenciales separadas, identidades ficticias, responsable y ventana de recuperación. Verificar que el principal de ejecución carece de DDL y que el login sigue la política tras reinicio. |
| A06 | Alta para puntuación documental | RTM omite IDs y conserva PENDING para controles que sí tienen pruebas. Faltan entradas específicas de AC-001–007 y AC-012 y la mayor parte de NFR. Versionado CR-005 sin decisión. PROGRESS registra hitos históricos pero todavía puede leerse que ambos bonos están pendientes sin distinguir ensayo técnico de demostración. | Transferir la matriz de este informe con enlace a evidencia, estados local/remoto y dependencias. Obtener resolución del instructor sobre CR-005 y la zona. |
| A07 | Media, por inspección | `EventsController.Index` y `AdminController.Events` validan el valor escalar enlazado de `pageSize`; falta prueba de claves repetidas o contradictorias. El conteo y la página se consultan por separado. Un cambio simultáneo puede causar metadatos inconsistentes, y el rango público se muestra cuando el conteo previo es positivo aunque la página haya quedado vacía. | Definir política para parámetros repetidos. Añadir prueba de reducción concurrente entre conteo y página; evitar un rango invertido y documentar la consistencia esperada. |
| A08 | Media, por inspección | El flujo de registro de cuenta verifica unicidad con Identity y tiene un índice de nombre normalizado. No se cubre la carrera de dos altas simultáneas equivalentes ni el tratamiento controlado de una colisión SQL en `AccountController.Register`. El mensaje de login por sí solo tampoco demuestra resistencia a diferencias de tiempo. | Probar alta concurrente y comprobar una sola fila más respuesta controlada. Mantener error genérico y revisar el límite de abuso en el proxy real. |
| A09 | Media, alcance de calidad | AdminUsers, Manage y rosters materializan colecciones completas. Búsqueda por subcadena y conteo separado escalan de forma diferente al SELECT paginado. No hay medición de estos listados, ni medición del catálogo en el host aprobado. Las navegaciones directas con datos extremos, zoom y lector de pantalla quedan abiertas. | Medir tamaños representativos y revisar planes antes de introducir índices o límites. Añadir pruebas de texto largo y contraste, foco tras cambios y lectura de alertas. |
| A10 | Media, revisión del paquete | ZIP incluye `CampusEvents.pdb` y `appsettings.Development.json`. No contienen secretos de formato identificado en la revisión de configuración. El PDB puede exponer rutas y metadatos útiles fuera del ZIP de despliegue. Los workflows siguen etiquetas mayores mutables; los permisos y protección de GitHub no se pudieron verificar. | Separar símbolos para diagnóstico restringido, revisar qué configuración necesita publicarse, pinnear acciones a revisiones aprobadas y publicar digest vinculado a SHA y run. |
| A11 | Media, higiene y ensayos | Los índices compuestos de Identity producen las advertencias de tamaño teórico documentadas en el ensayo idempotente. Las rutas normales con IDs de la aplicación pasan. Faltan regresiones de longitud extrema de proveedor/llave si se amplía Identity, compatibilidad real de la migración en Azure SQL y roles de ejecución. | Probar con el principal y esquema del destino aprobado. Mantener la advertencia visible y revisar límites antes de añadir proveedores. |
| A12 | Alta para rúbrica audiovisual | El checklist actual combina login con inscripción, usa alternativas para operaciones UC-005/007 y omite un bloque explícito de rechazo duplicado con recuento persistido. Tampoco inventaría duración, CC, webcam, audio o verificación de enlaces que aún no existen. | Separar UC-001–008, mostrar todos los verbos requeridos, añadir los tres segmentos del walkthrough, mantener videos de 5–7 y 10–15 minutos, CC revisados en ambos y webcam visible en el walkthrough. |

## Evidencia independiente y revisión de interfaces

- Release recompilado y suite SQL Server ejecutada con `dotnet test CampusEvents.slnx -c Release --no-restore -m:1 --disable-build-servers -p:UseSharedCompilation=false`: **111 aprobadas, 0 fallidas, 0 omitidas**, 6 min 20 s. Evidencia local en `TestResults/IndependentAudit.trx`, excluida de Git.
- Edge headless con el Release publicado localmente y base desechable: **26 URLs × 3 anchos** (1280, 390 y 320 CSS px). Home, Privacy, catálogo, Details publicados y cancelados, 400, 404, Error, Register, Login, Participant, AccessDenied, Mine, Manage, Create/Edit/Delete/DraftDetails, roster, Admin, Admin Events, AdminUsers y las cuatro vistas de categorías. Cada muestra presentó un H1, CSS y nombres de controles inspeccionados. No se observó desbordamiento horizontal con esos datos. Los errores 400, 403, 404 y 500 se distinguieron por estado y encabezado. El 500 inducido de conexión se verificó aparte.
- El sistema visual es coherente en formularios, tarjetas y acciones. Los puntos débiles son la densidad de metadatos en listas administrativas, encabezados y etiquetas repetidas en móviles y la falta de evidencia con roles asistivos o textos adversos. La revisión del DOM y anchos no sustituye capturas visuales inspeccionadas, contraste medido, zoom, lector de pantalla o recorrido por teclado completo. Evidencia histórica de foco y Chrome disponible en RTM, con cobertura limitada a los recorridos indicados allí.
- Rendimiento: se conserva evidencia histórica del ensayo local de 500 Events/2.000 Registrations (11,8–44,6 ms catálogo y 8,7–9,8 ms Details). Se auditó estáticamente el filtro, el orden estable y `Skip/Take` aplicado antes de materializar. No se repitió esa carga ni se infiere un SLA en Azure.

## Revisión de las 111 pruebas

| Clase | Casos ejecutados | Cobertura y carencias principales |
|---|---:|---|
| AuthenticationHttpTests | 9 | Cookies, challenge, retorno local, error uniforme, logout con token y rol en sesión nueva. Añadir revocación de ticket existente, alta concurrente y límites legítimos por partición detrás del host. |
| DbInitializerTests | 2 | Inicializador repetible en limpia y con muestras previas. Falta arranque simultáneo y evidencia del procedimiento de identidades iniciales en Production. |
| EventsControllerTests | 17 | Selección, detalle, filtros, empate, páginas y capacidad SQL. Invocación directa omite binding/middleware. Añadir escritura entre conteo/página y estados vacíos por cambio de datos. |
| EventsHttpTests | 3 | Página malformada y dos tamaños inválidos a través de MVC. Añadir parámetros repetidos, HTML de todos los enlaces y paginación administrativa con 50+ filas y varios propietarios. |
| OrganizerEventHttpTests | 73 | Propiedad, roles, antiforgery, transiciones y avisos, roster, categorías, conflictos SQL, dos sesiones y diez órdenes con bloqueo observado. Añadir matriz dual-role en toda mutación de Organizer, rol retirado con ticket existente, duplicado desde un formulario abierto y desambiguación entre rechazo de aplicación e índice único. Verificar el caso de cancelación de una inscripción propia en Event Cancelled futuro. |
| ProductionBoundaryTests | 2 | Caso combinado 200/429/500 con fallo de controlador y caso de zona/DST. La prueba de fault no pasa por un intento de conexión SQL, razón por la que A02 escapó. Añadir GET/POST con fallos de conexión/timeout y comparación de todos los sinks. |
| RegistrationServiceTests | 5 | Draft/Cancelled, FK inexistente, duplicado y última plaza. Añadir simultaneidad del mismo usuario, error SQL transitorio y verificación directa del índice único User/Event con inserciones duplicadas. |

111 son casos descubiertos y ejecutados, incluidas filas de `Theory`. No se midió cobertura de líneas o ramas. La fixture aplica migraciones, aísla la base y limpia sus propias bases. Los tests con DMV requieren permisos de observación SQL sobre el servidor desechable.

## Bonificaciones y recuperación del ensayo

- **Última plaza, verificada independientemente.** El log recuperado del intento interrumpido contenía cero POST de registro. Se repitió contra Kestrel HTTPS en `localhost:5085`, con el Release local, Event 1, dos cuentas ficticias, dos contenedores de cookies y tokens antiforgery propios. Se iniciaron los dos POST antes de esperar respuestas. Ambos devolvieron 302 a Details. La primera sesión recibió el aviso Full y la segunda la confirmación. Una consulta independiente devolvió `1:1` (capacidad:inscripciones persistidas). Full fue la negativa controlada bajo el bloqueo de Event, sin excepción SQL observada en este ensayo. La prueba HTTP automatizada y el ensayo de bloqueo DMV histórico son evidencia complementaria.
- **Error inesperado, verificación parcial.** El Release intacto devolvió 500 con referencia correlacionada, encabezado neutro y enlace de recuperación ante un fallo real de conexión. La revisión posterior del HTML guardado confirmó ausencia del nombre de la base, stack trace y detalles SQL buscados. El sink registró el nombre de la base. Este caso reproduce un límite diferente al fallo intencional de controlador de la Lección 09. Ver A02 antes de grabar el bono.
- **Recuperación.** El TRX recuperado reporta 111 ejecutadas y aprobadas. Al retomar no había procesos del host o navegador de auditoría ni bases desechables activas con los prefijos auditados. La repetición detuvo el host que creó y eliminó su propia base GUID mediante `finally`. Se conservaron los archivos de evidencia y el servicio LocalDB compartido.

## Git y Release

Once commits alcanzables en las ramas locales al inicio. `17f4865` y los checkpoints por lección conservan progresión; el primer borrador `d48dec0` tiene autor histórico distinto a `veeruzz`. El análisis recorrió **333 objetos alcanzables** y buscó patrones de claves privadas, tokens conocidos y asignaciones de credenciales. Encontró candidatos en la lógica de lectura del sembrador y tres clases de prueba. La revisión de esos cuatro archivos los identificó como claves de configuración, variables o credenciales ficticias de fixture. No se detectaron rutas históricas de bases, backups, ZIP, TRX, bin, obj o archivos `.env` con los patrones aplicados. Esta búsqueda no cubre objetos inalcanzables, almacenes personales ni todos los formatos posibles de secreto.

Se recuperó un clon local separado en `artifacts/` con HEAD `39d8a30` y DLL Release generada. El resultado completo del comando de clonación/restauración no quedó disponible tras la interrupción. La regresión que sí conserva TRX corresponde al checkout auditado. Ambas evidencias son locales.

**ZIP:** 156 entradas, 36.490.696 bytes, CRC sin errores, SHA-256 `9f67d3663aa8825b69b1590ff120f45aec9c7578a420e4d4c3986e79f78f9558`, coincidente con el sidecar. Contiene `web.config`, DLL, manifiesto estático y JSON previstos. No contiene código fuente, bases, TRX ni ensamblado xUnit. El marcador del fallo temporal está ausente del ensamblado. La cadena LocalDB de Development usa autenticación integrada. No se han abierto ni exportado los secretos personales.
## Matriz de requisitos

Los intervalos incluyen todos los IDs intermedios. Local significa comportamiento respaldado por una prueba repetida o evidencia local identificada. Parcial indica una condición pendiente. Se cubren los 106 identificadores del SRS.

| Requisitos | Estado | Implementación y evidencia |
|---|---|---|
| BR-AUT-001, 003, 004 | Local | Atributos, challenge, AccessDenied y antiforgery. Pruebas HTTP de los tres roles autenticados. |
| BR-AUT-002 | Parcial | Owner en Manage, DraftDetails, Edit y comandos. Roster tiene excepción dual. Faltan mutaciones dual-role exhaustivas y sesión revocada, A04. |
| BR-CAT-001–002 | Local | Índice único con collation, normalización y FK restrictiva. SQL/HTTP de duplicado y borrado referenciado. |
| BR-EVT-001–004 | Local | Formulario, restricciones de fechas/capacidad y FK. Publish compara futuro con reloj fijo. |
| BR-EVT-005–007 | Local | Catálogo, cancelación y negativa a republicar Cancelled. HTTP con estados y reloj fijo. |
| BR-EVT-008–010 | Local | Delete bloqueado por inscripción, mínimo de capacidad y rechazo de edición de Cancelled. SQL/HTTP con relectura. |
| BR-REG-001–006 | Local | Autenticación, par único, cupo bajo bloqueo, elegibilidad, cancelación propia y recálculo. |
| FR-ACC-001–007 | Local con límites | Alta, unicidad secuencial, login válido y error uniforme, logout, protección y retorno. Faltan A04/A08. |
| FR-ADM-001–002 | Parcial | Rutas protegidas y grant/remove con cliente nuevo. Sesión existente, A04. |
| FR-ADM-003 | Local, CR-005 | SQL transversal, 10/25/50, enlaces, 400/vacío y retorno. Evidencia histórica de 36 filas y regresiones de acceso. A07 y política CR-005 abiertos. |
| FR-ADM-004–007 | Local | Cancelación preserva dueño, altas/renombres de categoría, conflictos y borrado de no referenciada. |
| FR-EVT-001–006 | Local | Alta Draft y propietario server-side, captura/validación completa, lista propia, edición elegible. |
| FR-EVT-007–011 | Local | Publicación, descubrimiento, cancelación, Details Cancelled y borrado Draft bajo reglas SQL/HTTP. |
| FR-REG-001–005 | Local | Confirmación, rechazo por par/cupo/estado/fecha, relectura SQL. La prueba de duplicado de servicio no sustituye una demostración grabada. |
| FR-REG-006–010 | Local | Mine, cancelación, recuperación del cupo, roster autorizado y recuento derivado. |
| FR-SRH-001–004 | Local | Filtro futuro Published, orden por fecha/ID, Details con capacidad y relaciones. |
| FR-SRH-005–009 | Local con límites | Título/ubicación, categoría, vacío, Details Cancelled y paginación. A07 delimita bordes. |
| NFR-SEC-001 | Parcial | Funciones protegidas, rol y owner probados. Revocación y configuración real, A04/A05. |
| NFR-SEC-002–003 | Local | Identity, hashing del framework y antiforgery probado en mutaciones. |
| NFR-SEC-004 | Local, detección limitada | Historial alcanzable y JSON revisados por patrones. Custodia del host pendiente. |
| NFR-SEC-005 | Local en la respuesta; parcial en el bono | 500 genérico, con identificación de base en sink local de conexión, A02. |
| NFR-PER-001 | Parcial | Ensayo histórico local de escala SRS. Entorno aprobado sin medir. |
| NFR-PER-002 | Local | Filtro, orden y límite SQL antes de materializar. A07. |
| NFR-USA-001–004 | Parcial | Navegación por rol, feedback y confirmaciones observados. Faltan recorridos asistivos y datos adversos. |
| NFR-ACC-001–003 | Parcial | Nombres, H1, semántica y foco histórico. Falta evaluación completa con teclado, contraste y lector de pantalla. |
| NFR-REL-001–003 | Local | Persistencia, negativas sin escritura parcial y cupo. Reinicio y restore histórico. Azure pendiente. |
| NFR-COM-001–002 | Parcial | Catálogo histórico Edge/Chrome y 26 URLs en tres anchos con Edge. Faltan flujos protegidos en segundo navegador y host aprobado. |
| UC-001–002 | Local | Catálogo/Details y alta/login/logout/challenge. Demostración desde URL desplegada pendiente. |
| UC-003–004 | Local | Inscripción, confirmación/cupo, Mine y cancelación propia. Demostración remota pendiente. |
| UC-005–006 | Local con límites | Gestión propia, roster, conteos y excepción dual. A04 y evidencia remota pendientes. |
| UC-007–008 | Local con límites | Categorías, roles, lista transversal y cancelación. CR-005, A04 y demo remota pendientes. |
| AC-001–004 | Local | UC-001–005 mediante HTTP, SQL Server y/o navegador. |
| AC-005–007 | Parcial | Invariantes, Organizer y Admin constatados localmente. A04, CR-005 y alcance de pruebas pendientes. |
| AC-008 | Parcial | Reinicio y backup/restore locales históricos. Falta reinicio/redeploy con datos en el host aprobado. |
| AC-009–010 | Local | Negativas, 500 genérico y 111 pruebas. A02 limita la seguridad del diagnóstico. |
| AC-011 | Parcial | Calidad local y ramas de prueba identificadas. Pendientes NFR operativos, accesibilidad y compatibilidad. |
| AC-012 | Pendiente | URL aprobada y demostraciones extremo a extremo en ella. |
| AC-013 | Local, entrega incompleta | README documenta configuración, migraciones y pruebas. Falta URL funcional y clon público de entrega. |

## Lecciones y documentos de entrega

| Fuente | Resultado |
|---|---|
| Capstone y Lesson 00 | Secuencia y tecnologías conformes localmente. Pendientes CR-005, videos, enlaces y aprobación del entorno. |
| Lessons 01–02 | MVC/Razor, EF SQL Server, semilla, migraciones y catálogo. Git y RTM preservan evidencia. |
| Lessons 03–04 | Filtros, paginación, 400 e Identity. Migración conservó el propietario. Pendientes A04/A07/A08. |
| Lessons 05–06 | Creación, edición, owner, transiciones y 404 genérico de Draft ajeno. |
| Lessons 07–08 | SQL real, última plaza, roster, roles, categorías y control administrativo. Falta demostración grabada. |
| Lesson 09 | 111 pruebas y ZIP local. A02 revela el fallo de conexión ausente del test. Falta verificación de logs, retención y sesión en host. |
| Lesson 10 | Gating, SHA y SQL idempotente preparados. A03, OIDC, smoke remoto y AC-012 pendientes. |
| RTM / PROGRESS / README | RTM tiene evidencia pero no los 106 IDs. PROGRESS mezcla estado histórico y cierre técnico de bonos. README documenta arranque y deja pendiente la URL. |
| Production-Readiness / Operations-SOP | Documentan responsables y revisiones. Incorporar A02 y resultados permisos/host. |
| Recovery-and-Incident-Response | Restore local ficticio medido. RPO/RTO y ensayo en destino pendientes. |
| Lesson-10-Handoff / Demonstration-Checklist | Distinguen local/remoto. Añadir duplicado con conteo estable, separar los ocho UC y completar A03/A12. |

## Estimación de la rúbrica

La estimación separa preparación técnica y puntos acreditables. Los bonos requieren video y explicación. El profesor fija +10 en conjunto, sin reparto por escenario indicado.

| Categoría | Máximo | Estado | Cierre |
|---|---:|---|---|
| GitHub | 25 | **18–21/25 de preparación técnica**. Solución/migraciones 5; pruebas y RTM 3–4; CI 4–5; CD 3–4; historial, README y enlace 3. Sin repositorio público el requisito formal queda sin acreditar. | RTM completo, repositorio público válido, evidencia CI/CD y URL funcional. |
| Demo | 50 | **0 acreditable** sin video. La evidencia local no satisface el uso del despliegue. | 4 clon/restore/build/test, 15 CI, 15 CD, 16 por los ocho UC en la URL desplegada. Video 5–7 min, CC. |
| Walkthrough | 25 | **0 acreditable** sin video. Los tres recorridos tienen implementación local. | 9 éxito, 8 duplicado e índice/conteo, 8 Draft ajeno/404. Video 10–15 min, rostro visible, CC y sin leer guion. |
| Bonos | +10 | **0 acreditable** sin demostraciones grabadas. Concurrencia sustentada; sanitización de fallo SQL pendiente. | Demostrar ambos, explicar Full bajo bloqueo y cerrar A02 antes de enseñar los logs. |

Sin enlaces válidos y evaluables hay riesgo de **0/F automático**. El máximo de **110/100** sigue condicionado a corregir los hallazgos de alta prioridad y entregar toda la evidencia remota y audiovisual. Comprobar GitHub público y YouTube público/no listado desde ventana privada. La rúbrica prevé −15 por guion leído o rostro ausente y 10 puntos por día o fracción de atraso hasta 50. No se estimó atraso sin fecha de entrega y presentación.

