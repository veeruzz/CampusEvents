# Guía local de Claude Code en CEMS

## Iniciar

Abre PowerShell y entra siempre en la carpeta del proyecto: de ella dependen las instrucciones, los
permisos y el historial de sesiones.

```powershell
Set-Location "$HOME\OneDrive\Desktop\CampusEvents"
claude --name cems-auditoria
```

La primera vez, acepta la confianza en la carpeta si la solicita. Dentro de Claude, `/memory` debe mostrar
`CLAUDE.md` y `/permissions` las reglas del proyecto. Si caduca la sesión de Anthropic, usa `/login`.

## Reanudar

| Necesidad | Comando |
|---|---|
| Continuar la última conversación de esta carpeta | `claude --continue` |
| Elegir entre las anteriores | `claude --resume` |
| Abrir una por nombre | `claude --resume cems-auditoria` |
| Bifurcar sin alterar la original | `claude --continue --fork-session` |
| Solo analizar, sin cambios | `claude --permission-mode plan` |

Dentro de una sesión: `/resume` cambia de conversación, `/rename` le pone nombre y `/exit` sale. Las
conversaciones quedan en tu perfil de Windows, no en el repositorio, y se borran a los 30 días sin uso.
Lo importante debe quedar en los documentos del proyecto.

## Alternar entre Codex y Claude

1. Pide al agente activo que termine y que actualice el tablero en `PROGRESS.md`.
2. Comprueba `git status`. Haz que se confirmen los cambios pendientes antes de ceder el turno.
3. Cierra o deja inactiva esa sesión y abre la otra.

`AGENTS.md` no se modificó, así que Codex no conoce el protocolo por sí solo. Al abrirlo, dile:

> Antes de actuar, lee «Coordinación entre agentes» en PROGRESS.md y respeta el turno. Claude es auditor independiente.

## Permisos

| Nivel | Operaciones |
|---|---|
| Sin preguntar | Leer el proyecto y `../FullStack`, buscar, `git status/log/diff` |
| Pide permiso | Compilar, probar, ejecutar la app, commits y ramas, editar documentos, todo lo demás |
| Bloqueado | Editar código, pruebas, workflows, Release, `FINAL-AUDIT.md` o `FINAL-REMEDIATION.md`; `git push`, `gh`, `az`; borrado destructivo; leer secretos |

El modo automático y el de omitir permisos quedan desactivados aquí. Al aprobar, prefiere «Sí» a «no volver
a preguntar»: lo segundo crea una autorización permanente en `.claude/settings.local.json`.

Las reglas son una barrera contra errores, no un aislamiento total: un script aprobado por ti puede escribir
en cualquier archivo. Lee cada comando antes de aceptarlo.

## Comprobar que nada cambió

```powershell
git status --short -- src tests .github docs
git diff --stat ce1ecd9 -- src tests .github docs
(Get-FileHash artifacts\final-remediation\cems-release.zip -Algorithm SHA256).Hash
```

Los dos primeros no deben mostrar nada mientras no haya correcciones nuevas. El último debe dar
`36B363DECF70626868F6B16539C112419C72E43801FFF9A39F19E6643E37268D`.

## Siguiente paso: la auditoría

Aún no ha comenzado. Sus hallazgos irán solo a `CLAUDE-INDEPENDENT-AUDIT.md`. Cuando decidas iniciarla, dilo expresamente:

> Autorizo iniciar la auditoría independiente sobre el commit actual. Solo lectura del código.

Para que Claude implemente en el futuro, pídele cambiar su rol: habrá que ajustar `CLAUDE.md` y
`.claude/settings.json` con tu aprobación.
