---
id: T03
title: Convenciones del repo y decisiones iniciales
milestone: M0 Setup
status: Hecha
priority: Media
area: Setup
estimate_hours: 2
actual_hours: 0
due_date: 2027-01-03
depends_on: [T01]
github_issue: 3
---
## Objetivo
Documentar reglas de ramas, commits, nombres en C#/Unity y revisar las decisiones abiertas del GDD que desbloquean los hitos `M2`–`M6`.

## Entregable
- `README.md` actualizado con flujo de ramas, formato de commits y enlace al tablero `docs/roadmap/README.md`.
- Revisión inicial de `docs/roadmap/DECISIONS.md` (`D01`–`D10`).

## Guía paso a paso en Unity
1. Definir convención de nombres para assets:
   - ScriptableObjects: `SO_<Tipo>_<Nombre>` (ej. `SO_Terrain_Bosque`).
   - Prefabs: `PF_<Modulo>_<Nombre>` (ej. `PF_Grid_HexTile`).
   - Escenas: `SC_<Nombre>` (ej. `SC_Base`, `SC_Expedition`, `SC_Combat`).
2. Documentar estas convenciones y el flujo de ramas (`main` estable + ramas `feat/TXX-descripcion`) en `README.md`.
3. Revisar `D03` (lista de recursos y valores iniciales) y `D02` (alcance MVP) antes de empezar `M2`.

## Ejemplo / Referencia
```text
feat(T04): agregar HexCoord axial con vecinos y distancia
fix(T06): corregir offset de selección en hover isométrico
docs(roadmap): actualizar estado de T01 a Hecha
```

## Criterio de listo
- [x] `README.md` documenta ramas, commits, nombres de assets y enlace a `docs/roadmap/README.md`.
- [x] `docs/roadmap/DECISIONS.md` revisado y con responsables/fechas vigentes.

## Notas
No bloquea `M1`, pero sí ayuda a mantener orden cuando empiece el código en `T04`.

Convenciones acordadas y documentadas en README. Se revisaron D01–D10 el 2026-12-20. D08–D10 quedan aplazadas y los detalles pendientes de D03 y D07 se ajustarán durante el desarrollo.
