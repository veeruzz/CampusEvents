# Remediación local definitiva de CEMS

El código funcional se verificó sobre el commit `ef7eac35484159d193ddc67855d09fd4e327d7d1` y el árbol Git `9e62e4f97b5d13df99c3394e811fb4cb97946558`. El commit contiene los 25 archivos revisados. La rama es `final-remediation-02`.

## Evidencia local

| Hallazgo | Resultado |
|---|---|
| C02 | Una segunda conexión eliminó la categoría entre la lectura y el UPDATE de Edit. La petición devolvió 404. SQL confirmó que la fila borrada no se recreó y que no había un Event vinculado. |
| A1 | Identity y EF Core usan 10.0.16 con `net10.0`. El aviso GHSA-47j5-f64q-w7xc afecta al procesamiento de passkeys de Identity. La aplicación usa formularios de contraseña y no ofrece un endpoint de passkeys. NuGet no reportó paquetes directos ni transitivos vulnerables en las fuentes consultadas. Las compilaciones conservaron las advertencias habilitadas. |
| C04 | El inventario normalizado del SRS v1.4.0 coincide exactamente con los 106 identificadores de la RTM. La matriz distingue comprobaciones locales, aceptación alojada y decisiones del curso. |
| C09 | La campaña inicial detectó 18 grupos. El ejecutor abortó cuatro baselines por una dependencia ausente antes de correr pruebas. Una repetición aislada detectó los cuatro restantes. Se verificaron siete controles del clasificador. El ajuste posterior del nombre del parámetro de selección evita que PowerShell convierta las etiquetas de grupos en arreglos al imprimirlas. |
| C10 | El clon local limpio del commit restauró, compiló, aplicó cuatro migraciones, aprovisionó dos roles en un catálogo nuevo y devolvió HTTP 200 en `https://localhost:7180/Events`. El ensayo generó las contraseñas ficticias en el proceso y conservó el catálogo `CemsLocal_3ff09d562c05479d932066cbea13d79a`. |
| A2–A6 y C13 | Edge recorrió 13 paradas de teclado autenticadas con foco de 3 px y contraste mínimo de 7,37:1 en el recorrido. La vista administrativa ajustó un título de 200 caracteres a 320, 390 y 1280 CSS px. Create y Edit mostraron los errores asociados en el árbol accesible y cero violaciones CSP. Las capturas y métricas son de anchos emulados. El zoom nativo y el lector de pantalla siguen sin verificar. |
| C17 | Las pruebas de SQL ausente y la caída de LocalDB comprobaron la referencia y el número SQL 4060 en el diagnóstico acotado. El HTML y el registro observado excluyeron los marcadores sensibles evaluados. |
| C18 | CI usa upload-artifact v7 y CD usa download-artifact v8. La configuración mantiene el artefacto por SHA y verifica el checksum del ZIP antes de promoverlo. La ejecución alojada requiere GitHub y Azure autorizados. |

## Regresión y aserciones

Debug y Release pasaron 147 de 147 pruebas sobre la corrección del 500 autenticado. La comparación de los TRX con el checkpoint `ce1ecd9` conservó los 115 casos históricos. Un análisis con el parser de C# de Roslyn comparó los tokens de cada invocación `Assert`, incluidos sus argumentos y predicados. Encontró las 441 aserciones originales en los métodos correspondientes y ninguna faltante. Cuatro aserciones de última plaza se trasladaron a `VerifyLastSeatAsync`. La entrada histórica sigue invocándolo con RCSI desactivado y la suite incluye un caso adicional con RCSI activado.

## ZIP definitivo

El clon limpio pasó 147/147 en Debug y 147/147 en Release, sin advertencias de compilación. La revisión publicada se verificó mediante el ProductVersion `1.0.0+ef7eac35484159d193ddc67855d09fd4e327d7d1`. El ZIP `cems-release-ef7eac3.zip` mide 36.410.680 bytes y tiene SHA-256 `63CD26782F8540A3263745C290A2E52CB1601FEAE79B1BB2D32247C957C5B7C2`. Sus 144 entradas coincidieron byte por byte por hash con los archivos publicados. Se descartaron configuraciones de Development, símbolos, binarios de pruebas, registros, catálogos de base de datos y archivos de claves. Tras extraer el ZIP en TEMP, el catálogo respondió HTTP 200 sobre HTTPS y presentó la cabecera CSP esperada en Production.

La inspección previa al respaldo registró coincidencias del patrón genérico de asignación de credenciales en dos bibliotecas nativas de MSAL para macOS. Ambos archivos coincidieron byte por byte con el paquete NuGet `Microsoft.Identity.Client.NativeInterop/0.20.6`. Las 16 coincidencias corresponden a selectores Objective-C delimitados por dos puntos. El diagnóstico preserva rutas, hashes, conteos y forma de las coincidencias. Se preparó una revisión del escáner acotada a esas rutas, hashes y selectores exactos. El ZIP verificado se conserva íntegro.

## Respaldo e integridad

El respaldo persistente está en `C:\Users\iande\CampusEvents-Evidencias\2026-12-10-remediacion-definitiva-ef7eac3`. El origen se preparó en TEMP porque Windows marcó la carpeta OneDrive como punto de reanálisis. La copia temporal se comparó con los originales por tamaño y SHA-256 antes de ejecutar el lanzador v3 autorizado. La inspección del origen incluyó el ZIP y las excepciones aprobadas para los selectores de MSAL. El escáner registró cero hallazgos pendientes.

- Los 136 archivos originales suman 51.386.784 bytes. La comparación con el respaldo persistente devolvió cero diferencias.
- `MANIFIESTO-SHA256.csv` cubre los 136 archivos y el informe de inspección, con 137 entradas y 51.441.030 bytes. El SHA-256 del manifiesto es `12A0E3D0062BF6DCB90B3599574A606065E0647DA9538C4DEA1BBB7BEFAD400D`. La carpeta tiene 139 archivos y 51.457.196 bytes al incluir el manifiesto y su checksum.
- Los 355 archivos del respaldo histórico coincidieron con su manifiesto antes y después de copiar. El manifiesto histórico conserva el SHA-256 `A1EE6E3B080FC4E34CB3A4E971CAC9F3E91AE7455CE42EF5DCE69063FCE31A3C`. Los tres ZIP históricos conservaron sus tamaños y sus hashes.

## Bonificaciones

Dos usuarios con sesiones HTTPS independientes compitieron por una plaza del evento 2. Ambos POST devolvieron 302. Uno confirmó y el otro mostró el rechazo por cupo lleno. SQL comprobó una inscripción y ninguna violación de restricciones. La implementación conserva `UPDLOCK, HOLDLOCK`. La lista de consultas al profesor explica la discrepancia entre ese diseño de la Lección 07 y la mención de una excepción en la rúbrica.

El primer ensayo de caída detectó que el 500 autenticado mostraba el correo en la cabecera compartida. El Release corregido suprimió ese contenido en el layout de error. La repetición produjo cuatro HTTP 500 genéricos con referencias distintas para el catálogo, el POST de login, Home autenticado y My Registrations. Las cuatro referencias se correlacionaron con SQL 4060. El control anónimo Home devolvió 200. Las huellas de seis tablas permanecieron iguales entre antes y después de la caída. El catálogo volvió a ONLINE, HTTPS se recuperó en 5,29 s y una comprobación independiente confirmó la persistencia, la integridad y la ausencia de procesos residuales.

El lanzador original de la repetición devolvió 1 aunque `bonus-report.json` contiene todos los resultados y el stderr de Node está vacío. Un ensayo independiente reprodujo el problema de supervisión en Windows PowerShell. `Start-Process -PassThru` seguido de `WaitForExit` puede dejar `ExitCode` sin valor si no se retiene un handle al proceso. La comparación de ese valor con 0 activa el fallo del lanzador. En seis ensayos sin retener el handle se reprodujo el valor ausente. En seis ensayos con el handle retenido se distinguieron correctamente las salidas 0 y 7. Se conserva una copia de la corrección del lanzador como evidencia. Esta corrección se probó con procesos inocuos y la caída SQL completa se verificó con el informe y la consulta independiente de la repetición anterior.

## Decisiones pendientes

C12 y C15 siguen pendientes de decisión del propietario. Las alternativas, las consecuencias para las sesiones y los eventos Published, y las consultas al profesor se detallan en [Decisiones pendientes](Final-Remediation-Decisions.md). La zona horaria probada fue temporal. La aprobación de CR-005, la zona del despliegue y el criterio académico de la última plaza requieren confirmación del curso. La aceptación externa mantiene pendientes GitHub, CI/CD alojado, Azure, URL pública y los videos.

La revisión contrastó el SRS, la rúbrica y los apartados de las lecciones aplicables a los hallazgos. La lectura íntegra de las once lecciones solicitada al inicio no quedó acreditada en este turno.
