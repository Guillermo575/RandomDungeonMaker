# Quick Start - Sistema de Movimiento por Cuadrículas

Este es un tutorial rápido para tener el sistema funcionando en 5 minutos usando `GridMovementControllerSimple`.

## Configuración Rápida (5 minutos)

### 1. Crear Layers (30 segundos)

1. `Edit > Project Settings > Tags and Layers`
2. Añade dos capas:
   - **Player**
   - **Wall**

### 2. Crear el Jugador (2 minutos)

1. `GameObject > Create Empty` ? Nombre: **"Player"**
2. Posición: `(0, 0, 0)`
3. Add Component ? **Grid Movement Controller Simple**
4. Configuración del componente:
   - Grid Size: `2`
   - Wall Layer: Selecciona **"Wall"**

### 3. Crear la Cámara (1 minuto)

1. Click derecho en **Player** ? `Create Empty` ? Nombre: **"CameraHolder"**
2. Posición local: `(0, 1.6, 0)`
3. Click derecho en **CameraHolder** ? `Camera` ? Nombre: **"FirstPersonCamera"**
4. Add Component a FirstPersonCamera:
   - **Camera Shake**
   - **First Person Camera**
5. Volver a **Player** y en GridMovementControllerSimple:
   - Camera Shake: Arrastra **FirstPersonCamera**

### 4. Crear el Suelo (30 segundos)

1. `GameObject > 3D Object > Plane`
2. Nombre: **"Floor"**
3. Posición: `(0, 0, 0)`
4. Escala: `(2, 1, 2)` (o más grande según necesites)

### 5. Crear Paredes (1 minuto)

Para cada pared:
1. `GameObject > 3D Object > Cube`
2. Nombre: **"Wall"**
3. Posición: Múltiplos de 2 (ej: `(2, 0, 0)`, `(4, 0, 0)`, etc.)
4. Escala: `(2, 3, 2)`
5. **Layer: Wall** ? ¡IMPORTANTE!

### ¡Listo! Presiona Play

**Controles:**
- **W**: Avanzar
- **S**: Girar 180°
- **A/D**: Rotar izquierda/derecha
- **Espacio + WASD**: Movimiento lateral sin rotar

## Jerarquía Final

```
Scene
??? Player [GridMovementControllerSimple]
?   ??? CameraHolder
?       ??? FirstPersonCamera [Camera, CameraShake, FirstPersonCamera]
??? Floor [Plane]
??? Wall [Layer: Wall, BoxCollider]
    ??? Wall (2)
    ??? Wall (3)
```

## Siguiente Paso

Para una configuración más avanzada con Input System completo, consulta el [README.md](README.md) completo.

## Tips Útiles

### Crear paredes más rápido
1. Crea una pared
2. Configúrala (Layer Wall, escala, etc.)
3. Duplica (Ctrl+D) y mueve

### Ver la cuadrícula
1. Crea un `GameObject` vacío ? **"GridManager"**
2. Add Component ? **Grid Manager**
3. Grid Size: `2`
4. Show Grid: `?`

### Alinear objetos al grid automáticamente
1. Selecciona cualquier objeto (pared, decoración, etc.)
2. Add Component ? **Snap To Grid**
3. Grid Size: `2`
4. Click derecho en el componente ? **Snap to Grid**

## Problemas Comunes

**El jugador atraviesa paredes:**
? Asegúrate de que las paredes tengan Layer "Wall"

**No se mueve:**
? Verifica que GridMovementControllerSimple esté en el objeto Player

**La cámara está muy alta/baja:**
? Ajusta la posición Y del CameraHolder (1.6 es altura de ojos)

**Choca pero no hay pared:**
? Ajusta "Raycast Distance" en GridMovementControllerSimple
