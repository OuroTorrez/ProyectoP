---
id: T30
title: Contenido del Acto 1
milestone: M6 Vertical slice
status: Por hacer
priority: Alta
area: Narrativa
estimate_hours: 8
actual_hours: 0
due_date: 2027-06-06
depends_on: [T29, T40, D06]
github_issue: 30
---
## Objetivo
Poblar el **Acto 1 ("Despertar")** del GDD (pág. 10) con contenido real que transmita el tono misterioso, emergente e interpretativo del mundo.

## Entregable
- 10 `EventData` (`ScriptableObject`) con decisiones, consecuencias y pistas implícitas sobre la ruina.
- Líneas cortas de diálogo/comentarios de aldeanos al llegar o trabajar.
- Al menos 1 encuentro con facción (`T40`) y 1 forma de desbloquear el primer peleador especial (`T38`).

## Guía paso a paso en Unity
1. Crear los 10 assets `SO_Event_*` en `Assets/_Project/Data/Events/Act1/`.
2. Revisar cada evento en el Inspector: texto breve, tono contenido (estilo *A Dark Room*), opciones con trade-offs reales.
3. Crear un `ScriptableObject` `VillagerChatterData` con frases cortas categorizadas por estado (inicio, crecimiento, amenaza alta).
4. Integrar las líneas en un pequeño registro/log textual en la esquina de `SC_Base`.

## Ejemplo / Referencia
```text
"Un aldeano encontró una marca raspada en la madera de la cabaña.
Nadie recuerda haberla hecho."
```

## Criterio de listo
- [ ] Existen 10 eventos jugables del Acto 1 en `Assets/_Project/Data/Events/Act1/`.
- [ ] El registro de aldeanos muestra frases contextuales sin saturar la pantalla.
- [ ] El Acto 1 es jugable de inicio a fin con coherencia narrativa respecto a `D06`.

## Notas
Estimación ajustada de 5h → 8h por redacción, integración y revisión de consistencia con el GDD.
