---
id: T32
title: Playtest con 2 o 3 personas
milestone: M6 Vertical slice
status: Por hacer
priority: Alta
area: QA
estimate_hours: 4
actual_hours: 0
due_date: 2027-06-13
depends_on: [T31]
github_issue: 32
---
## Objetivo
Observar a jugadores reales enfrentando el vertical slice sin guía verbal para detectar fricciones de UI, balance o claridad de mecánicas.

## Entregable
- Documento `docs/roadmap/PLAYTEST_V01.md` con observaciones por jugador y lista priorizada de hallazgos.
- Cada hallazgo clasificado explícitamente como `Corregir ahora` (antes de v0.1) o `Aparcar` (post-v0.1).

## Guía paso a paso en Unity
1. Generar una build de prueba rápida desde `File → Build Profiles → Build` (`Windows`).
2. Pedir a 2–3 personas que jueguen ~15–25 min sin darles instrucciones.
3. Anotar dónde dudan, qué no entienden en el HUD, bugs y qué parte les gustó más.
4. Crear nuevas tareas (o issues en GitHub) solo para los hallazgos `Corregir ahora`.

## Ejemplo / Referencia
```markdown
| Hallazgo | Frecuencia | Severidad | Decisión |
| :--- | :---: | :---: | :--- |
| No quedaba claro cómo asignar aldeanos | 2/3 | Alta | Corregir ahora |
```

## Criterio de listo
- [ ] Al menos 2 sesiones de playtest completas documentadas.
- [ ] Todos los hallazgos clasificados en `Corregir ahora` o `Aparcar`.
- [ ] Bugs críticos de v0.1 corregidos antes de `T33`.

## Notas
Si surgen cambios de diseño importantes, actualizar `docs/roadmap/DECISIONS.md`.
