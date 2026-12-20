# Decisiones de diseño — Proyecto P

Registro vivo de decisiones del **GDD v2.0.0**. Cada tarea en `docs/roadmap/tasks/` puede referenciar estos IDs en su campo `depends_on`.

Estados válidos: `Abierta` | `Decidida` | `Aparcada`

| ID | Decisión | Estado | Bloquea / Necesaria antes de | Fecha límite | Tareas relacionadas | Responsable | Revisada | Resolución |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| D01 | Estilo de arte final | Decidida | M6 Vertical slice | 2027-05-16 | T41 | Diseño | 2026-12-20 | Pixel art con Aseprite y acabado de crayón o cómic mediante shaders. Sujeto a cambios tras validar muestras. |
| D02 | Alcance del MVP de portafolio | Decidida | M3 Expedición | 2027-02-28 | T15 | Diseño | 2026-12-20 | Un acto, una zona de expedición y un jefe. |
| D03 | Recursos iniciales de la base | Decidida | M2 Base | 2027-01-17 | T08, T09 | Diseño | 2026-12-20 | Madera, alimento y chatarra. Las cantidades iniciales se ajustarán manualmente durante el desarrollo. |
| D04 | Clases y personajes | Decidida | M4 Combate | 2027-03-28 | T20, T23, T37, T38 | Diseño | 2026-12-20 | Dos clases básicas y un personaje especial. |
| D05 | Duración objetivo de partida | Decidida | M5 Bucle cerrado | 2027-04-25 | T26, T29 | Diseño | 2026-12-20 | 30–45 minutos como objetivo inicial. Ajustar el ritmo mediante playtests. |
| D06 | Origen de la ruina | Decidida | M6 Vertical slice | 2027-05-16 | T30 | Diseño | 2026-12-20 | Mantener el origen desconocido durante el Acto 1. La civilización responsable es la nuestra. |
| D07 | Facciones y relaciones | Decidida | M5 Bucle cerrado | 2027-04-25 | T18, T40 | Diseño | 2026-12-20 | Entre dos y tres facciones, con estados hostil, neutral y favorable. Priorizar su trasfondo y progreso. Nombres y umbrales pendientes de concretar. |
| D08 | Adyacencia avanzada de edificios | Aparcada | Después de M6 | — | T34 | Diseño | 2026-12-20 | El MVP incluye bonos sencillos entre edificios del mismo tipo. Los bonos cruzados quedan para después de M6. |
| D09 | Monetización y requisitos mínimos | Aparcada | Después de M6 | — | — | Diseño | 2026-12-20 | Revisar tras el vertical slice. |
| D10 | Nombre definitivo | Aparcada | Después de M6 | — | — | Diseño | 2026-12-20 | Definir cuando la identidad narrativa esté establecida. Se mantiene Proyecto P como nombre provisional. |

---

## Cómo actualizar una decisión

1. Cambia `Estado` a `Decidida` (o `Aparcada`).
2. Escribe la respuesta concreta en la columna `Resolución` (y la fecha).
3. Registra el responsable y la fecha de revisión.
4. Actualiza el GDD si la decisión afecta reglas de juego, contenido o alcance.
5. Quita o marca como resuelta la dependencia en las tareas correspondientes de `docs/roadmap/tasks/`.
