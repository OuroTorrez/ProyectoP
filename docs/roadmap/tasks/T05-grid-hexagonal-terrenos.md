---
id: T05
title: Cuadrícula hexagonal y tipos de terreno
milestone: M1 Grid hex
status: Hecha
priority: Alta
area: Core
estimate_hours: 4
actual_hours: 0
due_date: 2027-01-10
depends_on: [T04]
github_issue: 5
---
## Objetivo
Construir la estructura de datos de la cuadrícula hexagonal y los terrenos configurables desde el Inspector.

## Entregable
- `TipoTerreno` define identificador, nombre, color provisional, sprite, coste de movimiento, transitabilidad y modificadores.
- `CasillaHexagonal` contiene coordenada, terreno y referencias a ocupantes.
- `CuadriculaHexagonal` almacena las casillas por coordenada y permite consultar límites y vecinos.
- `GeneradorCuadriculaHexagonal` genera una cuadrícula de prueba configurable.
- Los assets `TerrenoPradera`, `TerrenoBosque` y `TerrenoRuina` se encuentran en `Assets/_Project/Data/Terrenos/`.

## Guía paso a paso en Unity
1. Abrir `Assets/_Project/Scenes/PruebaCuadriculaHexagonal.unity`.
2. Seleccionar `CuadriculaHexagonal` en Hierarchy y revisar los terrenos asignados.
3. En el menú del componente, ejecutar **Generar cuadrícula de prueba**, o entrar en Play Mode.
4. Abrir el Test Runner y ejecutar las pruebas EditMode.

## Criterio de listo
- [x] Existen tres `TipoTerreno` como ScriptableObjects.
- [x] La cuadrícula permite consultar casillas, vecinos y límites.
- [x] La escena genera 100 casillas únicas con tres terrenos.

## Notas
La cuadrícula de prueba es un rectángulo en coordenadas axiales. Los costes iniciales son 1, 2 y 3 respectivamente y se pueden editar en el Inspector. La representación visual y la selección corresponden a T06.

Unity 6000.7.1f1 ejecutó las 22 pruebas EditMode correctamente en una copia del proyecto.
