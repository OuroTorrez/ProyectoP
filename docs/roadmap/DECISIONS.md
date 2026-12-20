# Decisiones de diseño — Proyecto P

Registro vivo de decisiones abiertas del **GDD v2.0.0**. Cada tarea en `docs/roadmap/tasks/` puede referenciar estos IDs en su campo `depends_on`.

Estados válidos: `Abierta` | `Decidida` | `Aparcada`

| ID | Decisión pendiente | Estado | Bloquea / Necesaria antes de | Fecha límite | Tareas relacionadas | Resolución |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| D01 | Estilo de arte final (Aseprite con shader crayón/cómic u otra técnica 2D) | Abierta | M6 Vertical slice | 2027-05-16 | T41 | _Pendiente_ |
| D02 | Alcance del MVP de portafolio (número de actos, zonas de expedición y jefes) | Abierta | M3 Expedición | 2027-02-28 | T15 | _Pendiente_ |
| D03 | Lista final de recursos y valores iniciales de la base (ej. madera, chatarra, alimento, energía) | Abierta | M2 Base | 2027-01-17 | T08, T09 | _Pendiente_ |
| D04 | Cuántas clases y peleadores incluye el MVP (mínimo sugerido: 2 clases base + 1 especial) | Abierta | M4 Combate | 2027-03-28 | T20, T23, T37, T38 | _Pendiente_ |
| D05 | Duración objetivo de una partida y velocidad de la cuenta regresiva (amenaza de la ruina) | Abierta | M5 Bucle cerrado | 2027-04-25 | T26, T29 | _Pendiente_ |
| D06 | Qué es la ruina y su origen (solo lo necesario para pistas e implícitos del Acto 1) | Abierta | M6 Vertical slice | 2027-05-16 | T30 | _Pendiente_ |
| D07 | Nombres de facciones, umbrales de relación oculta (hostil/neutral/favorable) y sus eventos | Abierta | M5 Bucle cerrado | 2027-04-25 | T40 | _Pendiente_ |
| D08 | Reglas avanzadas de adyacencia de edificios (bonos cruzados entre distintos tipos; la regla base sí entra en `T34`) | Aparcada | Después de M6 | — | T34 | _Regla base en v0.1; bonos cruzados fase 2_ |
| D09 | Monetización y requisitos mínimos de sistema | Aparcada | Después de M6 | — | — | _Pendiente_ |
| D10 | Nombre definitivo del proyecto | Aparcada | Después de M6 | — | — | _Pendiente_ |

---

## Cómo actualizar una decisión

1. Cambia `Estado` a `Decidida` (o `Aparcada`).
2. Escribe la respuesta concreta en la columna `Resolución` (y la fecha).
3. Actualiza el GDD si la decisión afecta reglas de juego, contenido o alcance.
4. Quita o marca como resuelta la dependencia en las tareas correspondientes de `docs/roadmap/tasks/`.
