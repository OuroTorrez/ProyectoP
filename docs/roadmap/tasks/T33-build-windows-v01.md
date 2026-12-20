---
id: T33
title: Build de Windows y versión 0.1
milestone: M6 Vertical slice
status: Por hacer
priority: Alta
area: QA
estimate_hours: 3
actual_hours: 0
due_date: 2027-06-20
depends_on: [T32]
github_issue: 33
---
## Objetivo
Empaquetar y verificar el ejecutable standalone de **Proyecto P v0.1**, etiquetar el commit en Git y sincronizar el GDD con el estado real del vertical slice.

## Entregable
- Build de Windows funcional (`.exe` + carpeta `_Data`) probada fuera del editor (idealmente en otra PC o carpeta limpia).
- Tag Git `v0.1` publicado en `OuroTorrez/ProyectoP`.
- GDD actualizado con lo realmente implementado.

## Guía paso a paso en Unity
1. Abrir `Edit → Project Settings → Player` y verificar `Product Name`, `Version` (`0.1.0`), resolución inicial y pantalla completa/ventana.
2. Abrir `File → Build Profiles`, seleccionar `Windows`, revisar que todas las escenas estén activas en orden (`MainMenu` primero) y pulsar **Build**.
3. Ejecutar el `.exe` fuera de Unity y completar un ciclo corto (iniciar → construir → expedición → combate → guardar → cerrar → continuar).
4. Crear tag Git: `git tag -a v0.1 -m "Vertical slice v0.1"`.
5. Actualizar la sección de estado/pendientes del GDD y ejecutar `python scripts/sync_board.py --rebuild-index`.

## Ejemplo / Referencia
```powershell
git tag -a v0.1 -m "Vertical slice v0.1"
git push origin v0.1
```

## Criterio de listo
- [ ] El ejecutable corre en otra PC (o entorno limpio) sin errores ni assets faltantes.
- [ ] El tag `v0.1` existe en el repositorio remoto.
- [ ] El GDD y el tablero reflejan fielmente lo entregado.

## Notas
Buen momento para publicar una captura/video corto de portafolio y planificar el siguiente hito (`Acto 2`).
