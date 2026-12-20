---
id: T41
title: Pipeline visual base (Aseprite + shader crayón/cómic)
milestone: M6 Vertical slice
status: Por hacer
priority: Alta
area: Arte
estimate_hours: 6
actual_hours: 0
due_date: 2027-05-30
depends_on: [T28, D01]
github_issue: 41
---
## Objetivo
Reemplazar los placeholders más visibles por el estilo visual definido en el GDD (págs. 6–7): tiles hexagonales isométricos 2D hechos en Aseprite con una prueba limpia de shader estilo crayón/cómic/granulado.

## Entregable
- Paleta y guía corta de exportación desde Aseprite (PPU consistente, pivot en base del hexágono).
- Set mínimo de sprites (3 terrenos, 3 edificios, 2 unidades, 1 enemigo).
- Material/shader 2D base con textura granulada o borde tipo lápiz/cómic (si `D01` confirma shader).

## Guía paso a paso en Unity
1. Exportar sprites desde Aseprite en PNG (`Assets/_Project/Art/Sprites/`) con dimensiones uniformes.
2. En Unity **Inspector** de cada sprite:
   - `Texture Type`: `Sprite (2D and UI)`.
   - `Pixels Per Unit`: valor único para todo el proyecto (ej. `32` o `64`).
   - `Filter Mode`: `Point (no filter)` si es pixel art nítido o `Bilinear` si es trazo suave.
   - `Compression`: `None` durante el prototipo.
   - Pulsar **Apply**.
3. Si se usa estilo crayón/granulado: crear un `Shader Graph → 2D → Sprite Lit/Unlit` (si URP está instalado) o un material con overlay de textura de papel/grano.
4. Asignar los sprites y material en los prefabs de tiles, edificios y unidades.

## Ejemplo / Referencia
```text
Assets/_Project/Art/
├── Palettes/
├── Sprites/Tiles/
├── Sprites/Buildings/
├── Sprites/Units/
└── Materials/MAT_Crayon2D.mat
```

## Criterio de listo
- [ ] `D01` decidida y documentada en `DECISIONS.md`.
- [ ] Tiles, edificios básicos y unidades usan arte coherente en la misma escala PPU.
- [ ] La vista isométrica 2D se lee claramente sin ruido visual que tape la UI.

## Notas
Nueva tarea agregada para cubrir el estilo visual del GDD antes del playtest de `M6`.
