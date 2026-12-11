# Aceptación final de CEMS

**Fecha:** 2026-12-10. **Auditor:** Claude. **Objeto:** Release funcional `0dfffcb`, HEAD `12a45e3`. La evidencia está en [CLAUDE-REVERIFICATION.md](CLAUDE-REVERIFICATION.md).

## 1. Decisión

| Pregunta | Decisión |
|---|---|
| ¿Se puede entregar hoy? | **NO-GO** |
| ¿Se puede pasar a correcciones y publicación? | **CONDITIONAL GO** |

**Por qué NO-GO.** No existen repositorio público, URL ni videos. La rúbrica impone cero por enlaces rotos o privados, y sin entregables no hay nada que calificar.

**Por qué CONDITIONAL GO.** La aplicación está lista en local: 137/137 pruebas, sin sobrecupo en la última plaza y con errores seguros. Ningún defecto conocido daña datos ni impide los ocho casos de uso.

## 2. Condiciones

### Para publicar y desplegar

| # | Condición | Responsable |
|---:|---|---|
| 1 | C02 corregido, con su prueba de regresión | Codex |
| 2 | A1 (aviso de Identity) corregido o aceptado por escrito | Codex y propietario |
| 3 | `RTM.MD` y `README.MD` reflejan el estado real (C04, C10) | Codex |
| 4 | Foco de teclado visible (A2) | Codex |
| 5 | C09 y los demás hallazgos de accesibilidad (A3–A6) atendidos, por decisión del propietario | Codex |
| 6 | Suite completa en verde y ZIP regenerado desde un commit limpio | Codex |
| 7 | Reverificación de 1–6 | Claude |
| 8 | Autorización para GitHub y Azure, con costo conocido | Propietario |

### Para entregar

| # | Condición | Responsable |
|---:|---|---|
| 9 | Repositorio público con rama `main`; clona y compila en otro equipo | Propietario |
| 10 | CI en verde y CD desplegado, ambos alojados | Propietario |
| 11 | UC-001 a UC-008 probados en la URL, y URL en el README (AC-012) | Propietario y Claude |
| 12 | Dos videos con rostro visible en el de código, sin leer guion y con subtítulos revisados | Propietario |
| 13 | Enlaces comprobados en una ventana privada | Propietario |

## 3. Preguntas para el profesor

1. **Bonificación 1.** La rúbrica pide una «database concurrency exception», pero la Lección 07 exige un bloqueo con el que no se produce. ¿Basta mostrar el bloqueo y el rechazo controlado?
2. **SRS.** La Lección 09 trata v1.4.0/CR-005 como aprobado; el propio SRS dice «pending approval». ¿Cuál rige?
3. **Zona horaria** de Production.
4. **Uso de IA.** `CLAUDE.md`, `AGENTS.md` y estos informes serían públicos. ¿Lo permite la política del curso?

## 4. Estimación académica

**Hoy: 0/100.** Lo siguiente es **juicio del auditor**, no una medición: 75 de los 100 puntos dependen de videos que no existen.

| Bloque | Máx. | Preparación actual | Estimado si se cumplen las condiciones |
|---|---:|---|---:|
| Solución, código y migraciones | 5 | Lista | 5 |
| Pruebas y RTM | 5 | 137/137; falta C04 | 4–5 |
| CI | 5 | Escrito, sin ejecutar | 4–5 |
| CD | 5 | Escrito, sin ejecutar | 4–5 |
| Historial, higiene, README y URL | 5 | Falta C10 y la URL | 4–5 |
| Video demo | 50 | No existe | 44–50 |
| Video de código | 25 | No existe | 22–25 |
| **Total** | **100** | | **87–100** |
| Bonificación 1, última plaza | 5* | Probada en local; excepción ausente | 2–5 |
| Bonificación 2, error seguro | 5* | Probada en local | 4–5 |

\* La rúbrica da 10 puntos en total sin repartirlos; se **supone** 5 y 5.

- **Mayor riesgo:** el despliegue. CI (15) y CD (15) en el video, más UC en la URL (16), suman 46 puntos que hoy no se pueden demostrar.
- **Bonificación 1:** el mínimo refleja que el profesor exija la excepción literalmente. Al grabar, conviene explicar el bloqueo tal como es y no presentar el índice único como si protegiera el cupo.
- **Penalizaciones:** −15 por leer guion o no mostrar el rostro; −10 por día de retraso, hasta −50.

## 5. Limitaciones y decisiones

Solo C11 está aceptado por el propietario. La decisión GO/NO-GO y las estimaciones son del auditor.

| Asunto | Estado |
|---|---|
| C11: POST con sesión nueva de un Administrator revocado | **NOT VERIFIED**, aceptado por el propietario el 2026-12-10. La revisión estática hace esperar una denegación |
| C09: la suite no detecta todas las mutaciones | PARTIAL; el propietario exige atenderlo en la última remediación |
| C12: cookie válida tras cerrar sesión | Pendiente de decisión del propietario; **no aceptado** |
| C15: mover un evento publicado al pasado | Pendiente de decisión del propietario; **no aceptado** |
| Accesibilidad | El propietario exige atender A2–A6 en la última remediación. No se afirma conformidad WCAG |

## 6. Cuándo cambia la decisión

- **GO para publicar:** condiciones 1–8 cumplidas.
- **GO para entregar:** condiciones 1–13 cumplidas.
- **Vuelta a NO-GO:** un sobrecupo, datos ajenos visibles, un secreto en Git o un clon que no compile.
