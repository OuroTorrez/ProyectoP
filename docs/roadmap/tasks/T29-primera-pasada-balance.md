---
id: T29
title: Primera pasada de balance
milestone: M5 Bucle cerrado
status: Por hacer
priority: Media
area: QA
estimate_hours: 4
actual_hours: 0
due_date: 2027-05-16
depends_on: [T28, D05]
github_issue: 29
---
## Objetivo
Ajustar los números iniciales de economía, producción, entrenamiento, investigación, combate y velocidad de amenaza para que la partida tenga tensión real y duración cercana a `D05`.

## Entregable
- Documento `docs/roadmap/BALANCE.md` con tabla de números clave (costos, tiempos, HP, daño, amenaza).
- Registro de 3 partidas de prueba anotando duración, recursos sobrantes y puntos donde el juego se sintió lento o injusto.

## Guía paso a paso en Unity
1. Ajustar valores únicamente en los `ScriptableObject` de `Assets/_Project/Data/` (evitar constantes mágicas en scripts).
2. Jugar 3 partidas completas en Play Mode anotando: minuto de primer edificio, primer peleador entrenado, primera expedición, victoria/derrota.
3. Ajustar tasas de `ResourceStore`, `GameClock`, `ThreatSystem` y daño/HP enemigo según hallazgos.

## Ejemplo / Referencia
```markdown
| Métrica | Partida 1 | Partida 2 | Partida 3 | Meta D05 |
| :--- | :---: | :---: | :---: | :---: |
| Primer peleador | 4 min | 3 min | 3 min | ~3 min |
| Duración total | 28 min | 22 min | 20 min | 20–25 min |
```

## Criterio de listo
- [ ] `docs/roadmap/BALANCE.md` existe con los números ajustados.
- [ ] 3 partidas de prueba completadas y documentadas.
- [ ] Ninguna mecánica bloquea la partida por falta de recursos o exceso de dificultad al inicio.

## Notas
Usar estos datos como base antes de sumar contenido narrativo en `T30`.
