# ProyectoP
Un videojuego de gestión y construcción con combate táctico y un toque rogue-lite, dónde diriges un asentamiento superviviente. Cada acción tiene un peso en el mundo y con cada error la ruina está más cerca.

## Desarrollo

El estado de las tareas está en el [tablero de desarrollo](docs/roadmap/README.md). Las decisiones de diseño se registran en [DECISIONS.md](docs/roadmap/DECISIONS.md).

### Ramas e integración

Durante la preparación del proyecto se trabaja directamente en `main`. Al comenzar las mecánicas, se crea una rama por tarea con el formato `feat/TXX-descripcion`, por ejemplo `feat/T04-coordenadas-hexagonales`.

Mantén `main` estable. Al terminar una tarea, verifica las pruebas pertinentes, integra la rama mediante un merge local en `main` y publica los cambios. Los pull requests son opcionales.

### Commits

Usamos Conventional Commits con el identificador de la tarea cuando corresponda. La descripción va en español y resume el cambio.

```text
feat(T04): agregar coordenadas hexagonales axiales
fix(T06): corregir selección de casillas
docs(T03): documentar convenciones
```

Los tipos habituales son `feat`, `fix`, `docs`, `refactor`, `test` y `chore`.

### Nombres y carpetas de Unity

Los assets propios usan `PascalCase` sin prefijos de tipo. Por ejemplo, `TerrenoBosque` para un ScriptableObject, `CasillaHexagonal` para un prefab y `Base` para una escena.

- Organiza primero por módulo en `Assets/_Project/`, como `Core`, `Base` y `Expedition`.
- Crea subcarpetas descriptivas cuando agrupen recursos relacionados. Evita niveles innecesarios para uno o dos archivos.
- Coloca los recursos compartidos según su responsabilidad. Reserva `Core` para elementos comunes.
- Mantén los recursos de terceros separados de los propios y conserva los archivos `.meta` al mover assets.
- Prioriza el español para carpetas, assets, clases, métodos y variables propios. Usa nombres descriptivos sin tildes en identificadores y nombres de archivo. Conserva los nombres de las API, paquetes y términos técnicos establecidos cuando traducirlos reduzca la claridad. Los ejemplos antiguos de tarjetas con prefijos siguen la convención vigente descrita aquí cuando se implementen.

### C#

Usa `PascalCase` para tipos, métodos y miembros públicos, `camelCase` para parámetros y variables locales, y `_camelCase` para campos privados. Las interfaces llevan el prefijo `I`. El archivo de una clase debe compartir su nombre.


### Recursos binarios y publicación

Los recursos de Unity se guardan directamente en Git. El repositorio no requiere Git LFS. Las extensiones binarias habituales están declaradas en `.gitattributes`.

- Mantén cada archivo por debajo de 100 MiB, el límite de GitHub para archivos individuales.
- Si un recurso supera ese límite, reduce su tamaño o acuerda un almacenamiento externo antes de añadirlo al historial.
- Conserva los archivos `.meta` junto a sus recursos.
- Si una rama antigua contiene punteros de Git LFS, actualízala desde `main` y convierte sus recursos antes de integrarla.
