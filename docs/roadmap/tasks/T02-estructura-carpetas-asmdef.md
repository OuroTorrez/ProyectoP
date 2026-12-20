---
id: T02
title: Estructura de carpetas y assembly definitions
milestone: M0 Setup
status: Hecha
priority: Alta
area: Setup
estimate_hours: 3
actual_hours: 0
due_date: 2026-12-27
depends_on: [T01]
github_issue: 2
---
## Objetivo
Organizar `Assets/_Project/` por módulos claros usando Assembly Definitions (`.asmdef`) para acelerar compilación, evitar dependencias circulares y facilitar pruebas EditMode.

## Entregable
Estructura modular en `Assets/_Project/` con `.asmdef` para `Core`, `Base`, `Expedition`, `Combat`, `Narrative`, `UI`, `Audio` y `Tests/EditMode`.

## Guía paso a paso en Unity
1. En la ventana `Project`: clic derecho en `Assets → Create → Folder` y nombrar `_Project`.
2. Dentro de `Assets/_Project/`, crear subcarpetas: `Core`, `Base`, `Expedition`, `Combat`, `Narrative`, `UI`, `Audio`, `Art`, `Data`, `Prefabs`, `Scenes`, `Tests/EditMode`.
3. En cada carpeta de código (`Core`, `Base`, `Expedition`, `Combat`, `Narrative`, `UI`, `Audio`): clic derecho → `Create → Scripting → Assembly Definition`.
4. Nombrar cada ensamblado `ProyectoP.<Modulo>` (ej. `ProyectoP.Core`).
5. Configurar referencias en el **Inspector** de cada `.asmdef`:
   - `Core`: sin dependencias de módulos del juego.
   - `Base`, `Expedition`, `Combat`, `Narrative`: referencian a `ProyectoP.Core`.
   - `UI`: referencia a los módulos que necesite mostrar.
6. En `Tests/EditMode`: crear `ProyectoP.Tests.EditMode.asmdef`, marcar **Test Assemblies** y plataforma solo **Editor**.

## Ejemplo / Referencia
```text
Assets/_Project/
├── Core/ProyectoP.Core.asmdef
├── Base/ProyectoP.Base.asmdef
├── Expedition/ProyectoP.Expedition.asmdef
├── Combat/ProyectoP.Combat.asmdef
├── Narrative/ProyectoP.Narrative.asmdef
├── UI/ProyectoP.UI.asmdef
├── Audio/ProyectoP.Audio.asmdef
├── Art/
├── Data/
├── Prefabs/
├── Scenes/
└── Tests/EditMode/ProyectoP.Tests.EditMode.asmdef
```

## Criterio de listo
- [x] Todas las carpetas y `.asmdef` creados en `Assets/_Project/`.
- [x] Console de Unity compila sin errores ni warnings de referencias circulares.
- [x] `Window → General → Test Runner` detecta el ensamblado `EditMode`.

## Notas
No mover `Assets/Scenes/MainMenu.unity` hasta actualizar `Build Profiles / Scenes in Build`.

Se crearon los siete ensamblados de juego y el ensamblado EditMode. Unity 6000.7.1f1 compiló una copia del proyecto sin errores de compilación ni referencias circulares. El Test Runner ejecutó 7 pruebas EditMode de carga de ensamblados, todas correctas. Se mantuvo `Assets/Scenes/MainMenu.unity` en su ubicación original.
