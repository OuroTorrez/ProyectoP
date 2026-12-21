---
id: T06
title: Render isomÃ©trico placeholder y selecciÃ³n
milestone: M1 Grid hex
status: Hecha
priority: Alta
area: Core
estimate_hours: 4
actual_hours: 0
due_date: 2027-01-17
depends_on: [T05]
github_issue: 6
---

## Objetivo

Visualizar la cuadrícula hexagonal en 2D con orden de dibujo y permitir resaltar y seleccionar casillas con el ratón.

## Entregable

- `CasillaHexagonal.prefab` incluye `SpriteRenderer` y `VistaCasillaHexagonal`.
- `VistaCuadriculaHexagonal` crea las vistas a partir de los datos de T05.
- `SelectorCuadriculaHexagonal` convierte la posición del ratón a coordenadas axiales, resalta la casilla y emite `CasillaSeleccionada` al hacer clic.
- `PruebaRenderHexagonal.unity` conecta el generador, la vista, la cámara y el selector.

## Tamaño del sprite

El placeholder usa un lienzo de **112 × 64 px**, 64 píxeles por unidad y pivote centrado. La cuadrícula de T04 usa hexágonos con vértice superior, radio 1 y escala vertical 0,5. Su ancho teórico es √3 unidades y su alto 1 unidad. El lienzo mide 1,75 × 1 unidades, con una diferencia horizontal de aproximadamente 1 %. El PNG se importa con filtro Point, sin compresión ni mipmaps.

Para ilustraciones de mayor detalle se puede usar 224 × 128 px con 128 píxeles por unidad conservando el tamaño en el mundo. Para un estilo de píxel más marcado, 56 × 32 px con 32 píxeles por unidad. Las decoraciones altas pueden usar sprites separados con su propio pivote.

## Guía paso a paso en Unity

1. Abrir `Assets/_Project/Scenes/PruebaRenderHexagonal.unity`.
2. Entrar en Play Mode y mover el ratón sobre el mapa.
3. Hacer clic en una casilla y comprobar el resaltado amarillo y la coordenada en Console.
4. Seleccionar `CuadriculaHexagonal` para revisar las referencias de la vista.

## Criterio de listo

- [x] La escena crea 100 vistas con orden de dibujo según su posición vertical.
- [x] El selector identifica casillas mediante conversión matemática y aplica resaltado.
- [x] El clic emite `CasillaSeleccionada` y registra la coordenada en Console.

## Notas

Unity 6000.7.1f1 ejecutó las 24 pruebas EditMode correctamente en una copia del proyecto. Se verificaron las referencias de la escena, las métricas del sprite, las 100 posiciones, los límites y el orden de dibujo. La interacción visual con el ratón queda disponible para comprobación en Play Mode.
