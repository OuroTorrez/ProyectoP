---
id: T01
title: Configurar git y Unity para control de versiones
milestone: M0 Setup
status: Hecha
priority: Alta
area: Setup
estimate_hours: 2
actual_hours: 0
due_date: 2026-12-27
depends_on: []
github_issue: 1
---
## Objetivo
Dejar el repositorio Git y el proyecto Unity `6000.7.1f1` configurados para evitar archivos basura, corrupción de assets binarios y conflictos de escenas o prefabs.

## Entregable
- Archivo `.gitattributes` con reglas Git LFS para imágenes, audio, fuentes y binarios de Aseprite/FL Studio.
- `.gitignore` revisado (ignorando `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `~$*.xlsx`).
- Configuración de Unity en `Force Text` y `Visible Meta Files`.

## Guía paso a paso en Unity
1. En Unity Editor: menú `Edit → Project Settings → Editor`.
2. En **Version Control → Mode**, seleccionar `Visible Meta Files`.
3. En **Asset Serialization → Mode**, seleccionar `Force Text`.
4. Crear `.gitattributes` en la raíz del repo (`d:\Git\ProyectoP\.gitattributes`) e inicializar Git LFS (`git lfs install`).
5. Verificar que `.gitignore` ignore archivos temporales de Office (`~$*`) y carpetas locales de Unity.
6. Hacer commit de `.gitattributes`, `.gitignore` y cambios de `ProjectSettings/`.

## Ejemplo / Referencia
```gitattributes
*.png filter=lfs diff=lfs merge=lfs -text
*.ase filter=lfs diff=lfs merge=lfs -text
*.aseprite filter=lfs diff=lfs merge=lfs -text
*.wav filter=lfs diff=lfs merge=lfs -text
*.ogg filter=lfs diff=lfs merge=lfs -text
*.flp filter=lfs diff=lfs merge=lfs -text
*.xlsx filter=lfs diff=lfs merge=lfs -text
*.unity merge=unityyamlmerge eol=lf
*.prefab merge=unityyamlmerge eol=lf
```

## Criterio de listo
- [x] `.gitattributes` existe en la raíz y Git LFS rastrea binarios.
- [x] `EditorSettings.asset` tiene `Force Text` y `Visible Meta Files`.
- [x] `git status` no muestra archivos basura ni temporales `~$*`.
- [x] Un clon limpio del repositorio abre en Unity `6000.7.1f1` sin errores de proyecto.

## Notas
El archivo `Proyecto P – Tablero de desarrollo.xlsx` quedó respaldado en la raíz; este tablero Markdown lo reemplaza como fuente de verdad.

Se configuró Git LFS localmente y se verificaron los atributos y las exclusiones. Los ajustes de serialización y metadatos de Unity ya estaban activos. El Editor 6000.7.1f1 abrió el clon en modo batch y terminó con código 0. El registro mostró un fallo inicial de conexión de licencias, seguido de la resolución de los permisos y el cierre correcto. La verificación de integridad del proyecto no encontró errores ni advertencias.
